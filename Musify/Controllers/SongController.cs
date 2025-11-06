using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Musify.DTOs.SongDTOs;
using Musify.Mapping;
using Musify.Validations;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Domain.Entities;
using System.Security.Claims;

namespace Musify.Controllers
{
    [ApiConventionType(typeof(DefaultApiConventions))]
    [ApiController]
    [Route("api/[controller]")]
    public class SongController : ControllerBase
    {
        private readonly ISongService _songService;
        private readonly BlobServiceClient _blobServiceClient;
        private readonly IConfiguration _configuration;

        public SongController(ISongService songService, BlobServiceClient blobServiceClient, IConfiguration configuration)
        {
            _songService = songService
                ?? throw new ArgumentNullException(nameof(songService));
            _blobServiceClient = blobServiceClient
                ?? throw new ArgumentNullException(nameof(blobServiceClient));
            _configuration = configuration;
        }

        [HttpGet]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Get))]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<SongDTO>>> GetSong()
        {
            var songs = await _songService.GetAllSongs();
            var result = songs.Select(s =>
            {
                var dto = new SongDTO();
                s.ToDto(dto);
                return dto;
            });
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Get))]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<SongDTO>> Get(int id)
        {
            var idErrors = SongValidation.ValidateSongId(id);
            if (idErrors.Any())
                return BadRequest(idErrors);

            var song = await _songService.GetSongById(id);
            var dto = new SongDTO();
            song.ToDto(dto);
            return Ok(dto);
        }

        [Authorize(Roles = "admin")]
        [HttpPost]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Post))]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<SongDTO>> CreateSong([FromBody] SongCreationDTO dto)
        {
            var dtoErrors = SongValidation.ValidateSongCreate(dto);
            if (dtoErrors.Any())
                return BadRequest(dtoErrors);

            var entity = dto.ToEntity();
            var created = await _songService.CreateSong(entity);

            var result = new SongDTO();
            created.ToDto(result);
            return CreatedAtAction(nameof(Get), new { id = result.Id }, result);
        }

        [Authorize(Roles = "admin")]
        [HttpPut("{id:int}")]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Put))]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateSong(int id, [FromBody] SongUpdateDTO dto)
        {
            var idErrors = SongValidation.ValidateSongId(id);
            var dtoErrors = SongValidation.ValidateSongUpdate(dto);
            var errors = idErrors
                .Concat(dtoErrors)
                .ToDictionary(kv => kv.Key, kv => kv.Value);
            if (errors.Any())
                return BadRequest(errors);

            var existing = await _songService.GetSongById(id);

            if (existing == null)
                return NotFound();

            dto.ToEntity(existing);

            try
            {
                await _songService.UpdateSong(existing);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }

            return NoContent();
        }


        [Authorize(Roles = "admin")]
        [HttpDelete("{id:int}")]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Delete))]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> DeleteSong(int id)
        {
            await _songService.DeleteSong(id);
            return NoContent();
        }

        [HttpPut("{id:int}/titles-alternative")]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Put))]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> SetAlternativeTitles(int id, [FromBody] AlternativeTitlesSongDTO dto)
        {
            var idErrors = SongValidation.ValidateSongId(id);
            var dtoErrors = SongValidation.ValidateAlternativeTitles(dto);
            var errors = idErrors
                .Concat(dtoErrors)
                .ToDictionary(kv => kv.Key, kv => kv.Value);
            if (errors.Any())
                return BadRequest(errors);

            var alternatives = dto.ToAlternativeEntities(id);

            try
            {
                await _songService.AddAlternativeTitles(id, alternatives);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpGet("search")]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Get))]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<SongWithAlternativeTitlesDTO>>> SearchSong([FromQuery] string name)
        {
            var errors = SongValidation.ValidateSongSearch(name);
            if (errors.Any())
                return BadRequest(errors);

            var songs = await _songService.SearchSongsByName(name);
            if (!songs.Any())
                return NotFound();

            var result = songs.Select(s =>
            {
                var dto = new SongWithAlternativeTitlesDTO();
                s.ToDto(dto);
                return dto;
            });
            return Ok(result);
        }

        [HttpGet("trending")]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Get))]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<SongDTO>>> GetTrendingSongs()
        {
            var trending = await _songService.GetTrendingSongs();

            var result = trending.Select(s =>
            {
                var dto = new SongDTO();
                s.ToDto(dto);
                return dto;
            });
            return Ok(result);
        }


        [HttpGet("artist/{artistId:int}")]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Get))]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<SongDTO>>> GetArtistSongs(int artistId)
        {
            var songs = await _songService.GetAllArtistSongs(artistId);
            if (!songs.Any())
                return NotFound();

            var result = songs.Select(s =>
            {
                var dto = new SongDTO();
                s.ToDto(dto);
                return dto;
            });
            return Ok(result);
        }

        [HttpGet("photo/{id}")]
        public async Task<IActionResult> GetPhoto(int id)
        {
            var song = await _songService.GetSongById(id);
            if (song == null)
                return NotFound();

            var basePath = @"E:\pt_mine\music_photo";

            // Normalize the song title to match file naming convention:
            // - Convert to lowercase
            // - Replace spaces and non-hyphen special characters with hyphens
            var normalizedTitle = System.Text.RegularExpressions.Regex.Replace(
                song.Title.ToLower(),
                @"[^a-z0-9\-]",
                "-"
            );

            // Remove consecutive hyphens and trim hyphens from ends
            normalizedTitle = System.Text.RegularExpressions.Regex.Replace(normalizedTitle, @"-+", "-")
                .Trim('-');

            var supportedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            string? photoPath = null;

            // Try to find matching photo file
            foreach (var ext in supportedExtensions)
            {
                var exactPath = Path.Combine(basePath, $"{normalizedTitle}{ext}");
                if (System.IO.File.Exists(exactPath))
                {
                    photoPath = exactPath;
                    break;
                }
            }

            if (photoPath == null || !System.IO.File.Exists(photoPath))
                return NotFound();

            var stream = new FileStream(photoPath, FileMode.Open, FileAccess.Read, FileShare.Read);
            Response.Headers.Append("Cache-Control", "public, max-age=86400");

            var contentType = Path.GetExtension(photoPath).ToLower() switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".webp" => "image/webp",
                _ => "image/jpeg"
            };

            return File(stream, contentType);
        }

        [Authorize]
        [HttpGet("streaming/{id}")]
        public async Task<IActionResult> StreamSong(int id, [FromQuery] string? playedAtUtc, [FromQuery] string? timezone)
        {
            var song = await _songService.GetSongById(id);
            if (song == null || string.IsNullOrEmpty(song.Mp3Url))
                return NotFound();


            await _songService.IncrementPlayCount(id);

            DateTime playedAtUtcValue = DateTime.UtcNow;
            if (!string.IsNullOrEmpty(playedAtUtc))
            {
                if (DateTimeOffset.TryParse(playedAtUtc, out var parsed))
                {
                    playedAtUtcValue = parsed.UtcDateTime;
                }
                else
                {
                    return BadRequest("Invalid playedAtUtc format.");
                }
            }

            if (User.Identity?.IsAuthenticated == true)
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (int.TryParse(userIdClaim, out int userId))
                {
                    await _songService.RecordUserPlay(userId, id, playedAtUtcValue, timezone);
                }
            }

            var containerName = _configuration["BlobStorage:ContainerName"];
            if (string.IsNullOrEmpty(containerName))
            {
                throw new InvalidOperationException("BlobStorage:ContainerName not configured");
            }

            var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
            var blobClient = containerClient.GetBlobClient(song.Mp3Url);

            if (!await blobClient.ExistsAsync())
                return NotFound();

            var stream = await blobClient.OpenReadAsync();
            Response.Headers.Append("Accept-Ranges", "bytes");
            Response.Headers.Append("Cache-Control", "public, max-age=31536000");

            return File(stream, "audio/mpeg", enableRangeProcessing: true);
        }


        [Authorize]
        [HttpGet("watch-again")]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Get))]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<IEnumerable<WatchAgainSongDTO>>> GetWatchAgain([FromQuery] int limit = 20)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdClaim, out int userId))
                return Unauthorized();

            if (limit <= 0 || limit > 100)
                limit = 20;

            var songs = await _songService.GetUserWatchAgain(userId, limit);

            var result = new List<WatchAgainSongDTO>();
            foreach (var song in songs)
            {
                var playStats = await _songService.GetUserPlayStats(userId, song.Id);
                result.Add(song.ToWatchAgainDto(playStats.lastPlayed, playStats.playCount, null));
            }

            return Ok(result);
        }

        [Authorize]
        [HttpGet("recently-played")]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Get))]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<IEnumerable<WatchAgainSongDTO>>> GetRecentlyPlayed([FromQuery] int limit = 10)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdClaim, out int userId))
                return Unauthorized();

            if (limit <= 0 || limit > 50)
                limit = 10;

            var playHistories = await _songService.GetRecentlyPlayedByUserHistory(userId, limit);

            var result = playHistories.Select(uph => 
            {
                var dto = new WatchAgainSongDTO();
                dto = uph.Song.ToWatchAgainDto(uph.PlayedAtUtc, uph.PlayCount, uph.Timezone);
                return dto;
            }).ToList();

            return Ok(result);
        }
    }
}
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Musify.DTOs.SongDTOs;
using Musify.Mapping;
using Musify.Validations;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;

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

        [HttpGet("streaming/{id}")]
        public async Task<IActionResult> StreamSong(int id)
        {
            var song = await _songService.GetSongById(id);
            if (song == null || string.IsNullOrEmpty(song.Mp3Url))
                return NotFound();
            
            song.PlayCount++;
            await _songService.UpdateSong(song);

            // Get container name from configuration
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

        [HttpGet("photo/{id}")]
        public async Task<IActionResult> GetPhoto(int id)
        {
            var song = await _songService.GetSongById(id);
            if (song == null || string.IsNullOrEmpty(song.ImageUrl))
                return NotFound();

            var containerName = _configuration["BlobStorage:ContainerName"];
            if (string.IsNullOrEmpty(containerName))
            {
                throw new InvalidOperationException("BlobStorage:ContainerName not configured");
            }

            var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
            var blobClient = containerClient.GetBlobClient(song.ImageUrl);

            if (!await blobClient.ExistsAsync())
                return NotFound();

            var stream = await blobClient.OpenReadAsync();
            Response.Headers.Append("Cache-Control", "public, max-age=86400");

            var contentType = song.ImageUrl.ToLower() switch
            {
                var name when name.EndsWith(".jpg") || name.EndsWith(".jpeg") => "image/jpeg",
                var name when name.EndsWith(".png") => "image/png",
                var name when name.EndsWith(".webp") => "image/webp",
                _ => "image/jpeg"
            };

            return File(stream, contentType);
        }
    }
}
using Azure.Storage.Blobs;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Musify.DTOs.AlbumDTOs;
using Musify.DTOs.SongDTOs;
using Musify.Mapping;
using Musify.Validations;

namespace Musify.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AlbumController : ControllerBase
    {
        private readonly IAlbumService _albumService;
        private readonly AlbumControllerValidator _validator;
        private readonly BlobServiceClient _blobServiceClient;
        private readonly IConfiguration _configuration;
        public AlbumController(IAlbumService albumService, AlbumControllerValidator validator, BlobServiceClient blobServiceClient, IConfiguration configuration)
        {
            _albumService = albumService;
            _validator = validator;
            _blobServiceClient = blobServiceClient
                ?? throw new ArgumentNullException(nameof(blobServiceClient));
            _configuration = configuration;
        }
        [HttpGet]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Get))]
        public async Task<ActionResult<IEnumerable<AlbumResponseDTO>>> GetAllAlbums()
        {
            var albums = await _albumService.GetAllAlbums();
            var albumDTOs = albums.Select(album => album.ToDTO());
            return Ok(albumDTOs);
        }

        [Authorize(Roles = "admin")]
        [HttpPost]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Post))]
        public async Task<IActionResult> CreateAlbum([FromBody] AlbumRequestDTO album)
        {
            var errors = await _validator.ValidateCreateAlbum(album);

            if (errors.IsNullOrEmpty())
            {
                var albumEntity = album.ToEntity();
                await _albumService.CreateAlbum(albumEntity);
                return Ok();
            }
            else
            {
                return BadRequest(errors);
            }
        }

        [Authorize(Roles = "admin")]
        [HttpPut]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Put))]
        public async Task<IActionResult> UpdateAlbum([FromBody] AlbumDTO album)
        {
            var errors = await _validator.ValidateUpdateAlbum(album);

            if (!errors.IsNullOrEmpty())
            {
                return BadRequest(errors);
            }

            var albumEntity = album.ToEntity();
            await _albumService.UpdateAlbums(albumEntity);
            return Ok();
        }

        [Authorize(Roles = "admin")]
        [HttpDelete("{id}")]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Delete))]
        public async Task<IActionResult> DeleteAlbum(int id)
        {
            await _albumService.DeleteAlbums(id);
            return Ok();
        }

        [Authorize(Roles = "admin")]
        [HttpPost("addSong")]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Post))]
        public async Task<IActionResult> AddSongToAlbum([FromBody] AddSongToAlbumDTO request)
        {
            var errors = await _validator.ValidateAddSongToAlbum(request);

            if (!errors.IsNullOrEmpty())
            {
                return BadRequest(errors);
            }

            await _albumService.AddSongToAlbum(request.AlbumId, request.SongId);
            return Ok();
        }

        [HttpGet("artist/{artistId}")]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Get))]
        public async Task<IActionResult> GetArtistAlbums(int artistId)
        {
            var albums = await _albumService.GetAllArtistAlbums(artistId);
            var albumDTOs = albums.Select(album => album.ToDTO());
            return albums.Any() ? Ok(albumDTOs) : NotFound();
        }

        [HttpGet("{albumId}/songs")]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Get))]
        public async Task<IActionResult> GetAlbumSongs(int albumId)
        {
            var songs = await _albumService.GetAllAlbumSongs(albumId);
            var songAlbumDTOs = songs.Select(song =>
            {
                var songAlbumDTO = new SongAlbumDTO();
                song.ToDto(songAlbumDTO);
                return songAlbumDTO;
            });
            return songs.Any() ? Ok(songAlbumDTOs) : NotFound();
        }

        [HttpGet("search")]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Get))]
        public async Task<IActionResult> Search([FromQuery] string query)
        {
            var albums = await _albumService.SearchAlbums(query);
            var albumDTOs = albums.Select(album => album.ToDTO());
            return albums.Any() ? Ok(albumDTOs) : NotFound();
        }

        [HttpGet("searchGenre")]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Get))]
        public async Task<IActionResult> SearchGenre([FromQuery] string query)
        {
            var albums = await _albumService.SearchAlbumsByGenre(query);
            var albumDTOs = albums.Select(album => album.ToDTO());
            return albums.Any() ? Ok(albumDTOs) : NotFound();
        }

        [HttpGet("{id}")]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Get))]
        public async Task<IActionResult> GetAlbum(int id)
        {
            var album = await _albumService.GetAlbumsById(id);
            var albumDTO = album.ToDTO();
            return album == null ? NotFound() : Ok(albumDTO);
        }


        [Authorize(Roles = "admin")]
        [HttpDelete("removeSong/{songId}")]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Delete))]
        public async Task<IActionResult> RemoveSongFromAlbum(int songId)
        {
            await _albumService.RemoveSongFromAlbum(songId);
            return Ok();
        }

        [HttpGet("song/{songId}/album")]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Get))]
        public async Task<IActionResult> GetSongAlbum(int songId)
        {
            var album = await _albumService.GetSongAlbum(songId);
            return album == null ? NotFound() : Ok(album.ToDTO());
        }

        [HttpGet("photo/{id}")]
        public async Task<IActionResult> GetPhoto(int id)
        {
            var album = await _albumService.GetAlbumsById(id);
            if (album == null)
                return NotFound();

            var basePath = @"E:\pt_mine\albums_photo";

            // Normalize the album title to match file naming convention:
            // - Convert to lowercase
            // - Replace spaces and non-hyphen special characters with hyphens
            var normalizedTitle = System.Text.RegularExpressions.Regex.Replace(
                album.Title.ToLower(),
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
    }
}


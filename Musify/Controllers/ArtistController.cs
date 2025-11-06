using Application.Exceptions;
using Application.Interfaces;
using Application.UseCases;
using Azure.Storage.Blobs;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Musify.DTOs.ArtistDTOs;
using Musify.Mapping;
using Musify.Validations;

namespace Musify.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [ApiConventionType(typeof(DefaultApiConventions))] 
    public class ArtistController : ControllerBase
    {
        private readonly IArtistService _artistService;
        private readonly IConfiguration _configuration;
        private readonly BlobServiceClient _blobServiceClient;

        public ArtistController(IArtistService artistService, BlobServiceClient blobServiceClient, IConfiguration configuration)
        {
            _artistService = artistService;
            _configuration = configuration;
            _blobServiceClient = blobServiceClient;
        }

        [HttpGet("{id}")]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Get))]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ArtistDto>> GetArtistById(int id)
        {
            var artist = await _artistService.GetArtistById(id);
            if (artist == null)
                return NotFound();
            var artistDto = artist.ToDto();
            return Ok(artistDto);
        }

        [Authorize(Roles = "admin")]
        [HttpPost]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Post))]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ArtistDto>> CreateArtist([FromBody] ArtistCreateDTO artistDto)
        {
            var validationErrors = ArtistControllerValidator.ValidateArtistCreate(artistDto);
            if (validationErrors.Any())
                return BadRequest(validationErrors);

            var artist = artistDto.ToEntity();
            await _artistService.AddArtist(artist);
            return Ok();
        }

        [Authorize(Roles = "admin")]
        [HttpPut]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Put))]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateArtist([FromBody] ArtistUpdateDTO artistDto)
        {
            var validationErrors = ArtistControllerValidator.ValidateArtistUpdate(artistDto);
            if (validationErrors.Any())
                return BadRequest(validationErrors);

            var artist = artistDto.ToEntity();
            await _artistService.UpdateArtist(artist);
            return Ok();
        }

        [Authorize(Roles = "admin")]
        [HttpDelete]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Delete))]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteArtist(int id)
        {
            var artist = await _artistService.GetArtistById(id);
            await _artistService.DeleteArtist(artist);
            return Ok();
        }

        [Authorize(Roles = "admin")]
        [HttpPost("band")]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Post))]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<BandDTO>> CreateBand([FromBody] BandCreateDTO bandCreateDTO)
        {
            var validationErrors = ArtistControllerValidator.ValidateBandCreation(bandCreateDTO);
            if (validationErrors.Any())
                return BadRequest(validationErrors);

            var band = bandCreateDTO.ToEntity();
            await _artistService.AddBand(band);
            return Ok();
        }

        [Authorize(Roles = "admin")]
        [HttpPut("band")]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Put))]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateBand([FromBody] BandUpdateDTO bandUpdateDTO)
        {
            var validationErrors = ArtistControllerValidator.ValidateBandUpdate(bandUpdateDTO);
            if (validationErrors.Any())
                return BadRequest(validationErrors);

            var band = bandUpdateDTO.ToEntity();
            await _artistService.UpdateBand(band);
            return Ok();
        }

        [Authorize(Roles = "admin")]
        [HttpDelete("band")]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Delete))]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteBand(int id)
        {
            var band = await _artistService.GetBandById(id);
            await _artistService.RemoveBand(band);
            return Ok();
        }



        [HttpGet]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Get))]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ArtistDto>>> GetAll()
        {
            var artists = await _artistService.GetAll();
            var artistDtos = artists.Select(a => a.ToDto());
            return Ok(artistDtos);
        }

        [HttpGet("search")]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Get))]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<ArtistDto>>> Search([FromQuery] string name)
        {
            var artists = await _artistService.Search(name);
            var artistDtos = artists.Select(a => a.ToDto());
            return Ok(artistDtos);
        }

        [HttpGet("photo/{id}")]
        public async Task<IActionResult> GetPhoto(int id)
        {
            var artist = await _artistService.GetArtistById(id);
            if (artist == null)
                return NotFound();

            var basePath = @"E:\pt_mine\artists_photo";

            var artistName = !string.IsNullOrEmpty(artist.StageName)
                ? artist.StageName
                : artist.BandName;

            if (string.IsNullOrEmpty(artistName))
                return NotFound();

            // Normalize the artist name to match file naming convention:
            // - Convert to lowercase
            // - Replace spaces and non-hyphen special characters with hyphens
            var normalizedName = System.Text.RegularExpressions.Regex.Replace(
                artistName.ToLower(),
                @"[^a-z0-9\-]",
                "-"
            );

            // Remove consecutive hyphens and trim hyphens from ends
            normalizedName = System.Text.RegularExpressions.Regex.Replace(normalizedName, @"-+", "-")
                .Trim('-');

            var supportedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            string? photoPath = null;

            // Try to find matching photo file
            foreach (var ext in supportedExtensions)
            {
                var exactPath = Path.Combine(basePath, $"{normalizedName}{ext}");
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


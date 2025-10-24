using Application.Exceptions;
using Application.Interfaces;
using Application.UseCases;
using Azure.Storage.Blobs;
using Microsoft.AspNetCore.Mvc;
using Musify.DTOs.PlaylistDTOs;
using Musify.DTOs.SongDTOs;
using Musify.Mappings;
using Musify.Validations;

namespace Musify.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [ApiConventionType(typeof(DefaultApiConventions))] 
    public class PlaylistController : ControllerBase
    {
        private readonly IPlaylistService _playlistService;

        public PlaylistController(IPlaylistService playlistService)
        {
            _playlistService = playlistService;
        }

        [HttpGet]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Get))]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<PlaylistDTO>>> GetPlaylist()
        {
            var playlists = await _playlistService.GetAllPlaylists();
            return Ok(playlists.Select(p => p.ToDto()));
        }

        [HttpGet("{id}")]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Get))]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PlaylistDTO>> GetPlaylistById(int id)
        {
            var errors = PlaylistValidations.ValidatePlaylistId(id);
            if (errors.Any())
                return BadRequest(errors);

            var playlist = await _playlistService.GetPlaylistById(id);

            if (playlist == null)
                return NotFound();

            return Ok(playlist.ToDto());
        }


        [HttpGet("{id}/songs")]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Get))]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<SongDataForPlaylistDTO>>> GetSongsInPlaylist(int id)
        {
            var songs = await _playlistService.GetSongsInPlaylist(id);
            if (songs == null || !songs.Any())
                return NotFound();
            return Ok(songs.Select(ps => ps.ToDto()));
        }



        [HttpPost]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Post))]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreatePlaylist([FromBody] PlaylistCreateDTO dto)
        {
            var errors = PlaylistValidations.ValidatePlaylistCreate(dto);
            if (errors.Any()) return BadRequest(errors);

            var playlist = dto.ToEntity();

            await _playlistService.CreatePlaylist(playlist);

            return Ok();
        }

        [HttpPut()]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Put))]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdatePlaylist([FromBody] PlaylistUpdateDTO playlistUpdateDTO)
        {
            var errors = PlaylistValidations.ValidatePlaylistUpdate(playlistUpdateDTO);

            if (errors.Any()) return BadRequest(errors);

            var playlist = playlistUpdateDTO.ToEntity();

            await _playlistService.UpdatePlaylist(playlist);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Delete))]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeletePlaylist(int id)
        {
            var errors = PlaylistValidations.ValidatePlaylistId(id);
            if (errors.Any()) return BadRequest(errors);

            var playlist = await _playlistService.GetPlaylistById(id);
            if (playlist == null) return NotFound();

            await _playlistService.DeletePlaylist(id);
            return NoContent();
        }

        [HttpPost("songs")]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Post))]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddSongToPlaylist([FromBody] PlaylistSongDTO playlistSongDTO)
        {
            var errors = PlaylistValidations.ValidateAddSongToPlaylist(playlistSongDTO.PlaylistId, playlistSongDTO.SongId);
            if (errors.Any()) return BadRequest(errors);

            try
            {
                await _playlistService.AddSongToPlaylist(playlistSongDTO.PlaylistId, playlistSongDTO.SongId);
                return NoContent();
            }
            catch (BusinessException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpDelete("songs")]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Delete))]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> RemoveSongFromPlaylist([FromBody] PlaylistSongDTO playlistSongDTO)
        {
            var errors = PlaylistValidations.ValidateAddSongToPlaylist(playlistSongDTO.PlaylistId, playlistSongDTO.SongId);
            if (errors.Any()) return BadRequest(errors);

            try
            {
                await _playlistService.RemoveSongFromPlaylist(playlistSongDTO.PlaylistId, playlistSongDTO.SongId);
                return NoContent();
            }
            catch (BusinessException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }


        [HttpGet("private")]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Get))]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<PlaylistDTO>>> GetPrivatePlaylists()
        {
            var playlists = await _playlistService.GetPrivatePlaylists();
            if (playlists == null || !playlists.Any())
                return NotFound();

            return Ok(playlists.Select(p => p.ToDto()));
        }

        [HttpGet("public")]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Get))]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<PlaylistDTO>>> GetPublicPlaylists()
        {
            var playlists = await _playlistService.GetPublicPlaylists();
            if (playlists == null || !playlists.Any())
                return NotFound();

            return Ok(playlists.Select(p => p.ToDto()));
        }

        [HttpGet("followed/{userId}")]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Get))]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<PlaylistDTO>>> GetFollowedPlaylists(int userId)
        {
            var playlists = await _playlistService.GetFollowedPlaylists(userId);
            return Ok(playlists.Select(p => p.ToDto()));
        }

        [HttpPut("{id}/songs-order")]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Put))]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateSongsOrder(int id, [FromBody] ReorderSongsDto dto)
        {
            var errors = PlaylistValidations.ValidatePlaylistId(id);
            if (errors.Any()) return BadRequest(errors);

            await _playlistService.UpdatePlaylistSongsOrder(id, dto.SongIdsInOrder);
            return NoContent();
        }

        [HttpPost("follow")]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Post))]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> FollowPlaylist([FromBody] PlaylistUserDTO playlistUserDTO)
        {
            
            await _playlistService.FollowPublicPlaylist(playlistUserDTO.PlaylistId, playlistUserDTO.UserId);
            return Ok();
        }

        [HttpPost("unfollow")]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Post))]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UnfollowPlaylist([FromBody] PlaylistUserDTO playlistUserDTO)
        {

            await _playlistService.UnfollowPublicPlaylist(playlistUserDTO.PlaylistId, playlistUserDTO.UserId);
            return Ok();
            
        }

        [HttpPost("{playlistId}/albums/{albumId}")]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Post))]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddAlbumToPlaylist(int playlistId, int albumId)
        {
            try
            {
                await _playlistService.AddAlbumToPlaylist(playlistId, albumId);
                return Ok(new { message = "Album added to playlist successfully." });
            }
            catch (BusinessException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpDelete("{playlistId}/albums/{albumId}")]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Delete))]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> RemoveAlbumFromPlaylist(int playlistId, int albumId)
        {
            await _playlistService.RemoveAlbumFromPlaylist(playlistId, albumId);
            return Ok(new { message = "Album removed from playlist successfully." });
        }


        [HttpGet("search")]
        [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Get))]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> SearchPlaylists([FromQuery] string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return BadRequest(new { error = "Name parameter is required." });

            var playlists = await _playlistService.SearchPlaylistsByName(name);
            return Ok(playlists.Select(p => p.ToDto()));
        }

    }
}

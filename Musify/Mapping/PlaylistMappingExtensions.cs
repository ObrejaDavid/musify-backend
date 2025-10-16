namespace Musify.Mappings
{
    using Domain.Entities;
    using Musify.DTOs.PlaylistDTOs;
    using Musify.DTOs.SongDTOs;

    public static class PlaylistMappingExtensions
    {
        public static PlaylistDTO ToDto(this Playlist playlist)
        {
            return new PlaylistDTO
            {
                Id = playlist.Id,
                Name = playlist.Name!,
                UserId = playlist.UserId,
                Type = playlist.Type,
                CreatedAt = playlist.CreatedAt,
                UpdatedAt = playlist.UpdatedAt,
                SongIds = playlist.PlaylistSongs?.Select(ps => ps.SongId).ToList() ?? new List<int>()
            };
        }
        public static Playlist ToEntity(this PlaylistDTO dto)
        {
            return new Playlist
            {
                Id = dto.Id,
                Name = dto.Name,
                UserId = dto.UserId,
                Type = dto.Type,
                CreatedAt = dto.CreatedAt,
                UpdatedAt = dto.UpdatedAt
            };
        }

        public static Playlist ToEntity(this PlaylistCreateDTO dto)
        {
            return new Playlist
            {
                Name = dto.Name,
                UserId = dto.UserId,
                Type = dto.Type,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
        }

        public static Playlist ToEntity(this PlaylistUpdateDTO dto)
        {
            return new Playlist
            {
                Id = dto.Id,
                Name = dto.Name,
                Type = dto.Type,
                UpdatedAt = DateTime.UtcNow
            };
        }
    }
}
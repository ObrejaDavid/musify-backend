using Domain.Entities;
using Musify.DTOs.AlbumDTOs;
using Musify.DTOs.AlbumSongsDTOs;

namespace Musify.Mapping
{
    public static class AlbumMappingExtensions
    {
        public static AlbumResponseDTO ToDTO(this Album album) => new()
        {
            Id = album.Id,
            Title = album.Title,
            Description = album.Description,
            ArtistId = album.ArtistId,
            Genre = album.Genre,
            ReleaseDate = album.ReleaseDate,
            Label = album.Label,
            ImageUrl = $"/api/Album/photo/{album.Id}"
        };

        public static Album ToEntity(this AlbumRequestDTO albumRequestDTO) => new()
        {
            Title = albumRequestDTO.Title,
            Description = albumRequestDTO.Description,
            ArtistId = albumRequestDTO.ArtistId,
            Genre = albumRequestDTO.Genre,
            ReleaseDate = albumRequestDTO.ReleaseDate,
            Label = albumRequestDTO.Label,
            ImageUrl = albumRequestDTO.ImageUrl
        };

        public static Album ToEntity(this AlbumDTO albumDTO) => new()
        {
            Id = albumDTO.Id,
            Title = albumDTO.Title,
            Description = albumDTO.Description,
            ArtistId = albumDTO.ArtistId,
            Genre = albumDTO.Genre,
            ReleaseDate = albumDTO.ReleaseDate,
            Label = albumDTO.Label,
            ImageUrl = albumDTO.ImageUrl
        };

    }
}

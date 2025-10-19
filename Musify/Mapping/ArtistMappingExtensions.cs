using Domain.Entities;
using Musify.DTOs.ArtistDTOs;
using Domain.Enums;
using System.Security.Cryptography.X509Certificates;

namespace Musify.Mapping
{
    public static class ArtistMappingExtensions
    {
        public static Artist ToEntity(this ArtistCreateDTO dto)
        {
            var artist = new Artist
            {
                StageName = dto.StageName,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Birthday = dto.Birthday,
                ActiveStart = dto.ActiveStart,
                ActiveEnd = dto.ActiveEnd,
                ImageUrl = dto.ImageUrl,
                Location = dto.Location,
                Type = "person"
            };


            return artist;
        }

        public static ArtistDto ToDto(this Artist artist)
        {
            var dto = new ArtistDto
            {
                Id = artist.Id,
                StageName = artist.StageName,
                BandName = artist.BandName,
                FirstName = artist.FirstName,
                LastName = artist.LastName,
                Birthday = artist.Birthday,
                ActiveStart = artist.ActiveStart,
                ActiveEnd = artist.ActiveEnd,
                Location = artist.Location,
                ImageUrl = $"/api/Artist/photo/{artist.Id}"
            };
            return dto;
        }


        public static Artist ToEntity(this ArtistUpdateDTO dto)
        {
            var artist = new Artist
            {
                Id = dto.Id,
                StageName = dto.StageName,
                Location = dto.Location,
                ActiveStart = dto.ActiveStart,
                ActiveEnd = dto.ActiveEnd,
                ImageUrl = dto.ImageUrl,
                Type = "person"
            };

            return artist;

        }

        public static Artist ToEntity(this BandCreateDTO dto)
        {
            return new Artist
            {
                BandName = dto.BandName,
                Location = dto.Location,
                ActiveStart = dto.ActiveStart,
                ActiveEnd = dto.ActiveEnd,
                ImageUrl = dto.ImageUrl,
                Type = "band"
            };
        }

        public static Artist ToEntity(this BandUpdateDTO dto)
        {
            return new Artist
            {
                Id = dto.Id,
                BandName = dto.BandName,
                Location = dto.Location,
                ActiveStart = dto.ActiveStart,
                ActiveEnd = dto.ActiveEnd,
                ImageUrl = dto.ImageUrl,
                Type = "band"
            };
        }
    }
}

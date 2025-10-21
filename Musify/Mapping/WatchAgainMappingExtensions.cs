using Domain.Entities;
using Musify.DTOs.SongDTOs;

namespace Musify.Mapping
{
    public static class WatchAgainMappingExtensions
    {
        public static WatchAgainSongDTO ToWatchAgainDto(this Song song, DateTime lastPlayedAt, int timesPlayedByUser, string? Timezone)
        {
            var dto = new WatchAgainSongDTO();
            dto.songDTO = new SongDTO();
            if (song.SongArtists?.Any() == true)
            {
                dto.songDTO.ArtistIds = song.SongArtists
                    .Where(sa => sa.Artist != null)
                    .Select(sa => sa.Artist!.Id)
                    .ToArray();

                dto.songDTO.ArtistsStageName = song.SongArtists
                    .Where(sa => sa.Artist != null)
                    .Select(sa => GetArtistDisplayName(sa.Artist!))
                    .Where(name => !string.IsNullOrWhiteSpace(name))
                    .ToArray();
            }


            dto.songDTO.Id = song.Id;
            dto.songDTO.Title = song.Title;
            dto.songDTO.Duration = song.Duration;
            dto.songDTO.CreationDate = song.CreationDate;
            dto.songDTO.ImageUrl = song.ImageUrl;
            dto.songDTO.AlbumId = song.AlbumId;
            dto.songDTO.Mp3Url = song.Mp3Url;
            dto.LastPlayedAt = lastPlayedAt;
            dto.TimesPlayedByUser = timesPlayedByUser;
            dto.Timezone = Timezone;
            return dto;

        }

        private static string GetArtistDisplayName(Artist artist)
        {
            if (artist.Type == "band")
            {
                return artist.BandName ?? artist.StageName ?? string.Empty;
            }
            return artist.StageName ?? $"{artist.FirstName} {artist.LastName}".Trim();
        }
    }
}

using Domain.Entities;
using Musify.DTOs.SongDTOs;

namespace Musify.Mapping
{
    public static class WatchAgainMappingExtensions
    {
        public static WatchAgainSongDTO ToWatchAgainDto(this Song song, DateTime lastPlayedAt, int timesPlayedByUser)
        {
            var artistName = song.SongArtists?.FirstOrDefault()?.Artist?.StageName ??
                           song.SongArtists?.FirstOrDefault()?.Artist?.BandName ??
                           song.SongArtists?.FirstOrDefault()?.Artist?.FirstName + " " +
                           song.SongArtists?.FirstOrDefault()?.Artist?.LastName;

            return new WatchAgainSongDTO
            {
                Id = song.Id,
                Title = song.Title,
                Duration = song.Duration,
                ImageUrl = song.ImageUrl,
                PlayCount = song.PlayCount,
                LastPlayedAt = lastPlayedAt,
                ArtistName = artistName?.Trim(),
                AlbumTitle = song.Album?.Title,
                TimesPlayedByUser = timesPlayedByUser
            };
        }
    }
}

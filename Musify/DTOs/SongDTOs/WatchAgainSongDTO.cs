namespace Musify.DTOs.SongDTOs
{
    public class WatchAgainSongDTO
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public int Duration { get; set; }
        public string? ImageUrl { get; set; }
        public int PlayCount { get; set; }
        public DateTime LastPlayedAt { get; set; }
        public string? Timezone { get; set; }
        public string? ArtistName { get; set; }
        public string? AlbumTitle { get; set; }
        public int TimesPlayedByUser { get; set; }
    }
}

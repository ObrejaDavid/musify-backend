namespace Musify.DTOs.SongDTOs
{
    public class WatchAgainSongDTO
    {
        public SongDTO songDTO { get; set; } = null!;
        public DateTime LastPlayedAt { get; set; }
        public string? Timezone { get; set; }
        public int TimesPlayedByUser { get; set; }
    }
}

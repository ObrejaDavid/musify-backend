namespace Musify.DTOs.SongDTOs
{
    public class SongWithAlternativeTitlesDTO
    {
        public int SongId { get; set; }
        public string Title { get; set; } = null!;
        public int? Duration { get; set; }
        public DateTime? CreationDate { get; set; }

        public List<String>? ArtistsStageName { get; set; }

        public List<AlternativeTitleDTO>? AlternativeTitles { get; set; }

        public string? Mp3Url { get; set; }
        public string? ImageUrl { get; set; }
    }

    public class AlternativeTitleDTO
    {
        public string Title { get; set; } = null!;
        public string? Language { get; set; }
    }
}

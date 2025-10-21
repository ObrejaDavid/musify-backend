namespace Musify.DTOs.SongDTOs
{
    public class SongDTO
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;

        public string[]? ArtistsStageName { get; set; }

        public int? Duration { get; set; }
        public DateTime? CreationDate { get; set; }

        public int[]? ArtistIds { get; set; }

        public int? AlbumId { get; set; }

        public string? Mp3Url { get; set; }
        public string? ImageUrl { get; set; }
    }
}

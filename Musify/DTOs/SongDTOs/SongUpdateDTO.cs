namespace Musify.DTOs.SongDTOs
{
    public class SongUpdateDTO
    {
        public string Title { get; set; } = null!;
        public List<int>? ArtistIds { get; set; }

        public string? Mp3Url { get; set; }
        public string? ImageUrl { get; set; }
    }

}

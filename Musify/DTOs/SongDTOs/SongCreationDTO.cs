namespace Musify.DTOs.SongDTOs
{
    public class SongCreationDTO
    {
        public string Title { get; set; }
        public DateTime CreationDate { get; set; }
        public List<int> ArtistIds { get; set; }
        public int Duration { get; set; }
        public int? AlbumId { get; set; }
        public string? Mp3Url { get; set; }
        public string? ImageUrl { get; set; }
    }

}

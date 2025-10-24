namespace Musify.DTOs.SongDTOs
{
    public class SongDataForPlaylistDTO
    {
        public SongDTO songDTO { get; set; } = null!;
        public int? albumId { get; set; } = null;
        public string? albumName { get; set; } = null;
        public int trackNumber { get; set; }
    }
}

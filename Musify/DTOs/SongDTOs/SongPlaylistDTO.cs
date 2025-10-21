namespace Musify.DTOs.SongDTOs
{
    public class SongPlaylistDTO
    {
        public SongDTO song { get; set; } = null!;
        public int PlaylistId { get; set; }
        public int PlayCount { get; set; } = 0;
        public int? TrackNumber { get; set; } = null;
    }
}

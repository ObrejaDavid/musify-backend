using Domain.Entities;

namespace Musify.DTOs.SongDTOs
{
    public class SongAlbumDTO
    {
        public SongDTO song { get; set; } = null!;
        public int PlayCount { get; set; } = 0;
        public int? AlbumId { get; set; } = null;
        public int? TrackNumber { get; set; } = null;
    }
}

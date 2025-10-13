namespace Domain.Entities
{
    public class Songs
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public int Duration { get; set; }
        public DateTime? CreationDate { get; set; }
        public int PlayCount { get; set; } = 0;
        public string? Mp3Url { get; set; }
        public string? ImageUrl { get; set; }

        public int? AlbumId { get; set; }
        public Albums? Album { get; set; }
        public int? TrackNumber { get; set; } = null;

        public ICollection<SongArtists> SongArtists { get; set; } = new List<SongArtists>();
        public ICollection<SongAlternativeTitles> AlternativeTitles { get; set; } = new List<SongAlternativeTitles>();
        public ICollection<PlaylistSongs> PlaylistSongs { get; set; } = new List<PlaylistSongs>();
    }
}
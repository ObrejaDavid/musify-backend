namespace Domain.Entities
{
    public class Song
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public int Duration { get; set; }
        public DateTime? CreationDate { get; set; }
        public int PlayCount { get; set; } = 0;
        public string? Mp3Url { get; set; }
        public string? ImageUrl { get; set; }

        public int? AlbumId { get; set; }
        public Album? Album { get; set; }
        public int? TrackNumber { get; set; } = null;

        public ICollection<SongArtist> SongArtists { get; set; } = new List<SongArtist>();
        public ICollection<SongAlternativeTitles> AlternativeTitles { get; set; } = new List<SongAlternativeTitles>();
        public ICollection<PlaylistSong> PlaylistSongs { get; set; } = new List<PlaylistSong>();
        public ICollection<UserPlayHistory> UserPlayHistories { get; set; } = new List<UserPlayHistory>();
    }
}
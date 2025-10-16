namespace Domain.Entities;

public class Artist
{
    public int Id { get; set; }

    public string? StageName { get; set; }
    public string? BandName { get; set; }

    public DateTime? Birthday { get; set; }
    public string? Location { get; set; }

    public DateTime? ActiveStart { get; set; }
    public DateTime? ActiveEnd { get; set; }

    public string Type { get; set; } = null!; // "person" or "band"

    public string? FirstName { get; set; } // for "person"
    public string? LastName { get; set; }  // for "person"

    public string? ImageUrl { get; set; }

    public ICollection<SongArtist> SongArtists { get; set; } = new List<SongArtist>();
    public ICollection<Album> Albums { get; set; } = new List<Album>();

    public ICollection<Artist> Members { get; set; } = new List<Artist>(); // person
    public ICollection<Artist> Bands { get; set; } = new List<Artist>();     // band
}

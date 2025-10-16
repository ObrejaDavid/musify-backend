namespace Domain.Entities;

public class Album
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public int? ArtistId { get; set; }
    public Artist? Artist { get; set; }
    public string? Genre { get; set; }
    public DateTime? ReleaseDate { get; set; }
    public string? Label { get; set; }
    public string? ImageUrl { get; set; }
    public ICollection<Song> Songs { get; set; } = new List<Song>();
}
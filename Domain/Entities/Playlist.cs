namespace Domain.Entities;

public class Playlist
{
    public int Id { get; set; }

    public string? Name { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public string Type { get; set; } = null!; // "private" or "public"
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public ICollection<PlaylistSong> PlaylistSongs { get; set; } = new List<PlaylistSong>();

    public ICollection<PlaylistFollower> PlaylistFollowers { get; set; } = new List<PlaylistFollower>();
}

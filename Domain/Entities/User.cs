namespace Domain.Entities;

public class User
{
    public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string PasswordHash { get; set; }
    public string Country { get; set; }
    public string Role { get; set; }
    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }
    public string Token { get; set; }

    public ICollection<Playlist> Playlists { get; set; } = new List<Playlist>();
    public ICollection<PlaylistFollower> PlaylistFollowers { get; set; } = new List<PlaylistFollower>();

    public ICollection<UserPlayHistory> PlayHistory { get; set; } = new List<UserPlayHistory>();
    
    public UserAccessibilitySettings AccessibilitySettings { get; set; }
}

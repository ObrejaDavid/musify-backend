namespace Musify.DTOs.PlaylistDTOs
{
    public class PlaylistCreateDTO
    {
        public string Name { get; set;  } = null!;
        public int UserId { get; set; }
        public string Type { get; set; } = null!;
    }
}

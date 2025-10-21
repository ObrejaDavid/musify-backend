namespace Domain.Entities
{
    public class UserPlayHistory
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; } = null!;
        public int SongId { get; set; }
        public Song Song { get; set; } = null!;
        public DateTime PlayedAtUtc { get; set; } 
        public string? Timezone { get; set; }
        public int PlayCount { get; set; } = 1;
    }
}

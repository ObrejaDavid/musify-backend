using Domain.Entities;

namespace Musify.DTOs.ArtistDTOs
{
    public class ArtistCreateDTO
    {
        public string? StageName { get; set; }
        public string? Location { get; set; }
        public DateTime? ActiveStart { get; set; }
        public DateTime? ActiveEnd { get; set; }
        public DateTime? Birthday { get; set; }
        public string? FirstName { get; set; } 
        public string? LastName { get; set; }  
        public string? ImageUrl { get; set; }
    }
}

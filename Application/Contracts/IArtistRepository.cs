using Domain.Entities;

namespace Application.Contracts
{
    public interface IArtistRepository
    {
        Task<IEnumerable<Artist>> GetAllArtists();
        Task<Artist?> GetArtistById(int id);
        Task<Artist?> GetBandById(int id);
        Task<IEnumerable<Artist>> Search(string name);
        Task AddArtist(Artist artist);
        Task UpdateArtist(Artist artist);
        Task DeleteArtist(Artist artist);
        Task<IEnumerable<Artist>> GetAllBands();
        Task<IEnumerable<Artist>> GetAll();
        Task AddBand(Artist band);
        Task RemoveBand(Artist band);
    }
}

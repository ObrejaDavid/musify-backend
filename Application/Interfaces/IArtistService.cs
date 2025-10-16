using Domain.Entities;

namespace Application.Interfaces
{
    public interface IArtistService
    {
        Task<IEnumerable<Artist>> GetAllArtists();
        Task<IEnumerable<Artist>> GetAllBands();
        Task<Artist?> GetArtistById(int id);
        Task<Artist?> GetBandById(int id);
        Task<IEnumerable<Artist>> Search(string name);
        Task AddArtist(Artist dto);
        Task UpdateArtist(Artist dto);
        Task DeleteArtist(Artist artist);
        Task<IEnumerable<Artist>> GetAll();
        Task AddBand(Artist band);
        Task RemoveBand(Artist band);

        Task UpdateBand(Artist band);
    }
}

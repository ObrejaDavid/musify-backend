using Domain.Entities;

namespace Application.Contracts
{
    public interface IAlbumRepository
    {
        Task<IEnumerable<Albums>> GetAllAlbums();
        Task<IEnumerable<Albums>> GetAllArtistAlbums(int artistId);
        Task<IEnumerable<Songs>> GetAllAlbumSongs(int albumId);
        Task CreateAlbums(Albums album);
        Task UpdateAlbums(Albums updatedAlbum);
        Task<IEnumerable<Albums>> SearchAlbums(string searchQuery);
        Task<Albums?> GetAlbumsById(int id);
        Task DeleteAlbums(int id);
        Task AddSongToAlbum(int albumId, int songId);
        Task RemoveSongFromAlbum(int songId);
        Task<Albums?> GetAlbumWithSongs(int albumId);
        Task<IEnumerable<Albums>> SearchAlbumsByGenre(string searchQuery);
        Task<bool> SongExistsInAlbum(int albumId, int songId);
        Task<Albums?> GetSongAlbum(int songId);

        Task<int> GetAlbumSongPosition(int albumId, int songId);
        Task<bool> CheckAlbumPosition(int albumId, int position);
    }
}
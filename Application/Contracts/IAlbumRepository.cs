using Domain.Entities;

namespace Application.Contracts
{
    public interface IAlbumRepository
    {
        Task<IEnumerable<Album>> GetAllAlbums();
        Task<IEnumerable<Album>> GetAllArtistAlbums(int artistId);
        Task<IEnumerable<Song>> GetAllAlbumSongs(int albumId);
        Task CreateAlbums(Album album);
        Task UpdateAlbums(Album updatedAlbum);
        Task<IEnumerable<Album>> SearchAlbums(string searchQuery);
        Task<Album?> GetAlbumsById(int id);
        Task DeleteAlbums(int id);
        Task AddSongToAlbum(int albumId, int songId);
        Task RemoveSongFromAlbum(int songId);
        Task<Album?> GetAlbumWithSongs(int albumId);
        Task<IEnumerable<Album>> SearchAlbumsByGenre(string searchQuery);
        Task<bool> SongExistsInAlbum(int albumId, int songId);
        Task<Album?> GetSongAlbum(int songId);

        Task<int> GetAlbumSongPosition(int albumId, int songId);
        Task<bool> CheckAlbumPosition(int albumId, int position);
    }
}
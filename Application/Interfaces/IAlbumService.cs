using Domain.Entities;

public interface IAlbumService
{
    Task CreateAlbum(Albums album);
    Task<Albums?> GetAlbumsById(int id);
    Task<IEnumerable<Albums>> GetAllAlbums();
    Task<IEnumerable<Albums>> GetAllArtistAlbums(int artistId);
    Task<IEnumerable<Albums>> SearchAlbums(string searchQuery);
    Task UpdateAlbums(Albums album);
    Task DeleteAlbums(int id);
    Task<IEnumerable<Songs>> GetAllAlbumSongs(int id);
    Task AddSongToAlbum(int albumId, int songId);
    Task RemoveSongFromAlbum(int songId);
    Task<Albums?> GetAlbumWithSongs(int albumId);
    Task<IEnumerable<Albums>> SearchAlbumsByGenre(string searchQuery);
    Task<Albums?> GetSongAlbum(int songId);

    Task<int> GetAlbumSongPosition(int albumId, int songId);


}

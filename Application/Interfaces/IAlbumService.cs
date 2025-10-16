using Domain.Entities;

public interface IAlbumService
{
    Task CreateAlbum(Album album);
    Task<Album?> GetAlbumsById(int id);
    Task<IEnumerable<Album>> GetAllAlbums();
    Task<IEnumerable<Album>> GetAllArtistAlbums(int artistId);
    Task<IEnumerable<Album>> SearchAlbums(string searchQuery);
    Task UpdateAlbums(Album album);
    Task DeleteAlbums(int id);
    Task<IEnumerable<Song>> GetAllAlbumSongs(int id);
    Task AddSongToAlbum(int albumId, int songId);
    Task RemoveSongFromAlbum(int songId);
    Task<Album?> GetAlbumWithSongs(int albumId);
    Task<IEnumerable<Album>> SearchAlbumsByGenre(string searchQuery);
    Task<Album?> GetSongAlbum(int songId);

    Task<int> GetAlbumSongPosition(int albumId, int songId);


}

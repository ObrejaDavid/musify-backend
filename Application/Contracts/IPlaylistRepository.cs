using Domain.Entities;

namespace Application.Contracts
{
    public interface IPlaylistRepository
    {
        Task<IEnumerable<Playlist>> GetAllPlaylists();
        Task<Playlist?> GetPlaylistById(int playlistId);
        Task CreatePlaylist(Playlist playlist);
        Task UpdatePlaylist(Playlist playlist);
        Task DeletePlaylist(int playlistId);

        Task<IEnumerable<PlaylistSong>> GetSongsInPlaylist(int playlistId);
        Task AddSongToPlaylist(int playlistId, int songId);
        Task RemoveSongFromPlaylist(int playlistId, int songId);
        Task<bool> AlbumExists(int albumId);
        Task<Album?> GetAlbumWithSongs(int albumId);
        Task AddAlbumSongsToPlaylist(int playlistId, int albumId);
        Task RemoveAlbumFromPlaylist(int playlistId, int albumId);
        Task<IEnumerable<Album>> GetAlbumsFromPlaylist(int playlistId);

        Task<IEnumerable<Playlist>> GetPrivatePlaylists();
        Task<IEnumerable<Playlist>> GetPublicPlaylists();
        Task<bool> PlaylistExists(int playlistId);
        Task<IEnumerable<Playlist>> GetFollowedPlaylists(int userId);
        Task UpdatePlaylistSongsOrder(IEnumerable<PlaylistSong> songs);
        Task FollowPublicPlaylist(int playlistId, int userId);
        Task UnfollowPublicPlaylist(int playlistId, int userId);
        Task SaveChanges();
        Task<IEnumerable<Playlist>> SearchPlaylistsByName(string name);
        Task<bool> IsUserFollowingPlaylist(int playlistId, int userId);
    }
}


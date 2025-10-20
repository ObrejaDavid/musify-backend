using Domain.Entities;

namespace Application.Contracts
{
    public interface ISongRepository
    {
        Task<IEnumerable<Song>> GetAllSongs();
        Task<Song?> GetSongById(int id);
        Task<Song?> GetSongByIdWithArtists(int id);
        Task<Song> AddSong(Song song);
        Task UpdateSong(Song song);
        Task AddSongArtists(IEnumerable<SongArtist> songArtists);
        Task DeleteSong(Song song);
        Task<IEnumerable<Song>> SearchSongsByName(string name);
        Task<IEnumerable<Song>> GetTrendingSongs();

        Task<Song?> GetByIdWithAlternatives(int id);
        Task SaveChanges();
        Task<IEnumerable<Song>> GetAllArtistSongs(int artistId);
        Task RemoveSongArtists(IEnumerable<SongArtist> songArtists);
        Task AddUserPlayHistory(UserPlayHistory playHistory);
        Task<IEnumerable<Song>> GetUserWatchAgain(int userId, int limit);
        Task<IEnumerable<UserPlayHistory>> GetRecentlyPlayedByUserHistory(int userId, int limit);
        Task<(DateTime lastPlayed, int playCount)> GetUserPlayStats(int userId, int songId);
    }
}

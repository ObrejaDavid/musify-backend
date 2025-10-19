using Domain.Entities;

namespace Application.Interfaces
{
    public interface ISongService
    {
        Task<IEnumerable<Song>> GetAllSongs();

        Task<Song?> GetSongById(int id);

        Task<Song> CreateSong(Song song);
        Task UpdateSong(Song song);
        Task IncrementPlayCount(int songId);
        Task DeleteSong(int id);

        Task<IEnumerable<Song>> SearchSongsByName(string name);
        Task<IEnumerable<Song>> GetTrendingSongs();
        Task AddAlternativeTitles(int id, List<SongAlternativeTitles> alternatives);
        Task<IEnumerable<Song>> GetAllArtistSongs(int artistId);
    }
}

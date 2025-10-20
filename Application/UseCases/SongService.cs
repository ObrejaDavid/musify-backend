using Application.Contracts;
using Application.Exceptions;
using Application.Interfaces;
using Domain.Entities;

namespace Application.UseCases
{
    public class SongService : ISongService
    {
        private readonly ISongRepository _songRepository;

        public SongService(ISongRepository songRepository)
        {
            _songRepository = songRepository;
        }

        public async Task<IEnumerable<Song>> GetAllSongs()
        {
            return await _songRepository.GetAllSongs();
        }

        public async Task<Song?> GetSongById(int id)
        { 
            var song = await _songRepository.GetSongByIdWithArtists(id);
            if (song == null) 
                throw new BusinessException("Song not found");
            return song;
        }

        public async Task<Song> CreateSong(Song song)
        {
            await _songRepository.AddSong(song);
            return song;
        }

        public async Task UpdateSong(Song songModified)
        {
            var existing = await _songRepository.GetSongByIdWithArtists(songModified.Id)
                ?? throw new BusinessException("Song not found");

            existing.Title = songModified.Title;
            existing.Duration = songModified.Duration;
            existing.PlayCount = songModified.PlayCount;
            existing.Mp3Url = songModified.Mp3Url;
            existing.ImageUrl = songModified.ImageUrl;
            existing.AlbumId = songModified.AlbumId;
            existing.TrackNumber = songModified.TrackNumber;

            if (songModified.SongArtists != null && songModified.SongArtists.Any())
            {
                var toRemove = existing.SongArtists.ToList();
                await _songRepository.RemoveSongArtists(toRemove);

                var newSongArtists = songModified.SongArtists.Select(sa => new SongArtist
                {
                    SongId = existing.Id,
                    ArtistId = sa.ArtistId
                }).ToList();

                await _songRepository.AddSongArtists(newSongArtists);
            }

            await _songRepository.SaveChanges();
        }

        public async Task IncrementPlayCount(int songId)
        {
            var song = await _songRepository.GetSongById(songId)
                ?? throw new BusinessException("Song not found");

            song.PlayCount++;
            await _songRepository.SaveChanges();
        }

        public async Task DeleteSong(int id)
        {
            var song = await _songRepository.GetSongById(id) 
                ?? throw new BusinessException($"Deletion could not be performed because song with id {id} does not exist");
            await _songRepository.DeleteSong(song);
        }

        public async Task<IEnumerable<Song>> SearchSongsByName(string name)
        {
            return await _songRepository.SearchSongsByName(name);
        }


        public async Task<IEnumerable<Song>> GetTrendingSongs()
        {
            return await _songRepository.GetTrendingSongs();
        }

        public async Task AddAlternativeTitles(int id, List<SongAlternativeTitles> alternatives)
        {
            if (alternatives == null)
                throw new BusinessException($"{nameof(alternatives)} is null");

            var song = await _songRepository.GetByIdWithAlternatives(id)
                       ?? throw new BusinessException($"Song with {id} not found");

            foreach (var alt in alternatives)
            {
                alt.SongId = id;
                alt.Song = null!;
                bool exists = song.AlternativeTitles
                    .Any(e =>
                        e.AlternativeTitle == alt.AlternativeTitle &&
                        e.Language == alt.Language
                    );
                if (exists)
                    continue;

                song.AlternativeTitles.Add(alt);
            }

            await _songRepository.SaveChanges();
        }

        public async Task<IEnumerable<Song>> GetAllArtistSongs(int artistId)
        {
            return await _songRepository.GetAllArtistSongs(artistId);
        }

        public async Task RecordUserPlay(int userId, int songId, DateTime playedAtUtc, string? timezone)
        {
            var playHistory = new UserPlayHistory
            {
                UserId = userId,
                SongId = songId,
                PlayedAtUtc = playedAtUtc,
                Timezone = timezone
            };

            await _songRepository.AddUserPlayHistory(playHistory);
            await _songRepository.SaveChanges();
        }


        public async Task<IEnumerable<Song>> GetUserWatchAgain(int userId, int limit = 20)
        {
            return await _songRepository.GetUserWatchAgain(userId, limit);
        }

        public async Task<IEnumerable<UserPlayHistory>> GetRecentlyPlayedByUserHistory(int userId, int limit = 10)
        {
            return await _songRepository.GetRecentlyPlayedByUserHistory(userId, limit);
        }

        public async Task<(DateTime lastPlayed, int playCount)> GetUserPlayStats(int userId, int songId)
        {
            return await _songRepository.GetUserPlayStats(userId, songId);
        }
    }
}

using Application.Contracts;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class SongRepository : ISongRepository
    {
        private readonly MusifyDbContext _context = null!;

        public SongRepository(MusifyDbContext context)
        {
            this._context = context;
        }

        public async Task<IEnumerable<Song>> GetAllSongs()
        {
            return await _context.Songs
                    .Include(s => s.SongArtists)
                    .ThenInclude(sa => sa.Artist)
                    .ToListAsync();
        }

        public async Task<Song?> GetSongById(int id)
        {
            return await _context.Songs
                    .Include(s => s.SongArtists)
                        .ThenInclude(sa => sa.Artist)
                    .Include(s => s.Album)
                    .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<Song?> GetSongByIdWithArtists(int id)
        {
            return await _context.Songs
                .Include(s => s.SongArtists)
                .ThenInclude(sa => sa.Artist)
                .FirstOrDefaultAsync(s => s.Id == id);
        }


        public async Task<Song> AddSong(Song song)
        {
            await _context.Songs.AddAsync(song);
            await SaveChanges();
            return song;
        }

        public async Task UpdateSong(Song song)
        {
            await SaveChanges();
        }

        public async Task SaveChanges()
        {
            await _context.SaveChangesAsync();
        }

        public async Task DeleteSong(Song song)
        {
            _context.Songs.Remove(song);
            await SaveChanges();
        }

        public async Task<IEnumerable<Song>> SearchSongsByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return Enumerable.Empty<Song>();

            var pattern = $"%{name}%";

            var songs = await _context.Songs
                .Include(s => s.AlternativeTitles)
                .Include(s => s.SongArtists)
                .ThenInclude(sa => sa.Artist)
                .Where(s =>
                    EF.Functions.Like(s.Title, pattern)
                    || s.AlternativeTitles.Any(at =>
                        at.AlternativeTitle != null
                        && EF.Functions.Like(at.AlternativeTitle, pattern)
                    )
                )
                .AsNoTracking()
                .ToListAsync();

            foreach (var song in songs)
            {
                foreach (var alt in song.AlternativeTitles)
                {
                    alt.Song = null!;
                }
            }

            return songs;
        }



        public async Task<Song?> GetByIdWithAlternatives(int id)
        {
            return await _context.Songs
                .Include(s => s.AlternativeTitles)
                .Include(s => s.SongArtists)
                .ThenInclude(sa => sa.Artist)
                .FirstOrDefaultAsync(s => s.Id == id);
        }


        public async Task<IEnumerable<Song>> GetTrendingSongs()
        {
            return await _context.Songs
                .Include(s => s.SongArtists)
                    .ThenInclude(sa => sa.Artist)
                .Include(s => s.Album)
                    .ThenInclude(a => a.Artist)  // if needed
                .OrderByDescending(s => s.PlayCount)
                .Take(10)  // or however many trending songs you want
                .AsNoTracking()  // Important for consistency
                .ToListAsync();
        }

        public async Task<IEnumerable<Song>> GetAllArtistSongs(int artistId)
        {
            return await _context.Songs
                      .Where(s => s.SongArtists.Any(sa => sa.ArtistId == artistId))
                      .Include(s => s.SongArtists)
                      .ThenInclude(sa => sa.Artist)
                      .ToListAsync();

        }

        public async Task RemoveSongArtists(IEnumerable<SongArtist> songArtists)
        {
            _context.SongArtists.RemoveRange(songArtists);
            await SaveChanges();
        }

        public async Task AddSongArtists(IEnumerable<SongArtist> songArtists)
        {
            _context.Set<SongArtist>().AddRange(songArtists);
            await SaveChanges();
        }

        public async Task AddUserPlayHistory(UserPlayHistory playHistory)
        {
            var existing = await _context.UserPlayHistories
                .FirstOrDefaultAsync(uph => uph.UserId == playHistory.UserId && uph.SongId == playHistory.SongId);

            if (existing == null)
            {
                _context.UserPlayHistories.Add(playHistory);
            }
            else
            {
                existing.PlayedAtUtc = playHistory.PlayedAtUtc;
                existing.Timezone = playHistory.Timezone;
                _context.UserPlayHistories.Update(existing);
            }

            await SaveChanges();
        }

        public async Task<IEnumerable<Song>> GetUserWatchAgain(int userId, int limit)
        {
            var watchAgainSongs = await _context.UserPlayHistories
                .Where(uph => uph.UserId == userId)
                .GroupBy(uph => uph.SongId)
                .Where(g => g.Count() >= 2) 
                .OrderByDescending(g => g.Max(uph => uph.PlayedAtUtc)) 
                .Take(limit)
                .Select(g => g.Key)
                .ToListAsync();

            var songs = await _context.Songs
                .Where(s => watchAgainSongs.Contains(s.Id))
                .Include(s => s.SongArtists)
                    .ThenInclude(sa => sa.Artist)
                .Include(s => s.Album)
                .ToListAsync();

            return watchAgainSongs.Select(id => songs.First(s => s.Id == id));
        }

        public async Task<IEnumerable<UserPlayHistory>> GetRecentlyPlayedByUserHistory(int userId, int limit)
        {
            var histories = await _context.UserPlayHistories
                .Where(uph => uph.UserId == userId)
                .Include(uph => uph.Song)
                    .ThenInclude(s => s.SongArtists)
                .Include(uph => uph.Song)
                    .ThenInclude(s => s.Album)
                .OrderByDescending(uph => uph.PlayedAtUtc)
                .ToListAsync();

            // Group by SongId and select the most recent play for each song
            var recent = histories
                .GroupBy(uph => uph.SongId)
                .Select(g => g.OrderByDescending(uph => uph.PlayedAtUtc).First())
                .Take(limit);

            return recent;
        }

        public async Task<(DateTime lastPlayed, int playCount)> GetUserPlayStats(int userId, int songId)
        {
            var stats = await _context.UserPlayHistories
                .Where(uph => uph.UserId == userId && uph.SongId == songId)
                .GroupBy(uph => uph.SongId)
                .Select(g => new {
                    LastPlayed = g.Max(uph => uph.PlayedAtUtc),
                    PlayCount = g.Count()
                })
                .FirstOrDefaultAsync();

            return stats != null ? (stats.LastPlayed, stats.PlayCount) : (DateTime.UtcNow, 0);
        }
    }
}

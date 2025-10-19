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

        public async Task RecordUserPlay(int userId, int songId)
        {
            var existingEntry = await _context.UserPlayHistories
                .Where(uph => uph.UserId == userId && uph.SongId == songId)
                .OrderByDescending(uph => uph.PlayedAt)
                .FirstOrDefaultAsync();

            if (existingEntry == null || existingEntry.PlayedAt < DateTime.UtcNow.AddSeconds(-30))
            {
                var playHistory = new UserPlayHistory
                {
                    UserId = userId,
                    SongId = songId,
                    PlayedAt = DateTime.UtcNow
                };

                await _context.UserPlayHistories.AddAsync(playHistory);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Song>> GetUserWatchAgain(int userId, int limit)
        {
            var watchAgainSongs = await _context.UserPlayHistories
                .Where(uph => uph.UserId == userId)
                .GroupBy(uph => uph.SongId)
                .Where(g => g.Count() >= 2) 
                .OrderByDescending(g => g.Max(uph => uph.PlayedAt)) 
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

        public async Task<IEnumerable<Song>> GetRecentlyPlayedByUser(int userId, int limit)
        {
            var recentSongIds = await _context.UserPlayHistories
                .Where(uph => uph.UserId == userId)
                .OrderByDescending(uph => uph.PlayedAt)
                .Select(uph => uph.SongId)
                .Distinct()
                .Take(limit)
                .ToListAsync();

            var songs = await _context.Songs
                .Where(s => recentSongIds.Contains(s.Id))
                .Include(s => s.SongArtists)
                    .ThenInclude(sa => sa.Artist)
                .Include(s => s.Album)
                .ToListAsync();

            return recentSongIds.Select(id => songs.First(s => s.Id == id));
        }

        public async Task<(DateTime lastPlayed, int playCount)> GetUserPlayStats(int userId, int songId)
        {
            var stats = await _context.UserPlayHistories
                .Where(uph => uph.UserId == userId && uph.SongId == songId)
                .GroupBy(uph => uph.SongId)
                .Select(g => new {
                    LastPlayed = g.Max(uph => uph.PlayedAt),
                    PlayCount = g.Count()
                })
                .FirstOrDefaultAsync();

            return stats != null ? (stats.LastPlayed, stats.PlayCount) : (DateTime.UtcNow, 0);
        }
    }
}

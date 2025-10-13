using Application.Contracts;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class AlbumRepository : IAlbumRepository
{
    private readonly MusifyDbContext _context;

    public AlbumRepository(MusifyDbContext context)
    {
        _context = context;
    }

    public async Task AddSongToAlbum(int albumId, int songId)
    {
        var song = await _context.Songs.FindAsync(songId);
        if (song != null)
        {
            song.AlbumId = albumId;
            await _context.SaveChangesAsync();
        }
    }

    public async Task CreateAlbums(Albums album)
    {
        await _context.AddAsync(album);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAlbums(int id)
    {
        var album = await _context.Albums.FindAsync(id);
        if (album != null)
        {
            // Remove album reference from all songs in this album
            var songs = await _context.Songs.Where(s => s.AlbumId == id).ToListAsync();
            foreach (var song in songs)
            {
                song.AlbumId = null;
            }

            _context.Albums.Remove(album);
            await _context.SaveChangesAsync();
        }
    }

    public async Task RemoveSongFromAlbum(int songId)
    {
        var song = await _context.Songs.FindAsync(songId);
        if (song != null)
        {
            song.AlbumId = null;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<Albums?> GetAlbumsById(int id)
    {
        return await _context.Albums.FindAsync(id);
    }

    public async Task<Albums?> GetAlbumWithSongs(int albumId)
    {
        return await _context.Albums
            .Include(a => a.Songs)
                .ThenInclude(s => s.SongArtists)
                .ThenInclude(sa => sa.Artist)
            .FirstOrDefaultAsync(a => a.Id == albumId);
    }

    public async Task<IEnumerable<Albums>> GetAllAlbums()
        => await _context.Albums.ToListAsync();

    public async Task<IEnumerable<Songs>> GetAllAlbumSongs(int albumId)
    {
        return await _context.Songs
            .Where(s => s.AlbumId == albumId)
            .Include(s => s.SongArtists)
            .ThenInclude(sa => sa.Artist)
            .ToListAsync();
    }

    public async Task<IEnumerable<Albums>> GetAllArtistAlbums(int artistId)
        => await _context.Albums.Where(a => a.ArtistId == artistId).ToListAsync();

    public async Task<IEnumerable<Albums>> SearchAlbums(string searchQuery)
    {
        return await _context.Albums
                      .Where(a => a.Title.Contains(searchQuery))
                      .ToListAsync();
    }

    public async Task<IEnumerable<Albums>> SearchAlbumsByGenre(string searchQuery)
    {
        return await _context.Albums
                       .Where(a => a.Genre.Contains(searchQuery))
                       .ToListAsync();
    }

    public async Task UpdateAlbums(Albums updatedAlbum)
    {
        var existing = await _context.Albums.FindAsync(updatedAlbum.Id);
        if (existing != null)
        {
            existing.Title = updatedAlbum.Title;
            existing.Description = updatedAlbum.Description;
            existing.Genre = updatedAlbum.Genre;
            existing.ReleaseDate = updatedAlbum.ReleaseDate;
            existing.Label = updatedAlbum.Label;
            existing.ArtistId = updatedAlbum.ArtistId;
            existing.ImageUrl = updatedAlbum.ImageUrl;

            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> SongExistsInAlbum(int albumId, int songId)
    {
        return await _context.Songs
            .AnyAsync(s => s.Id == songId && s.AlbumId == albumId);
    }

    public async Task<Albums?> GetSongAlbum(int songId)
    {
        var song = await _context.Songs
            .Include(s => s.Album)
            .FirstOrDefaultAsync(s => s.Id == songId);

        return song?.Album;
    }

    public async Task<int> GetAlbumSongPosition(int albumId, int songId)
    {
        var song = await _context.Songs
            .Where(s => s.AlbumId == albumId && s.Id == songId)
            .FirstOrDefaultAsync();

        if (song == null )
        {
            throw new InvalidOperationException("Song not found in the specified album.");
        }
        if (!song.TrackNumber.HasValue)
        {
            throw new InvalidOperationException("Song position is not set.");
        }

        return song.TrackNumber.Value;
    }

    public async Task<bool> CheckAlbumPosition(int albumId, int position)
    {
        return await _context.Songs
            .AnyAsync(s => s.AlbumId == albumId && s.TrackNumber == position);
    }
}

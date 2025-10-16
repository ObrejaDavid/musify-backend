using Domain.Entities;
using Infrastructure.Data;
using Application.Contracts;
using Microsoft.EntityFrameworkCore;
using Domain.Enums;

namespace Infrastructure.Repositories
{
    public class ArtistRepository: IArtistRepository
    {
        private readonly MusifyDbContext _context;

        public  ArtistRepository(MusifyDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Artist>> GetAllArtists()
        {
            return await _context.Artists
                                .Where(a => a.Type == ArtistEnum.person.ToString())
                                .Include(a => a.Members)
                                .Include(a => a.Bands)
                                .Include(a => a.Albums)
                                .Include(a => a.SongArtists)
                                    .ThenInclude(sa => sa.Song)
                                .ToListAsync();
        }

        public async Task<IEnumerable<Artist>> GetAll()
        {
            return await _context.Artists
                                .Include(a => a.Members)
                                .Include(a => a.Bands)
                                .Include(a => a.Albums)
                                .Include(a => a.SongArtists)
                                    .ThenInclude(sa => sa.Song)
                                .ToListAsync();
        }

        public async Task<Artist?> GetArtistById(int id)
        {
            return await _context.Artists
                .Include(a => a.Members)
                .Include(a => a.Bands)
                .Include(a => a.Albums)
                .Include(a => a.SongArtists)
                     .ThenInclude(sa => sa.Song)
                .FirstOrDefaultAsync(a => a.Id == id && a.Type == ArtistEnum.person.ToString());
        }

        public async Task<Artist?> GetBandById(int id)
        {
            return await _context.Artists
                .Include(a => a.Members)
                .Include(a => a.Bands)
                .Include(a => a.Albums)
                .Include(a => a.SongArtists)
                     .ThenInclude(sa => sa.Song)
                .FirstOrDefaultAsync(a => a.Id == id && a.Type == ArtistEnum.band.ToString());
        }

        public async Task AddArtist(Artist artist)
        {
            _context.Artists.Add(artist);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateArtist(Artist artist)
        {
            await _context.SaveChangesAsync();
        }

        public async Task DeleteArtist(Artist artist)
        {
            _context.Artists.Remove(artist);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Artist>> GetAllBands()
        {
            return await _context.Artists.Where(a => a.Type == ArtistEnum.band.ToString())
                                .Include(a => a.Members)
                                .Include(a => a.Bands)
                                .Include(a => a.Albums)
                                .Include(a => a.SongArtists)
                                    .ThenInclude(sa => sa.Song)
                                .ToListAsync();
        }

        public async Task AddBand(Artist band)
        {
            _context.Artists.Add(band);
            await _context.SaveChangesAsync();
        }

        public async Task RemoveBand(Artist band)
        {
            _context.Artists.Remove(band);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Artist>> Search(string name)
        {
            name = name.ToLower();

            return await _context.Artists
                        .Include(a => a.Members)
                        .Include(a => a.Bands)
                        .Include(a => a.Albums)
                        .Include(a => a.SongArtists)
                            .ThenInclude(sa => sa.Song)
                        .Where(a =>
                            a.FirstName.ToLower().Contains(name) ||
                            a.LastName.ToLower().Contains(name) ||
                            a.StageName.ToLower().Contains(name) ||
                            a.BandName.ToLower().Contains(name)
                        )
                        .ToListAsync();
        }

    }
}

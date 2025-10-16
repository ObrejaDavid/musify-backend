using Application.Contracts;
using Application.Exceptions;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;

namespace Application.UseCases
{
    public class ArtistService:IArtistService
    {
        private readonly IArtistRepository _repo;

        public ArtistService(IArtistRepository repo)
        {
            _repo = repo;
        }


        public async Task<IEnumerable<Artist>> GetAllArtists()
        {
            return await _repo.GetAllArtists();
        }

        public async Task<IEnumerable<Artist>> GetAll()
        {
            return await _repo.GetAll();
        }

        public async Task<Artist?> GetArtistById(int id)
        {
            var artist = await _repo.GetArtistById(id);

            if (artist == null) {
                throw new BusinessException("Artist not found");
            }

            return artist;
        }

        public async Task<Artist?> GetBandById(int id)
        {
            var artist = await _repo.GetBandById(id);

            if (artist == null)
            {
                throw new BusinessException("Artist not found");
            }

            return artist;
        }

        public async Task AddArtist(Artist artist)
        {
            if (artist == null) 
            {
                throw new BusinessException("Artist is null");
            }
            await _repo.AddArtist(artist);
        }

        public async Task UpdateArtist(Artist artist)
        {
            var existingArtist = await _repo.GetArtistById(artist.Id);

            if (existingArtist == null)
            {
                throw new BusinessException("Artist is null");
            }

            if (existingArtist.Type != artist.Type) {
                throw new BusinessException("Artist found doesn't match type");
            }

            existingArtist.ActiveStart = artist.ActiveStart;
            existingArtist.ActiveEnd = artist.ActiveEnd;
            existingArtist.Location = artist.Location;
            existingArtist.StageName = artist.StageName;
            existingArtist.ImageUrl = artist.ImageUrl;

            await _repo.UpdateArtist(existingArtist);
        }

        public async Task DeleteArtist(Artist artist)
        {
            if (artist == null)
            {
                throw new BusinessException("Artist is null");
            }

           await _repo.DeleteArtist(artist);
        }

        public Task<IEnumerable<Artist>> GetAllBands()
        {
            return _repo.GetAllBands();
        }

        public async Task AddBand(Artist band)
        {
            if (band == null) 
            {
                throw new BusinessException("Band is null");
            }
            await _repo.AddArtist(band);
        }

        public async Task RemoveBand(Artist band)
        {
            if (band == null)
            {
                throw new BusinessException("Artist-person or Artist-band is null");
            }
            await _repo.DeleteArtist(band);
        }

        public async Task UpdateBand(Artist band)
        {
            var existingBand = await _repo.GetBandById(band.Id);
            if (existingBand == null)
            {
                throw new BusinessException("Band is null");
            }
            if (existingBand.Type != band.Type)
            {
                throw new BusinessException("Artist found doesn't match type");
            }
            existingBand.ActiveStart = band.ActiveStart;
            existingBand.ActiveEnd = band.ActiveEnd;
            existingBand.BandName = band.BandName;
            existingBand.Location = band.Location;
            existingBand.ImageUrl = band.ImageUrl;
            await _repo.UpdateArtist(existingBand);
        }

        public async Task<IEnumerable<Artist>> Search(string name) 
        {
            return await _repo.Search(name);    
        }

    }
}

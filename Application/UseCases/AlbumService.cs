using Application.Contracts;
using Application.Exceptions;
using Domain.Entities;

namespace Application.UseCases
{
    public class AlbumService : IAlbumService
    {
        private readonly IAlbumRepository _repository;
        private readonly IArtistRepository _artistRepository;
        private readonly ISongRepository _songRepository;

        public AlbumService(IAlbumRepository repository, IArtistRepository artistRepository, ISongRepository songRepository)
        {
            _repository = repository;
            _artistRepository = artistRepository;
            _songRepository = songRepository;
        }

        public async Task CreateAlbum(Albums album)
        {
            if (album.ArtistId.HasValue && await _artistRepository.GetArtistById(album.ArtistId.Value) == null)
            {
                throw new BusinessException($"Artist {album.ArtistId.Value} doesn't exist!");
            }
            await _repository.CreateAlbums(album);
        }

        public async Task<Albums?> GetAlbumsById(int id)
        {
            var album = await _repository.GetAlbumsById(id);

            if (album == null)
                throw new BusinessException($"Album {id} doesn't exist!");

            return album;
        }

        public async Task<IEnumerable<Albums>> GetAllAlbums()
        {
            var albums = await _repository.GetAllAlbums();
            return albums;
        }

        public async Task<IEnumerable<Albums>> GetAllArtistAlbums(int artistId)
        {
            if (await _artistRepository.GetArtistById(artistId) == null)
                throw new BusinessException($"Artist {artistId} doesn't exist!");

            var albums = await _repository.GetAllArtistAlbums(artistId);
            return albums;
        }

        public async Task<IEnumerable<Albums>> SearchAlbums(string searchQuery)
        {
            var albums = await _repository.SearchAlbums(searchQuery);
            return albums;
        }

        public async Task UpdateAlbums(Albums album)
        {
            if (album.ArtistId.HasValue && await _artistRepository.GetArtistById(album.ArtistId.Value) == null)
                throw new BusinessException($"Artist {album.ArtistId.Value} doesn't exist!");

            await _repository.UpdateAlbums(album);
        }

        public async Task DeleteAlbums(int id)
        {
            if (await _repository.GetAlbumsById(id) == null)
                throw new BusinessException($"Album {id} doesn't exist!");

            await _repository.DeleteAlbums(id);
        }

        public async Task<IEnumerable<Songs>> GetAllAlbumSongs(int id)
        {
            if (await _repository.GetAlbumsById(id) == null)
                throw new BusinessException($"Album {id} doesn't exist!");

            return await _repository.GetAllAlbumSongs(id);
        }

        public async Task AddSongToAlbum(int albumId, int songId)
        {
            if (await _repository.GetAlbumsById(albumId) == null)
                throw new BusinessException($"Album {albumId} doesn't exist!");

            if (await _songRepository.GetSongById(songId) == null)
                throw new BusinessException($"Song {songId} doesn't exist!");

            if (await _repository.SongExistsInAlbum(albumId, songId))
                throw new BusinessException($"Song {songId} already exists in album {albumId}!");

            // Check if song is already in another album
            var currentAlbum = await _repository.GetSongAlbum(songId);
            if (currentAlbum != null)
                throw new BusinessException($"Song {songId} is already in album {currentAlbum.Id}. A song can only belong to one album.");

            await _repository.AddSongToAlbum(albumId, songId);
        }

        public async Task RemoveSongFromAlbum(int songId)
        {
            if (await _songRepository.GetSongById(songId) == null)
                throw new BusinessException($"Song {songId} doesn't exist!");

            var currentAlbum = await _repository.GetSongAlbum(songId);
            if (currentAlbum == null)
                throw new BusinessException($"Song {songId} is not in any album!");

            await _repository.RemoveSongFromAlbum(songId);
        }

        public async Task<Albums?> GetAlbumWithSongs(int albumId)
        {
            if (await _repository.GetAlbumsById(albumId) == null)
                throw new BusinessException($"Album {albumId} doesn't exist!");

            return await _repository.GetAlbumWithSongs(albumId);
        }

        public async Task<IEnumerable<Albums>> SearchAlbumsByGenre(string searchQuery)
        {
            return await _repository.SearchAlbumsByGenre(searchQuery);
        }

        public async Task<Albums?> GetSongAlbum(int songId)
        {
            if (await _songRepository.GetSongById(songId) == null)
                throw new BusinessException($"Song {songId} doesn't exist!");

            return await _repository.GetSongAlbum(songId);
        }

        public async Task<int> GetAlbumSongPosition(int albumId, int songId)
        {
            return await _repository.GetAlbumSongPosition(albumId, songId);
        }

        public async Task<bool> CheckAlbumPosition(int albumId, int position)
        {
            return await _repository.CheckAlbumPosition(albumId, position);
        }
    }
}

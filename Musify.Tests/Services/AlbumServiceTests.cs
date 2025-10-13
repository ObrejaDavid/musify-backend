using Application.Contracts;
using Application.Exceptions;
using Application.UseCases;
using Domain.Entities;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Musify.Tests.Services
{
    public class AlbumServiceTests
    {
        private readonly Mock<IAlbumRepository> _albumRepoMock;
        private readonly Mock<IArtistRepository> _artistRepoMock;
        private readonly Mock<ISongRepository> _songRepoMock;
        private readonly AlbumService _service;

        public AlbumServiceTests()
        {
            _albumRepoMock = RepositoryMock.GetAlbumMock();
            _artistRepoMock = new Mock<IArtistRepository>();
            _songRepoMock = new Mock<ISongRepository>();
            _service = new AlbumService(_albumRepoMock.Object, _artistRepoMock.Object, _songRepoMock.Object);
        }

        [Fact]
        public async Task GetAllAlbums_ReturnsAllAlbums()
        {
            var result = await _service.GetAllAlbums();
            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task GetAlbumsById_ValidId_ReturnsAlbum()
        {
            var result = await _service.GetAlbumsById(1);
            Assert.NotNull(result);
            Assert.Equal("Debut Album", result.Title);
        }

        [Fact]
        public async Task GetAlbumsById_InvalidId_ThrowsException()
        {
            await Assert.ThrowsAsync<BusinessException>(() => _service.GetAlbumsById(99));
        }

        [Fact]
        public async Task GetAllArtistAlbums_ValidArtistId_ReturnsAlbums()
        {
            _artistRepoMock.Setup(r => r.GetArtistById(4)).ReturnsAsync(new Artists { Id = 4 });
            var result = await _service.GetAllArtistAlbums(4);
            Assert.Single(result);
        }

        [Fact]
        public async Task GetAllArtistAlbums_InvalidArtistId_ThrowsException()
        {
            await Assert.ThrowsAsync<BusinessException>(() => _service.GetAllArtistAlbums(99));
        }

        [Fact]
        public async Task CreateAlbum_WithValidArtist_CreatesAlbum()
        {
            var newAlbum = new Albums
            {
                Id = 3,
                Title = "New Album",
                ArtistId = 1
            };

            _artistRepoMock.Setup(r => r.GetArtistById(1)).ReturnsAsync(new Artists { Id = 1 });

            await _service.CreateAlbum(newAlbum);

            _albumRepoMock.Verify(r => r.CreateAlbums(It.Is<Albums>(a => a.Title == "New Album")), Times.Once);
        }

        [Fact]
        public async Task CreateAlbum_InvalidArtist_ThrowsException()
        {
            var album = new Albums { ArtistId = 999 };

            await Assert.ThrowsAsync<BusinessException>(() => _service.CreateAlbum(album));
        }

        [Fact]
        public async Task AddSongToAlbum_ValidInputs_AddsSuccessfully()
        {
            // Arrange
            int albumId = 1;
            int songId = 3;

            _albumRepoMock.Setup(r => r.GetAlbumsById(albumId)).ReturnsAsync(new Albums { Id = albumId });
            _songRepoMock.Setup(r => r.GetSongById(songId)).ReturnsAsync(new Songs { Id = songId });
            _albumRepoMock.Setup(r => r.SongExistsInAlbum(albumId, songId)).ReturnsAsync(false);
            _albumRepoMock.Setup(r => r.GetSongAlbum(songId)).ReturnsAsync((Albums?)null); // Song not in any album

            // Act
            await _service.AddSongToAlbum(albumId, songId);

            // Assert
            _albumRepoMock.Verify(r => r.AddSongToAlbum(albumId, songId), Times.Once);
        }

        [Fact]
        public async Task AddSongToAlbum_SongAlreadyInSameAlbum_ThrowsException()
        {
            int albumId = 2;
            int songId = 3;

            _albumRepoMock.Setup(r => r.GetAlbumsById(albumId)).ReturnsAsync(new Albums { Id = albumId });
            _songRepoMock.Setup(r => r.GetSongById(songId)).ReturnsAsync(new Songs { Id = songId });
            _albumRepoMock.Setup(r => r.SongExistsInAlbum(albumId, songId)).ReturnsAsync(true);

            await Assert.ThrowsAsync<BusinessException>(() => _service.AddSongToAlbum(albumId, songId));
        }

        [Fact]
        public async Task AddSongToAlbum_SongAlreadyInDifferentAlbum_ThrowsException()
        {
            int albumId = 1;
            int songId = 3;
            var existingAlbum = new Albums { Id = 2, Title = "Different Album" };

            _albumRepoMock.Setup(r => r.GetAlbumsById(albumId)).ReturnsAsync(new Albums { Id = albumId });
            _songRepoMock.Setup(r => r.GetSongById(songId)).ReturnsAsync(new Songs { Id = songId });
            _albumRepoMock.Setup(r => r.SongExistsInAlbum(albumId, songId)).ReturnsAsync(false);
            _albumRepoMock.Setup(r => r.GetSongAlbum(songId)).ReturnsAsync(existingAlbum);

            var ex = await Assert.ThrowsAsync<BusinessException>(() => _service.AddSongToAlbum(albumId, songId));
            Assert.Contains("already in album", ex.Message);
        }

        [Fact]
        public async Task RemoveSongFromAlbum_SongExistsInAlbum_RemovesSuccessfully()
        {
            int songId = 2;
            var album = new Albums { Id = 1, Title = "Test Album" };

            _songRepoMock.Setup(r => r.GetSongById(songId)).ReturnsAsync(new Songs { Id = songId });
            _albumRepoMock.Setup(r => r.GetSongAlbum(songId)).ReturnsAsync(album);

            await _service.RemoveSongFromAlbum(songId);

            _albumRepoMock.Verify(r => r.RemoveSongFromAlbum(songId), Times.Once);
        }

        [Fact]
        public async Task RemoveSongFromAlbum_SongNotInAnyAlbum_ThrowsBusinessException()
        {
            int songId = 2;

            _songRepoMock.Setup(r => r.GetSongById(songId)).ReturnsAsync(new Songs { Id = songId });
            _albumRepoMock.Setup(r => r.GetSongAlbum(songId)).ReturnsAsync((Albums?)null);

            var ex = await Assert.ThrowsAsync<BusinessException>(() => _service.RemoveSongFromAlbum(songId));
            Assert.Equal("Song 2 is not in any album!", ex.Message);
        }

        [Fact]
        public async Task GetAlbumWithSongs_ValidAlbumId_ReturnsAlbumWithSongs()
        {
            int albumId = 1;
            var albumWithSongs = new Albums
            {
                Id = albumId,
                Title = "Test Album",
                Songs = new List<Songs>
                {
                    new Songs { Id = 1, Title = "Song 1", AlbumId = albumId },
                    new Songs { Id = 2, Title = "Song 2", AlbumId = albumId }
                }
            };

            _albumRepoMock.Setup(r => r.GetAlbumsById(albumId)).ReturnsAsync(new Albums { Id = albumId });
            _albumRepoMock.Setup(r => r.GetAlbumWithSongs(albumId)).ReturnsAsync(albumWithSongs);

            var result = await _service.GetAlbumWithSongs(albumId);

            Assert.NotNull(result);
            Assert.Equal("Test Album", result.Title);
            Assert.Equal(2, result.Songs.Count);
        }

        [Fact]
        public async Task GetSongAlbum_SongInAlbum_ReturnsAlbum()
        {
            int songId = 2;
            var album = new Albums { Id = 1, Title = "Test Album" };

            _songRepoMock.Setup(r => r.GetSongById(songId)).ReturnsAsync(new Songs { Id = songId });
            _albumRepoMock.Setup(r => r.GetSongAlbum(songId)).ReturnsAsync(album);

            var result = await _service.GetSongAlbum(songId);

            Assert.NotNull(result);
            Assert.Equal("Test Album", result.Title);
        }

        [Fact]
        public async Task GetSongAlbum_SongNotInAlbum_ReturnsNull()
        {
            int songId = 2;

            _songRepoMock.Setup(r => r.GetSongById(songId)).ReturnsAsync(new Songs { Id = songId });
            _albumRepoMock.Setup(r => r.GetSongAlbum(songId)).ReturnsAsync((Albums?)null);

            var result = await _service.GetSongAlbum(songId);

            Assert.Null(result);
        }

        [Fact]
        public async Task SearchAlbumsByGenre_ReturnsAlbums()
        {
            var albums = new List<Albums> { new Albums { Id = 1 } };
            _albumRepoMock.Setup(r => r.SearchAlbumsByGenre("rock")).ReturnsAsync(albums);

            var result = await _service.SearchAlbumsByGenre("rock");

            Assert.Single(result);
            Assert.Equal(1, result.First().Id);
        }

        [Fact]
        public async Task SearchAlbums_ReturnsAlbums()
        {
            var albums = new List<Albums> { new Albums { Id = 2 } };
            _albumRepoMock.Setup(r => r.SearchAlbums("love")).ReturnsAsync(albums);

            var result = await _service.SearchAlbums("love");

            Assert.Single(result);
            Assert.Equal(2, result.First().Id);
        }

        [Fact]
        public async Task DeleteAlbums_AlbumExists_DeletesSuccessfully()
        {
            _albumRepoMock.Setup(r => r.GetAlbumsById(1)).ReturnsAsync(new Albums());
            _albumRepoMock.Setup(r => r.DeleteAlbums(1)).Returns(Task.CompletedTask);

            await _service.DeleteAlbums(1);

            _albumRepoMock.Verify(r => r.DeleteAlbums(1), Times.Once);
        }

        [Fact]
        public async Task DeleteAlbums_AlbumNotFound_ThrowsBusinessException()
        {
            _albumRepoMock.Setup(r => r.GetAlbumsById(1)).ReturnsAsync((Albums?)null);

            var ex = await Assert.ThrowsAsync<BusinessException>(() => _service.DeleteAlbums(1));
            Assert.Equal("Album 1 doesn't exist!", ex.Message);
        }

        [Fact]
        public async Task UpdateAlbums_ArtistExists_UpdatesSuccessfully()
        {
            var album = new Albums { Id = 1, ArtistId = 2 };
            _artistRepoMock.Setup(r => r.GetArtistById(2)).ReturnsAsync(new Artists());
            _albumRepoMock.Setup(r => r.UpdateAlbums(album)).Returns(Task.CompletedTask);

            await _service.UpdateAlbums(album);

            _albumRepoMock.Verify(r => r.UpdateAlbums(album), Times.Once);
        }

        [Fact]
        public async Task UpdateAlbums_ArtistNotExists_ThrowsBusinessException()
        {
            var album = new Albums { Id = 1, ArtistId = 2 };
            _artistRepoMock.Setup(r => r.GetArtistById(2)).ReturnsAsync((Artists?)null);

            var ex = await Assert.ThrowsAsync<BusinessException>(() => _service.UpdateAlbums(album));
            Assert.Equal("Artist 2 doesn't exist!", ex.Message);
        }

        [Fact]
        public async Task GetAllAlbumSongs_AlbumExists_ReturnsList()
        {
            int albumId = 5;
            var songs = new List<Songs> { new Songs { Id = 1, AlbumId = albumId } };

            _albumRepoMock.Setup(r => r.GetAlbumsById(albumId)).ReturnsAsync(new Albums { Id = albumId });
            _albumRepoMock.Setup(r => r.GetAllAlbumSongs(albumId)).ReturnsAsync(songs);

            var result = await _service.GetAllAlbumSongs(albumId);

            Assert.Single(result);
            Assert.Equal(1, result.First().Id);
        }

        [Fact]
        public async Task GetAllAlbumSongs_AlbumNotExists_ThrowsBusinessException()
        {
            int albumId = 999;

            _albumRepoMock.Setup(r => r.GetAlbumsById(albumId)).ReturnsAsync((Albums?)null);

            var ex = await Assert.ThrowsAsync<BusinessException>(() => _service.GetAllAlbumSongs(albumId));
            Assert.Equal("Album 999 doesn't exist!", ex.Message);
        }
    }
}
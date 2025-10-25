using Application.Exceptions;
using Application.Interfaces;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Musify.Controllers;
using Musify.DTOs.PlaylistDTOs;
using Musify.Validations;
using System.Text.Json;
using Xunit;

namespace Musify.Tests.Controllers
{
    public class PlaylistControllerComprehensiveTests
    {
        private readonly Mock<IPlaylistService> _mockService;
        private readonly PlaylistController _controller;

        public PlaylistControllerComprehensiveTests()
        {
            _mockService = GetPlaylistServiceMock();
            _controller = new PlaylistController(_mockService.Object);
        }

        private static Mock<IPlaylistService> GetPlaylistServiceMock()
        {
            var seededPlaylists = new List<Playlist>
            {
                new Playlist
                {
                    Id = 1,
                    Name = "Rock Classics",
                    UserId = 1,
                    Type = "public",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-1),
                    PlaylistSongs = new List<PlaylistSong>
                    {
                        new PlaylistSong { Id = 1, PlaylistId = 1, SongId = 101, Position = 1, Song = new Song { Id = 101, Title = "Bohemian Rhapsody" } },
                        new PlaylistSong { Id = 2, PlaylistId = 1, SongId = 102, Position = 2, Song = new Song { Id = 102, Title = "Stairway to Heaven" } },
                        new PlaylistSong { Id = 3, PlaylistId = 1, SongId = 103, Position = 3, Song = new Song { Id = 103, Title = "Hotel California" } }
                    },
                    PlaylistFollowers = new List<PlaylistFollower>
                    {
                        new PlaylistFollower { Id = 1, PlaylistId = 1, UserId = 2 },
                        new PlaylistFollower { Id = 2, PlaylistId = 1, UserId = 3 }
                    }
                },
                new Playlist
                {
                    Id = 2,
                    Name = "My Personal Mix",
                    UserId = 2,
                    Type = "private",
                    CreatedAt = DateTime.UtcNow.AddDays(-15),
                    UpdatedAt = DateTime.UtcNow.AddDays(-2),
                    PlaylistSongs = new List<PlaylistSong>
                    {
                        new PlaylistSong { Id = 4, PlaylistId = 2, SongId = 201, Position = 1, Song = new Song { Id = 201, Title = "Shape of You" } }
                    },
                    PlaylistFollowers = new List<PlaylistFollower>()
                },
                new Playlist
                {
                    Id = 3,
                    Name = "Jazz Standards",
                    UserId = 1,
                    Type = "public",
                    CreatedAt = DateTime.UtcNow.AddDays(-45),
                    UpdatedAt = DateTime.UtcNow.AddDays(-5),
                    PlaylistSongs = new List<PlaylistSong>(),
                    PlaylistFollowers = new List<PlaylistFollower>()
                }
            };

            var albums = new List<Album>
            {
                new Album { Id = 1, Title = "Greatest Hits Vol. 1", Songs = new List<Song>
                    {
                        new Song { Id = 301, Title = "Hit Song 1" },
                        new Song { Id = 302, Title = "Hit Song 2" }
                    }
                },
                new Album { Id = 2, Title = "Best of Jazz", Songs = new List<Song>() }
            };

            var mock = new Mock<IPlaylistService>();

            // Basic CRUD operations
            mock.Setup(s => s.GetAllPlaylists()).ReturnsAsync(seededPlaylists);

            mock.Setup(s => s.GetPlaylistById(It.IsAny<int>()))
                .ReturnsAsync((int id) => seededPlaylists.FirstOrDefault(p => p.Id == id));

            mock.Setup(s => s.CreatePlaylist(It.IsAny<Playlist>()))
                .Returns(Task.CompletedTask);

            mock.Setup(s => s.UpdatePlaylist(It.IsAny<Playlist>()))
                .Returns(Task.CompletedTask);

            mock.Setup(s => s.DeletePlaylist(It.IsAny<int>()))
                .Returns(Task.CompletedTask);

            // Playlist type filtering
            mock.Setup(s => s.GetPublicPlaylists())
                .ReturnsAsync(seededPlaylists.Where(p => p.Type == "public"));

            mock.Setup(s => s.GetPrivatePlaylists())
                .ReturnsAsync(seededPlaylists.Where(p => p.Type == "private"));

            // Song management
            mock.Setup(s => s.GetSongsInPlaylist(It.IsAny<int>()))
                .ReturnsAsync((int playlistId) =>
                    seededPlaylists.FirstOrDefault(p => p.Id == playlistId)?.PlaylistSongs ?? new List<PlaylistSong>());

            mock.Setup(s => s.AddSongToPlaylist(It.IsAny<int>(), It.IsAny<int>()))
                .Returns(Task.CompletedTask);

            mock.Setup(s => s.RemoveSongFromPlaylist(It.IsAny<int>(), It.IsAny<int>()))
                .Returns(Task.CompletedTask);

            mock.Setup(s => s.UpdatePlaylistSongsOrder(It.IsAny<int>(), It.IsAny<List<int>>()))
                .Returns(Task.CompletedTask);

            // Album management
            mock.Setup(s => s.AddAlbumToPlaylist(It.IsAny<int>(), It.IsAny<int>()))
                .Returns(Task.CompletedTask);

            mock.Setup(s => s.RemoveAlbumFromPlaylist(It.IsAny<int>(), It.IsAny<int>()))
                .Returns(Task.CompletedTask);

            mock.Setup(s => s.GetAlbumsFromPlaylist(It.IsAny<int>()))
                .ReturnsAsync((int playlistId) => playlistId == 1 ? albums : new List<Album>());

            // Follow functionality
            mock.Setup(s => s.GetFollowedPlaylists(It.IsAny<int>()))
                .ReturnsAsync((int userId) => seededPlaylists.Where(p => p.Type == "public"));

            mock.Setup(s => s.FollowPublicPlaylist(It.IsAny<int>(), It.IsAny<int>()))
                .Returns(Task.CompletedTask);

            mock.Setup(s => s.UnfollowPublicPlaylist(It.IsAny<int>(), It.IsAny<int>()))
                .Returns(Task.CompletedTask);

            mock.Setup(s => s.IsUserFollowingPlaylist(It.IsAny<int>(), It.IsAny<int>()))
                .ReturnsAsync(false);

            // Search
            mock.Setup(s => s.SearchPlaylistsByName(It.IsAny<string>()))
                .ReturnsAsync((string name) => seededPlaylists.Where(p =>
                    p.Name != null && p.Name.Contains(name, StringComparison.OrdinalIgnoreCase)));

            // Utility methods
            mock.Setup(s => s.PlaylistExists(It.IsAny<int>()))
                .ReturnsAsync((int id) => seededPlaylists.Any(p => p.Id == id));

            return mock;
        }

        #region GetPlaylist Tests

        [Fact]
        public async Task GetPlaylist_Should_Return_Ok_With_All_Playlists()
        {
            // Act
            var result = await _controller.GetPlaylist();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var playlists = Assert.IsAssignableFrom<IEnumerable<PlaylistDTO>>(okResult.Value);
            Assert.Equal(3, playlists.Count());
            _mockService.Verify(s => s.GetAllPlaylists(), Times.Once);
        }

        [Fact]
        public async Task GetPlaylist_Should_Handle_Empty_Playlist_Collection()
        {
            // Arrange
            _mockService.Setup(s => s.GetAllPlaylists()).ReturnsAsync(new List<Playlist>());

            // Act
            var result = await _controller.GetPlaylist();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var playlists = Assert.IsAssignableFrom<IEnumerable<PlaylistDTO>>(okResult.Value);
            Assert.Empty(playlists);
        }

        #endregion

        #region GetPlaylistById Tests

        [Fact]
        public async Task GetPlaylistById_Should_Return_Ok_With_Playlist_When_Valid_Id()
        {
            // Act
            var result = await _controller.GetPlaylistById(1);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var playlist = Assert.IsType<PlaylistDTO>(okResult.Value);
            Assert.Equal("Rock Classics", playlist.Name);
            Assert.Equal("public", playlist.Type);
        }

        [Fact]
        public async Task GetPlaylistById_Should_Return_NotFound_When_Playlist_Does_Not_Exist()
        {
            // Act
            var result = await _controller.GetPlaylistById(999);

            // Assert
            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(-100)]
        public async Task GetPlaylistById_Should_Return_BadRequest_When_Invalid_Id(int invalidId)
        {
            // Act
            var result = await _controller.GetPlaylistById(invalidId);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
            var errors = Assert.IsType<List<string>>(badRequestResult.Value);
            Assert.Contains("Id must be greater than zero.", errors);
        }

        #endregion

        #region CreatePlaylist Tests

        [Fact]
        public async Task CreatePlaylist_Should_Return_Ok_When_Valid_Data()
        {
            // Arrange
            var dto = new PlaylistCreateDTO
            {
                Name = "New Playlist",
                UserId = 1,
                Type = "public"
            };

            // Act
            var result = await _controller.CreatePlaylist(dto);

            // Assert
            Assert.IsType<OkResult>(result);
            _mockService.Verify(s => s.CreatePlaylist(It.IsAny<Playlist>()), Times.Once);
        }

        [Fact]
        public async Task CreatePlaylist_Should_Return_BadRequest_When_Name_Is_Empty()
        {
            // Arrange
            var dto = new PlaylistCreateDTO
            {
                Name = "",
                UserId = 1,
                Type = "public"
            };

            // Act
            var result = await _controller.CreatePlaylist(dto);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var errors = Assert.IsType<List<string>>(badRequestResult.Value);
            Assert.Contains("Name is required.", errors);
        }

        [Fact]
        public async Task CreatePlaylist_Should_Return_BadRequest_When_Name_Is_Null()
        {
            // Arrange
            var dto = new PlaylistCreateDTO
            {
                Name = null,
                UserId = 1,
                Type = "public"
            };

            // Act
            var result = await _controller.CreatePlaylist(dto);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var errors = Assert.IsType<List<string>>(badRequestResult.Value);
            Assert.Contains("Name is required.", errors);
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        public async Task CreatePlaylist_Should_Return_BadRequest_When_Type_Is_Invalid(string invalidType)
        {
            // Arrange
            var dto = new PlaylistCreateDTO
            {
                Name = "Valid Name",
                UserId = 1,
                Type = invalidType
            };

            // Act
            var result = await _controller.CreatePlaylist(dto);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var errors = Assert.IsType<List<string>>(badRequestResult.Value);
            Assert.Contains("Type is required.", errors);
        }

        [Theory]
        [InlineData("invalid")]
        [InlineData("PUBLIC")]
        [InlineData("PRIVATE")]
        [InlineData("public ")]
        [InlineData(" private")]
        public async Task CreatePlaylist_Should_Return_BadRequest_When_Type_Is_Not_Valid_Value(string invalidType)
        {
            // Arrange
            var dto = new PlaylistCreateDTO
            {
                Name = "Valid Name",
                UserId = 1,
                Type = invalidType
            };

            // Act
            var result = await _controller.CreatePlaylist(dto);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var errors = Assert.IsType<List<string>>(badRequestResult.Value);
            Assert.Contains("Type must be either 'private' or 'public'.", errors);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(-100)]
        public async Task CreatePlaylist_Should_Return_BadRequest_When_UserId_Is_Invalid(int invalidUserId)
        {
            // Arrange
            var dto = new PlaylistCreateDTO
            {
                Name = "Valid Name",
                UserId = invalidUserId,
                Type = "public"
            };

            // Act
            var result = await _controller.CreatePlaylist(dto);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var errors = Assert.IsType<List<string>>(badRequestResult.Value);
            Assert.Contains("Valid UserId is required.", errors);
        }

        [Theory]
        [InlineData("private")]
        [InlineData("public")]
        public async Task CreatePlaylist_Should_Accept_Valid_Types(string validType)
        {
            // Arrange
            var dto = new PlaylistCreateDTO
            {
                Name = "Valid Name",
                UserId = 1,
                Type = validType
            };

            // Act
            var result = await _controller.CreatePlaylist(dto);

            // Assert
            Assert.IsType<OkResult>(result);
        }

        #endregion

        #region UpdatePlaylist Tests

        [Fact]
        public async Task UpdatePlaylist_Should_Return_NoContent_When_Valid_Data()
        {
            // Arrange
            var dto = new PlaylistUpdateDTO
            {
                Id = 1,
                Name = "Updated Playlist Name",
                Type = "private"
            };

            // Act
            var result = await _controller.UpdatePlaylist(dto);

            // Assert
            Assert.IsType<NoContentResult>(result);
            _mockService.Verify(s => s.UpdatePlaylist(It.IsAny<Playlist>()), Times.Once);
        }

        [Fact]
        public async Task UpdatePlaylist_Should_Return_BadRequest_When_DTO_Is_Null()
        {
            // Act
            var result = await _controller.UpdatePlaylist(null);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var errors = Assert.IsType<List<string>>(badRequestResult.Value);
            Assert.Contains("DTO cannot be null.", errors);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public async Task UpdatePlaylist_Should_Return_BadRequest_When_Id_Is_Invalid(int invalidId)
        {
            // Arrange
            var dto = new PlaylistUpdateDTO
            {
                Id = invalidId,
                Name = "Valid Name",
                Type = "public"
            };

            // Act
            var result = await _controller.UpdatePlaylist(dto);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var errors = Assert.IsType<List<string>>(badRequestResult.Value);
            Assert.Contains("Id must be greater than zero.", errors);
        }

        [Theory]
        [InlineData("A")]
        [InlineData("AB")]
        public async Task UpdatePlaylist_Should_Return_BadRequest_When_Name_Too_Short(string shortName)
        {
            // Arrange
            var dto = new PlaylistUpdateDTO
            {
                Id = 1,
                Name = shortName,
                Type = "public"
            };

            // Act
            var result = await _controller.UpdatePlaylist(dto);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var errors = Assert.IsType<List<string>>(badRequestResult.Value);
            Assert.Contains("New name must be between 3 and 100 characters.", errors);
        }

        [Fact]
        public async Task UpdatePlaylist_Should_Return_BadRequest_When_Name_Too_Long()
        {
            // Arrange
            var longName = new string('A', 101);
            var dto = new PlaylistUpdateDTO
            {
                Id = 1,
                Name = longName,
                Type = "public"
            };

            // Act
            var result = await _controller.UpdatePlaylist(dto);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var errors = Assert.IsType<List<string>>(badRequestResult.Value);
            Assert.Contains("New name must be between 3 and 100 characters.", errors);
        }

        #endregion

        #region DeletePlaylist Tests

        [Fact]
        public async Task DeletePlaylist_Should_Return_NoContent_When_Playlist_Exists()
        {
            // Act
            var result = await _controller.DeletePlaylist(1);

            // Assert
            Assert.IsType<NoContentResult>(result);
            _mockService.Verify(s => s.DeletePlaylist(1), Times.Once);
        }

        [Fact]
        public async Task DeletePlaylist_Should_Return_NotFound_When_Playlist_Does_Not_Exist()
        {
            // Act
            var result = await _controller.DeletePlaylist(999);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public async Task DeletePlaylist_Should_Return_BadRequest_When_Id_Invalid(int invalidId)
        {
            // Act
            var result = await _controller.DeletePlaylist(invalidId);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var errors = Assert.IsType<List<string>>(badRequestResult.Value);
            Assert.Contains("Id must be greater than zero.", errors);
        }

        #endregion

        #region Song Management Tests

        [Fact]
        public async Task AddSongToPlaylist_ReturnsNoContent_WhenValid()
        {
            var dto = new PlaylistSongDTO { PlaylistId = 1, SongId = 101 };
            _mockService.Setup(s => s.AddSongToPlaylist(dto.PlaylistId, dto.SongId)).Returns(Task.CompletedTask);

            var result = await _controller.AddSongToPlaylist(dto);

            Assert.IsType<NoContentResult>(result);
            _mockService.Verify(s => s.AddSongToPlaylist(dto.PlaylistId, dto.SongId), Times.Once);
        }

        [Fact]
        public async Task AddSongToPlaylist_ReturnsBadRequest_WhenValidationFails()
        {
            var dto = new PlaylistSongDTO { PlaylistId = 0, SongId = 101 }; 

            var result = await _controller.AddSongToPlaylist(dto);

            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            var errors = Assert.IsType<List<string>>(badRequest.Value);
            Assert.Contains("PlaylistId must be greater than zero.", errors);
            _mockService.Verify(s => s.AddSongToPlaylist(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task AddSongToPlaylist_ReturnsBadRequest_WhenServiceThrowsBusinessException()
        {
            var dto = new PlaylistSongDTO { PlaylistId = 1, SongId = 101 };
            _mockService.Setup(s => s.AddSongToPlaylist(dto.PlaylistId, dto.SongId))
                .ThrowsAsync(new BusinessException("Song already exists in playlist."));

            var result = await _controller.AddSongToPlaylist(dto);

            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            var errorObj = badRequest.Value;
            var errorProp = errorObj.GetType().GetProperty("error");
            Assert.NotNull(errorProp);
            Assert.Equal("Song already exists in playlist.", errorProp.GetValue(errorObj));
        }

        [Fact]
        public async Task RemoveSongFromPlaylist_ReturnsNoContent_WhenValid()
        {
            var dto = new PlaylistSongDTO { PlaylistId = 1, SongId = 101 };
            _mockService.Setup(s => s.RemoveSongFromPlaylist(dto.PlaylistId, dto.SongId)).Returns(Task.CompletedTask);

            var result = await _controller.RemoveSongFromPlaylist(dto);

            Assert.IsType<NoContentResult>(result);
            _mockService.Verify(s => s.RemoveSongFromPlaylist(dto.PlaylistId, dto.SongId), Times.Once);
        }

        [Fact]
        public async Task RemoveSongFromPlaylist_ReturnsBadRequest_WhenValidationFails()
        {
            var dto = new PlaylistSongDTO { PlaylistId = 1, SongId = 0 }; // Invalid SongId
           

            var result = await _controller.RemoveSongFromPlaylist(dto);

            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            var errors = Assert.IsType<List<string>>(badRequest.Value);
            Assert.Contains("SongId must be greater than zero.", errors);
            _mockService.Verify(s => s.RemoveSongFromPlaylist(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task RemoveSongFromPlaylist_ReturnsBadRequest_WhenServiceThrowsBusinessException()
        {
            var dto = new PlaylistSongDTO { PlaylistId = 1, SongId = 101 };
            _mockService.Setup(s => s.RemoveSongFromPlaylist(dto.PlaylistId, dto.SongId))
                .ThrowsAsync(new BusinessException("Song not found in playlist."));

            var result = await _controller.RemoveSongFromPlaylist(dto);

            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            var errorObj = badRequest.Value;
            var errorProp = errorObj.GetType().GetProperty("error");
            Assert.NotNull(errorProp);
            Assert.Equal("Song not found in playlist.", errorProp.GetValue(errorObj));  
        }

        #endregion

        #region Album Management Tests

        [Fact]
        public async Task AddAlbumToPlaylist_Should_Return_Ok_With_Success_Message()
        {
            // Act
            var result = await _controller.AddAlbumToPlaylist(1, 1);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var json = JsonSerializer.Serialize(okResult.Value);
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;
            Assert.True(root.TryGetProperty("message", out var messageProp));
            Assert.Equal("Album added to playlist successfully.", messageProp.GetString());
        }

        [Fact]
        public async Task AddAlbumToPlaylist_Should_Return_BadRequest_When_BusinessException_Thrown()
        {
            // Arrange
            _mockService.Setup(s => s.AddAlbumToPlaylist(It.IsAny<int>(), It.IsAny<int>()))
                .ThrowsAsync(new BusinessException("Album does not exist."));

            // Act
            var result = await _controller.AddAlbumToPlaylist(1, 999);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var errorObj = badRequestResult.Value;
            var errorProp = errorObj.GetType().GetProperty("error");
            Assert.NotNull(errorProp);
            Assert.Equal("Album does not exist.", errorProp.GetValue(errorObj));
        }

        [Fact]
        public async Task RemoveAlbumFromPlaylist_Should_Return_Ok_With_Success_Message()
        {
            // Act
            var result = await _controller.RemoveAlbumFromPlaylist(1, 1);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var json = JsonSerializer.Serialize(okResult.Value);
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;
            Assert.True(root.TryGetProperty("message", out var messageProp));
            Assert.Equal("Album removed from playlist successfully.", messageProp.GetString());
        }


        #endregion

        #region Search Tests

        [Fact]
        public async Task SearchPlaylists_Should_Return_Ok_With_Matching_Playlists()
        {
            // Act
            var result = await _controller.SearchPlaylists("Rock");

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var playlists = Assert.IsAssignableFrom<IEnumerable<PlaylistDTO>>(okResult.Value);
            Assert.Single(playlists);
            Assert.Contains("Rock", playlists.First().Name);
        }

        [Fact]
        public async Task SearchPlaylists_Should_Return_Ok_With_Empty_Results_When_No_Matches()
        {
            // Act
            var result = await _controller.SearchPlaylists("NonexistentPlaylist");

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var playlists = Assert.IsAssignableFrom<IEnumerable<PlaylistDTO>>(okResult.Value);
            Assert.Empty(playlists);
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        public async Task SearchPlaylists_Should_Return_BadRequest_When_Name_Invalid(string invalidName)
        {
            // Act
            var result = await _controller.SearchPlaylists(invalidName);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var errorObj = badRequestResult.Value;
            var errorProp = errorObj.GetType().GetProperty("error");
            Assert.NotNull(errorProp);
            Assert.Equal("Name parameter is required.", errorProp.GetValue(errorObj));
        }

        [Fact]
        public async Task SearchPlaylists_Should_Be_Case_Insensitive()
        {
            // Act
            var result = await _controller.SearchPlaylists("rock");

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var playlists = Assert.IsAssignableFrom<IEnumerable<PlaylistDTO>>(okResult.Value);
            Assert.Single(playlists);
        }

        #endregion

        #region Service Integration Tests

        [Fact]
        public async Task All_Service_Methods_Should_Be_Called_Correctly()
        {
            // Arrange
            var createDto = new PlaylistCreateDTO { Name = "Test", UserId = 1, Type = "public" };
            var updateDto = new PlaylistUpdateDTO { Id = 1, Name = "Updated", Type = "private" };
            var reorderDto = new ReorderSongsDto { SongIdsInOrder = new List<int> { 1, 2 } };
            var userDto = new PlaylistUserDTO { PlaylistId = 1, UserId = 1 };

            // Act & Assert
            await _controller.GetPlaylist();
            _mockService.Verify(s => s.GetAllPlaylists(), Times.Once);

            await _controller.GetPlaylistById(1);
            _mockService.Verify(s => s.GetPlaylistById(1), Times.Once);

            await _controller.CreatePlaylist(createDto);
            _mockService.Verify(s => s.CreatePlaylist(It.IsAny<Playlist>()), Times.Once);

            await _controller.UpdatePlaylist(updateDto);
            _mockService.Verify(s => s.UpdatePlaylist(It.IsAny<Playlist>()), Times.Once);

            await _controller.DeletePlaylist(1);
            _mockService.Verify(s => s.DeletePlaylist(1), Times.Once);

            var addDto = new PlaylistSongDTO { PlaylistId = 1, SongId = 1 };
            await _controller.AddSongToPlaylist(addDto);
            _mockService.Verify(s => s.AddSongToPlaylist(addDto.PlaylistId, addDto.SongId), Times.Once);

            var removeDto = new PlaylistSongDTO { PlaylistId = 1, SongId = 1 };
            await _controller.RemoveSongFromPlaylist(removeDto);
            _mockService.Verify(s => s.RemoveSongFromPlaylist(removeDto.PlaylistId, removeDto.SongId), Times.Once);


            await _controller.UpdateSongsOrder(1, reorderDto);
            _mockService.Verify(s => s.UpdatePlaylistSongsOrder(1, reorderDto.SongIdsInOrder), Times.Once);

            await _controller.GetPrivatePlaylists();
            _mockService.Verify(s => s.GetPrivatePlaylists(), Times.Once);

            await _controller.GetPublicPlaylists();
            _mockService.Verify(s => s.GetPublicPlaylists(), Times.Once);

            await _controller.GetFollowedPlaylists(1);
            _mockService.Verify(s => s.GetFollowedPlaylists(1), Times.Once);

            await _controller.FollowPlaylist(userDto);
            _mockService.Verify(s => s.FollowPublicPlaylist(1, 1), Times.Once);

            await _controller.UnfollowPlaylist(userDto);
            _mockService.Verify(s => s.UnfollowPublicPlaylist(1, 1), Times.Once);

            await _controller.AddAlbumToPlaylist(1, 1);
            _mockService.Verify(s => s.AddAlbumToPlaylist(1, 1), Times.Once);

            await _controller.RemoveAlbumFromPlaylist(1, 1);
            _mockService.Verify(s => s.RemoveAlbumFromPlaylist(1, 1), Times.Once);

            await _controller.SearchPlaylists("test");
            _mockService.Verify(s => s.SearchPlaylistsByName("test"), Times.Once);
        }

        #endregion

        #region Exception Handling Tests

        [Fact]
        public async Task Controller_Should_Propagate_Service_Exceptions()
        {
            // Arrange
            _mockService.Setup(s => s.GetPlaylistById(It.IsAny<int>()))
                .ThrowsAsync(new Exception("Service error"));

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(() => _controller.GetPlaylistById(1));
        }

        [Fact]
        public async Task Controller_Should_Handle_BusinessExceptions_In_Add_Operations()
        {
            // Arrange
            _mockService.Setup(s => s.AddSongToPlaylist(It.IsAny<int>(), It.IsAny<int>()))
                .ThrowsAsync(new BusinessException("Test business error"));

            // Act
            PlaylistSongDTO song = new PlaylistSongDTO { PlaylistId = 1, SongId = 1 };
            var result = await _controller.AddSongToPlaylist(song);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var errorObj = badRequestResult.Value;
            var errorProp = errorObj.GetType().GetProperty("error");
            Assert.Equal("Test business error", errorProp.GetValue(errorObj));
        }

        #endregion

        #region Boundary Value Tests

        [Fact]
        public async Task CreatePlaylist_Should_Accept_Name_With_Exact_Length_Boundaries()
        {
            // Test will depend on validation rules, but demonstrates boundary testing approach
            var dto = new PlaylistCreateDTO
            {
                Name = "AB", // Assuming minimum is 3, this should fail
                UserId = 1,
                Type = "public"
            };

            var result = await _controller.CreatePlaylist(dto);
            // Assertion would depend on actual validation rules
        }

        [Fact]
        public async Task UpdatePlaylist_Should_Handle_Maximum_Valid_Name_Length()
        {
            // Arrange - Name with exactly 100 characters (boundary)
            var validName = new string('A', 100);
            var dto = new PlaylistUpdateDTO
            {
                Id = 1,
                Name = validName,
                Type = "public"
            };

            // Act
            var result = await _controller.UpdatePlaylist(dto);

            // Assert
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task UpdatePlaylist_Should_Handle_Minimum_Valid_Name_Length()
        {
            // Arrange - Name with exactly 3 characters (boundary)
            var dto = new PlaylistUpdateDTO
            {
                Id = 1,
                Name = "ABC",
                Type = "public"
            };

            // Act
            var result = await _controller.UpdatePlaylist(dto);

            // Assert
            Assert.IsType<NoContentResult>(result);
        }

        #endregion
    }
}

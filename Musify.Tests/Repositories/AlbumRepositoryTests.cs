using Application.Contracts;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Musify.Tests.Repositories
{
    public class AlbumRepositoryComprehensiveTests : IDisposable
    {
        private readonly MusifyDbContext _context;
        private readonly IAlbumRepository _repository;

        public AlbumRepositoryComprehensiveTests()
        {
            var options = new DbContextOptionsBuilder<MusifyDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new MusifyDbContext(options);
            _repository = new AlbumRepository(_context);

            SeedTestData().Wait();
        }

        private async Task SeedTestData()
        {
            // Artists
            var artist1 = new Artist
            {
                Id = 1,
                StageName = "John Doe",
                Type = "person",
                FirstName = "John",
                LastName = "Doe"
            };

            var artist2 = new Artist
            {
                Id = 2,
                BandName = "Electric Dreams",
                Type = "band"
            };

            _context.Artists.AddRange(artist1, artist2);

            // Albums with comprehensive data
            var album1 = new Album
            {
                Id = 1,
                Title = "Greatest Hits",
                Description = "A collection of greatest hits",
                Genre = "Rock",
                ArtistId = 1,
                ReleaseDate = new DateTime(2020, 6, 15),
                Label = "Rock Records",
                ImageUrl = "https://example.com/album1.jpg"
            };

            var album2 = new Album
            {
                Id = 2,
                Title = "Digital Dreams",
                Description = "Electronic masterpiece",
                Genre = "Electronic",
                ArtistId = 2,
                ReleaseDate = new DateTime(2023, 3, 10),
                Label = "Electronic Beats"
            };

            var album3 = new Album
            {
                Id = 3,
                Title = "Acoustic Sessions",
                Description = "Unplugged versions",
                Genre = "Acoustic",
                ArtistId = 1,
                ReleaseDate = new DateTime(2021, 11, 5),
                Label = "Indie Sound"
            };

            _context.Albums.AddRange(album1, album2, album3);

            // Songs with track numbers
            var songs = new[]
            {
                new Song
                {
                    Id = 1,
                    Title = "Rock Anthem",
                    Duration = 240,
                    CreationDate = new DateTime(2020, 5, 1),
                    AlbumId = 1,
                    TrackNumber = 1
                },
                new Song
                {
                    Id = 2,
                    Title = "Guitar Solo",
                    Duration = 180,
                    CreationDate = new DateTime(2020, 5, 10),
                    AlbumId = 1,
                    TrackNumber = 2
                },
                new Song
                {
                    Id = 3,
                    Title = "Power Ballad",
                    Duration = 300,
                    CreationDate = new DateTime(2020, 5, 20),
                    AlbumId = 1,
                    TrackNumber = 3
                },
                new Song
                {
                    Id = 4,
                    Title = "Synth Wave",
                    Duration = 200,
                    CreationDate = new DateTime(2023, 2, 1),
                    AlbumId = 2,
                    TrackNumber = 1
                },
                new Song
                {
                    Id = 5,
                    Title = "Digital Love",
                    Duration = 220,
                    CreationDate = new DateTime(2023, 2, 15),
                    AlbumId = 2,
                    TrackNumber = 2
                },
                new Song
                {
                    Id = 6,
                    Title = "Standalone Track",
                    Duration = 160,
                    CreationDate = new DateTime(2023, 8, 1),
                    AlbumId = null // Not assigned to any album
                },
                new Song
                {
                    Id = 7,
                    Title = "No Track Number",
                    Duration = 190,
                    CreationDate = new DateTime(2021, 10, 1),
                    AlbumId = 3,
                    TrackNumber = null // In album but no track number set
                }
            };

            _context.Songs.AddRange(songs);
            await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }

        #region Basic CRUD Operations Tests

        [Fact]
        public async Task GetAllAlbums_Should_Return_All_Albums_With_Correct_Count()
        {
            var albums = await _repository.GetAllAlbums();

            Assert.Equal(3, albums.Count());
            Assert.Contains(albums, a => a.Title == "Greatest Hits");
            Assert.Contains(albums, a => a.Title == "Digital Dreams");
            Assert.Contains(albums, a => a.Title == "Acoustic Sessions");
        }

        [Fact]
        public async Task GetAlbumsById_Should_Return_Correct_Album()
        {
            var album = await _repository.GetAlbumsById(1);

            Assert.NotNull(album);
            Assert.Equal("Greatest Hits", album.Title);
            Assert.Equal("Rock", album.Genre);
            Assert.Equal(1, album.ArtistId);
        }

        [Fact]
        public async Task GetAlbumsById_Should_Return_Null_For_Nonexistent_Album()
        {
            var album = await _repository.GetAlbumsById(999);

            Assert.Null(album);
        }

        [Fact]
        public async Task CreateAlbums_Should_Add_New_Album_Successfully()
        {
            var newAlbum = new Album
            {
                Title = "New Release",
                Description = "Brand new album",
                Genre = "Pop",
                ArtistId = 1,
                ReleaseDate = new DateTime(2024, 1, 1),
                Label = "Pop Records"
            };

            await _repository.CreateAlbums(newAlbum);
            var albums = await _repository.GetAllAlbums();

            Assert.Equal(4, albums.Count());
            Assert.Contains(albums, a => a.Title == "New Release");
        }

        [Fact]
        public async Task UpdateAlbums_Should_Update_All_Fields_Correctly()
        {
            var albumToUpdate = await _repository.GetAlbumsById(1);
            albumToUpdate.Title = "Updated Greatest Hits";
            albumToUpdate.Description = "Updated description";
            albumToUpdate.Genre = "Classic Rock";
            albumToUpdate.Label = "Updated Label";
            albumToUpdate.ImageUrl = "https://example.com/updated.jpg";

            await _repository.UpdateAlbums(albumToUpdate);
            var updatedAlbum = await _repository.GetAlbumsById(1);

            Assert.Equal("Updated Greatest Hits", updatedAlbum.Title);
            Assert.Equal("Updated description", updatedAlbum.Description);
            Assert.Equal("Classic Rock", updatedAlbum.Genre);
            Assert.Equal("Updated Label", updatedAlbum.Label);
            Assert.Equal("https://example.com/updated.jpg", updatedAlbum.ImageUrl);
        }

        [Fact]
        public async Task UpdateAlbums_Should_Handle_Nonexistent_Album_Gracefully()
        {
            var nonexistentAlbum = new Album
            {
                Id = 999,
                Title = "Nonexistent Album"
            };

            // Should not throw exception
            await _repository.UpdateAlbums(nonexistentAlbum);

            var album = await _repository.GetAlbumsById(999);
            Assert.Null(album);
        }

        [Fact]
        public async Task DeleteAlbums_Should_Remove_Album_And_Unassign_Songs()
        {
            await _repository.DeleteAlbums(1);

            var deletedAlbum = await _repository.GetAlbumsById(1);
            Assert.Null(deletedAlbum);

            // Verify songs are unassigned from the deleted album
            var unassignedSongs = await _context.Songs
                .Where(s => s.Id == 1 || s.Id == 2 || s.Id == 3)
                .ToListAsync();

            Assert.All(unassignedSongs, song => Assert.Null(song.AlbumId));
        }

        [Fact]
        public async Task DeleteAlbums_Should_Handle_Nonexistent_Album_Gracefully()
        {
            var initialCount = (await _repository.GetAllAlbums()).Count();

            // Should not throw exception
            await _repository.DeleteAlbums(999);

            var finalCount = (await _repository.GetAllAlbums()).Count();
            Assert.Equal(initialCount, finalCount);
        }

        #endregion

        #region Search and Filter Tests

        [Fact]
        public async Task SearchAlbums_Should_Find_Albums_By_Partial_Title_Match()
        {
            var results = await _repository.SearchAlbums("Digital");

            Assert.Single(results);
            Assert.Equal("Digital Dreams", results.First().Title);
        }

        [Fact]
        public async Task SearchAlbums_Should_Be_Case_Sensitive()
        {
            var results = await _repository.SearchAlbums("digital");

            Assert.Empty(results);
        }

        [Fact]
        public async Task SearchAlbums_Should_Return_Empty_For_No_Matches()
        {
            var results = await _repository.SearchAlbums("NonexistentTitle");

            Assert.Empty(results);
        }

        [Fact]
        public async Task SearchAlbumsByGenre_Should_Find_Albums_By_Genre()
        {
            var results = await _repository.SearchAlbumsByGenre("Electronic");

            Assert.Single(results);
            Assert.Equal("Digital Dreams", results.First().Title);
        }

        [Fact]
        public async Task SearchAlbumsByGenre_Should_Find_Albums_By_Partial_Genre_Match()
        {
            var results = await _repository.SearchAlbumsByGenre("Rock");

            Assert.Single(results);
            Assert.Equal("Greatest Hits", results.First().Title);
        }

        [Fact]
        public async Task GetAllArtistAlbums_Should_Return_Albums_For_Specific_Artist()
        {
            var artistAlbums = await _repository.GetAllArtistAlbums(1);

            Assert.Equal(2, artistAlbums.Count());
            Assert.Contains(artistAlbums, a => a.Title == "Greatest Hits");
            Assert.Contains(artistAlbums, a => a.Title == "Acoustic Sessions");
        }

        [Fact]
        public async Task GetAllArtistAlbums_Should_Return_Empty_For_Artist_With_No_Albums()
        {
            var artistAlbums = await _repository.GetAllArtistAlbums(999);

            Assert.Empty(artistAlbums);
        }

        #endregion

        #region Song-Album Relationship Tests

        [Fact]
        public async Task GetAllAlbumSongs_Should_Return_All_Songs_In_Album()
        {
            var songs = await _repository.GetAllAlbumSongs(1);

            Assert.Equal(3, songs.Count());
            Assert.Contains(songs, s => s.Title == "Rock Anthem");
            Assert.Contains(songs, s => s.Title == "Guitar Solo");
            Assert.Contains(songs, s => s.Title == "Power Ballad");
        }

        [Fact]
        public async Task GetAllAlbumSongs_Should_Return_Empty_For_Album_With_No_Songs()
        {
            // Create an album with no songs
            var emptyAlbum = new Album
            {
                Title = "Empty Album",
                Genre = "Test",
                ArtistId = 1
            };
            await _repository.CreateAlbums(emptyAlbum);

            var songs = await _repository.GetAllAlbumSongs(emptyAlbum.Id);

            Assert.Empty(songs);
        }

        [Fact]
        public async Task AddSongToAlbum_Should_Assign_Song_To_Album()
        {
            // Use the standalone song (ID 6)
            await _repository.AddSongToAlbum(1, 6);

            var song = await _context.Songs.FindAsync(6);
            Assert.Equal(1, song.AlbumId);

            var albumSongs = await _repository.GetAllAlbumSongs(1);
            Assert.Contains(albumSongs, s => s.Id == 6);
        }

        [Fact]
        public async Task AddSongToAlbum_Should_Handle_Nonexistent_Song_Gracefully()
        {
            var initialCount = (await _repository.GetAllAlbumSongs(1)).Count();

            // Should not throw exception
            await _repository.AddSongToAlbum(1, 999);

            var finalCount = (await _repository.GetAllAlbumSongs(1)).Count();
            Assert.Equal(initialCount, finalCount);
        }

        [Fact]
        public async Task RemoveSongFromAlbum_Should_Unassign_Song_From_Album()
        {
            await _repository.RemoveSongFromAlbum(1);

            var song = await _context.Songs.FindAsync(1);
            Assert.Null(song.AlbumId);

            var albumSongs = await _repository.GetAllAlbumSongs(1);
            Assert.DoesNotContain(albumSongs, s => s.Id == 1);
        }

        [Fact]
        public async Task RemoveSongFromAlbum_Should_Handle_Nonexistent_Song_Gracefully()
        {
            // Should not throw exception
            await _repository.RemoveSongFromAlbum(999);

            // Verify no changes to existing data
            var existingSong = await _context.Songs.FindAsync(1);
            Assert.NotNull(existingSong.AlbumId);
        }

        [Fact]
        public async Task SongExistsInAlbum_Should_Return_True_For_Existing_Song()
        {
            var exists = await _repository.SongExistsInAlbum(1, 1);

            Assert.True(exists);
        }

        [Fact]
        public async Task SongExistsInAlbum_Should_Return_False_For_Nonexistent_Song()
        {
            var exists = await _repository.SongExistsInAlbum(1, 999);

            Assert.False(exists);
        }

        [Fact]
        public async Task SongExistsInAlbum_Should_Return_False_For_Song_In_Different_Album()
        {
            var exists = await _repository.SongExistsInAlbum(1, 4); // Song 4 is in album 2

            Assert.False(exists);
        }

        [Fact]
        public async Task GetSongAlbum_Should_Return_Album_For_Song_In_Album()
        {
            var album = await _repository.GetSongAlbum(1);

            Assert.NotNull(album);
            Assert.Equal("Greatest Hits", album.Title);
        }

        [Fact]
        public async Task GetSongAlbum_Should_Return_Null_For_Unassigned_Song()
        {
            var album = await _repository.GetSongAlbum(6); // Standalone song

            Assert.Null(album);
        }

        [Fact]
        public async Task GetSongAlbum_Should_Return_Null_For_Nonexistent_Song()
        {
            var album = await _repository.GetSongAlbum(999);

            Assert.Null(album);
        }

        #endregion

        #region Album with Songs Tests

        [Fact]
        public async Task GetAlbumWithSongs_Should_Return_Album_With_All_Songs()
        {
            var album = await _repository.GetAlbumWithSongs(1);

            Assert.NotNull(album);
            Assert.Equal("Greatest Hits", album.Title);
            Assert.Equal(3, album.Songs.Count);
        }

        [Fact]
        public async Task GetAlbumWithSongs_Should_Return_Null_For_Nonexistent_Album()
        {
            var album = await _repository.GetAlbumWithSongs(999);

            Assert.Null(album);
        }

        [Fact]
        public async Task GetAlbumWithSongs_Should_Return_Album_With_Empty_Songs_Collection()
        {
            // Create an album with no songs
            var emptyAlbum = new Album
            {
                Title = "Empty Album",
                Genre = "Test",
                ArtistId = 1
            };
            await _repository.CreateAlbums(emptyAlbum);

            var album = await _repository.GetAlbumWithSongs(emptyAlbum.Id);

            Assert.NotNull(album);
            Assert.Empty(album.Songs);
        }

        #endregion

        #region Track Position Tests

        [Fact]
        public async Task GetAlbumSongPosition_Should_Return_Correct_Track_Number()
        {
            var position = await _repository.GetAlbumSongPosition(1, 2);

            Assert.Equal(2, position);
        }

        [Fact]
        public async Task GetAlbumSongPosition_Should_Throw_Exception_For_Song_Not_In_Album()
        {
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _repository.GetAlbumSongPosition(1, 4)); // Song 4 is in album 2
        }

        [Fact]
        public async Task GetAlbumSongPosition_Should_Throw_Exception_For_Nonexistent_Song()
        {
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _repository.GetAlbumSongPosition(1, 999));
        }

        [Fact]
        public async Task GetAlbumSongPosition_Should_Throw_Exception_For_Song_Without_Track_Number()
        {
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _repository.GetAlbumSongPosition(3, 7)); // Song 7 has no track number
        }

        [Fact]
        public async Task CheckAlbumPosition_Should_Return_True_For_Occupied_Position()
        {
            var isOccupied = await _repository.CheckAlbumPosition(1, 1);

            Assert.True(isOccupied);
        }

        [Fact]
        public async Task CheckAlbumPosition_Should_Return_False_For_Available_Position()
        {
            var isOccupied = await _repository.CheckAlbumPosition(1, 5);

            Assert.False(isOccupied);
        }

        [Fact]
        public async Task CheckAlbumPosition_Should_Return_False_For_Nonexistent_Album()
        {
            var isOccupied = await _repository.CheckAlbumPosition(999, 1);

            Assert.False(isOccupied);
        }

        #endregion

        #region Data Integrity Tests

        [Fact]
        public async Task Album_Creation_Should_Handle_Null_Optional_Fields()
        {
            var albumWithNulls = new Album
            {
                Title = "Minimal Album",
                // All other fields are null or default
            };

            await _repository.CreateAlbums(albumWithNulls);
            var createdAlbum = await _repository.GetAlbumsById(albumWithNulls.Id);

            Assert.NotNull(createdAlbum);
            Assert.Equal("Minimal Album", createdAlbum.Title);
            Assert.Null(createdAlbum.Description);
            Assert.Null(createdAlbum.Genre);
            Assert.Null(createdAlbum.ArtistId);
        }

        [Fact]
        public async Task Song_Assignment_Should_Handle_Moving_Between_Albums()
        {
            // Move song from album 1 to album 2
            await _repository.AddSongToAlbum(2, 1);

            var song = await _context.Songs.FindAsync(1);
            Assert.Equal(2, song.AlbumId);

            var album1Songs = await _repository.GetAllAlbumSongs(1);
            var album2Songs = await _repository.GetAllAlbumSongs(2);

            Assert.DoesNotContain(album1Songs, s => s.Id == 1);
            Assert.Contains(album2Songs, s => s.Id == 1);
        }

        #endregion
    }
}

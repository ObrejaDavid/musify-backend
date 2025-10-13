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
    public class AlbumRepositoryTests : IDisposable
    {
        private readonly MusifyDbContext _context;
        private readonly IAlbumRepository _repository;

        public AlbumRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<MusifyDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new MusifyDbContext(options);
            _repository = new AlbumRepository(_context);

            SeedData().Wait();
        }

        private async Task SeedData()
        {
            var album1 = new Albums
            {
                Id = 1,
                Title = "Debut Album",
                Description = "First release",
                Genre = "Pop",
                ArtistId = 1,
                ReleaseDate = new DateTime(2021, 3, 1),
                Label = "Universal"
            };

            var album2 = new Albums
            {
                Id = 2,
                Title = "Night Sparks",
                Description = "Second release",
                Genre = "Electronic",
                ArtistId = 4,
                ReleaseDate = new DateTime(2023, 10, 15),
                Label = "ElectroBeat"
            };

            // Updated to use new one-to-many relationship
            var song1 = new Songs
            {
                Id = 1,
                Title = "Song A",
                Duration = 225, // Duration in seconds (3 minutes 45 seconds)
                CreationDate = new DateTime(2021, 1, 1),
                AlbumId = 1 // Direct reference to album
            };
            var song2 = new Songs
            {
                Id = 2,
                Title = "Midnight Fire",
                Duration = 180, // Duration in seconds (3 minutes)
                CreationDate = new DateTime(2023, 6, 12),
                AlbumId = 2 // Direct reference to album
            };
            var song3 = new Songs
            {
                Id = 3,
                Title = "Rise Again",
                Duration = 147, // Duration in seconds (2 minutes 27 seconds)
                CreationDate = new DateTime(2022, 11, 20),
                AlbumId = 2 // Direct reference to album
            };

            _context.Albums.AddRange(album1, album2);
            _context.Songs.AddRange(song1, song2, song3);
            await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }

        [Fact]
        public async Task Should_Return_All_Albums()
        {
            var albums = await _repository.GetAllAlbums();

            Assert.Equal(2, albums.Count());
            Assert.Contains(albums, a => a.Title == "Debut Album");
            Assert.Contains(albums, a => a.Title == "Night Sparks");
        }

        [Fact]
        public async Task Should_Return_Artist_Album()
        {
            var albums = await _repository.GetAllArtistAlbums(1);

            Assert.Single(albums);
            Assert.Contains(albums, a => a.Title == "Debut Album");
        }

        [Fact]
        public async Task Should_Search_Albums_By_Title()
        {
            var result = await _repository.SearchAlbums("Night");

            Assert.Single(result);
            Assert.Equal("Night Sparks", result.First().Title);
        }

        [Fact]
        public async Task Should_Search_Albums_By_Genre()
        {
            var result = await _repository.SearchAlbumsByGenre("Pop");

            Assert.Single(result);
            Assert.Equal("Debut Album", result.First().Title);
        }

        [Fact]
        public async Task Should_Return_Album_By_Id()
        {
            var album = await _repository.GetAlbumsById(1);

            Assert.NotNull(album);
            Assert.Equal("Debut Album", album.Title);
        }

        [Fact]
        public async Task Should_Create_New_Album()
        {
            var newAlbum = new Albums
            {
                Title = "Future Sounds",
                Description = "Electro vibes",
                Genre = "Electronic",
                ArtistId = 2,
                ReleaseDate = new DateTime(2024, 5, 10),
                Label = "SynthWave"
            };

            await _repository.CreateAlbums(newAlbum);
            var albums = await _repository.GetAllAlbums();

            Assert.Equal(3, albums.Count());
            Assert.Contains(albums, a => a.Title == "Future Sounds");
        }

        [Fact]
        public async Task Should_Update_Album()
        {
            var album = await _repository.GetAlbumsById(1);
            album.Title = "Updated Debut";

            await _repository.UpdateAlbums(album);
            var updated = await _repository.GetAlbumsById(1);

            Assert.Equal("Updated Debut", updated.Title);
        }

        [Fact]
        public async Task Should_Delete_Album()
        {
            await _repository.DeleteAlbums(1);

            var result = await _repository.GetAlbumsById(1);
            Assert.Null(result);

            var all = await _repository.GetAllAlbums();
            Assert.Single(all);

            // Verify that songs from deleted album have their AlbumId set to null
            var orphanedSong = await _context.Songs.FindAsync(1);
            Assert.Null(orphanedSong.AlbumId);
        }

        [Fact]
        public async Task Should_Return_Songs_Of_Specific_Album()
        {
            var songs = await _repository.GetAllAlbumSongs(2);

            Assert.Equal(2, songs.Count());
            Assert.Contains(songs, s => s.Title == "Midnight Fire");
            Assert.Contains(songs, s => s.Title == "Rise Again");
        }

        [Fact]
        public async Task Should_Add_Song_To_Album()
        {
            // Create an unassigned song
            var newSong = new Songs
            {
                Id = 4,
                Title = "New Track",
                Duration = 200,
                CreationDate = DateTime.UtcNow
            };
            _context.Songs.Add(newSong);
            await _context.SaveChangesAsync();

            await _repository.AddSongToAlbum(1, 4);
            var songs = await _repository.GetAllAlbumSongs(1);

            Assert.Equal(2, songs.Count());
            Assert.Contains(songs, s => s.Title == "New Track");
        }

        [Fact]
        public async Task Should_Remove_Song_From_Album()
        {
            await _repository.RemoveSongFromAlbum(2);

            var songs = await _repository.GetAllAlbumSongs(2);
            Assert.Single(songs);
            Assert.DoesNotContain(songs, s => s.Id == 2);

            // Verify the song still exists but is not associated with any album
            var song = await _context.Songs.FindAsync(2);
            Assert.NotNull(song);
            Assert.Null(song.AlbumId);
        }

        [Fact]
        public async Task Should_Check_If_Song_Exists_In_Album()
        {
            var exists = await _repository.SongExistsInAlbum(2, 2);
            Assert.True(exists);

            var notExists = await _repository.SongExistsInAlbum(1, 2);
            Assert.False(notExists);
        }

        [Fact]
        public async Task Should_Get_Song_Album()
        {
            var album = await _repository.GetSongAlbum(2);

            Assert.NotNull(album);
            Assert.Equal("Night Sparks", album.Title);
        }

        [Fact]
        public async Task Should_Get_Album_With_Songs()
        {
            var album = await _repository.GetAlbumWithSongs(2);

            Assert.NotNull(album);
            Assert.Equal("Night Sparks", album.Title);
            Assert.Equal(2, album.Songs.Count);
        }

        [Fact]
        public async Task Should_Return_Null_For_Song_Not_In_Any_Album()
        {
            // Create an unassigned song
            var newSong = new Songs
            {
                Id = 5,
                Title = "Orphan Song",
                Duration = 120,
                CreationDate = DateTime.UtcNow
            };
            _context.Songs.Add(newSong);
            await _context.SaveChangesAsync();

            var album = await _repository.GetSongAlbum(5);
            Assert.Null(album);
        }
    }
}


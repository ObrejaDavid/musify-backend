using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data
{
    public static class DbSeeder
    {
        public static void Seed(ModelBuilder modelBuilder)
        {
            // Seed Users
            modelBuilder.Entity<Users>().HasData(
                new Users { Id = 1, FirstName = "John", LastName = "Doe", Email = "john@example.com", PasswordHash = "$2a$11$zEX5P8Qp3A2LzXKITmis/uY3xjP4FO0kTJ9liz.3tsynP799iAAmK", Country = "USA", Role = "admin", IsActive = true, IsDeleted = false, Token = "" }
            );

            // Seed Artists
            modelBuilder.Entity<Artists>().HasData(
                new Artists
                {
                    Id = 1,
                    StageName = "Young Nudy",
                    Type = "person",
                    Location = "Atlanta , Georgia",
                    ActiveStart = new DateTime(2014),
                    ActiveEnd = null,
                    Birthday = new DateTime(1992, 12, 17),
                    FirstName = "Quantavious",
                    LastName = "Thomas",
                    ImageUrl = "https://musify.blob.core.windows.net/data/artists_photo/Young Nudy.jpg"
                }
            );

            // Seed Songs
            modelBuilder.Entity<Songs>().HasData(
                new Songs
                {
                    Id = 1,
                    Title = "SUGAR",
                    Duration = new TimeSpan(0, 2, 28),
                    CreationDate = new DateTime(2025, 8, 8),
                    Mp3Url = "https://musify.blob.core.windows.net/data/music/SUGAR.mp3",
                    ImageUrl = "https://musify.blob.core.windows.net/data/songs_photo/SUGAR.jpg"
                }

            );

            // Seed SongArtists
            modelBuilder.Entity<SongArtists>().HasData(
                new SongArtists { Id = 1, SongId = 1, ArtistId = 1 }
               
            );

            // Seed SongAlternativeTitles
            modelBuilder.Entity<SongAlternativeTitles>().HasData(
                new SongAlternativeTitles { Id = 1, SongId = 1, AlternativeTitle = "Zahar", Language = "Romanian" }
              
            );

            // Seed Albums
            modelBuilder.Entity<Albums>().HasData(
                new Albums
                {
                    Id = 1,
                    Title = "PARADISE",
                    Description = "Young Nudy's third studio album, released on August 8, 2025, featuring a blend of trap and hip-hop sounds with introspective lyrics and collaborations with top artists.",
                    ReleaseDate = new DateTime(2025, 8, 8),
                    ImageUrl = "https://musify.blob.core.windows.net/data/albums_photo/PARADISE.jpg",
                    ArtistId = 1,
                    Genre = "Hip-Hop",
                    Label = "RCA Records"
                }
            );

            // Seed AlbumSongs
            modelBuilder.Entity<AlbumSongs>().HasData(
                new AlbumSongs { Id = 1, AlbumId = 1, SongId = 1, Position = 1 }
               
            );

            // Seed Playlists
            modelBuilder.Entity<Playlists>().HasData(
                new Playlists { Id = 1, Name = "Morning Motivation", UserId = 1, Type = "public", CreatedAt = new DateTime(2024, 1, 1), UpdatedAt = new DateTime(2024, 1, 1) }
            );

            // Seed PlaylistSongs
            modelBuilder.Entity<PlaylistSongs>().HasData(
                new PlaylistSongs { Id = 1, PlaylistId = 1, SongId = 1, Position = 1 }
            );

            // Seed PlaylistFollowers
            modelBuilder.Entity<PlaylistFollowers>().HasData(
            );


            // Seed ArtistsArtists
            modelBuilder.Entity("ArtistsArtists").HasData(
            );
        }
    }
}

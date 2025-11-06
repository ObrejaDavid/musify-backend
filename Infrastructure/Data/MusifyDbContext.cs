using Microsoft.EntityFrameworkCore;
using Domain.Entities;

namespace Infrastructure.Data
{
    public class MusifyDbContext : DbContext
    {
        public MusifyDbContext(DbContextOptions<MusifyDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Song> Songs { get; set; }
        public DbSet<Album> Albums { get; set; }
        public DbSet<Playlist> Playlists { get; set; }
        public DbSet<Artist> Artists { get; set; }

        public DbSet<SongArtist> SongArtists { get; set; }
        public DbSet<SongAlternativeTitles> SongAlternativeTitles { get; set; }
        public DbSet<PlaylistSong> PlaylistSongs { get; set; }
        public DbSet<PlaylistFollower> PlaylistFollowers { get; set; }
        public DbSet<UserPlayHistory> UserPlayHistories { get; set; }
        public DbSet<UserAccessibilitySettings> UserAccessibilitySettings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("Users");

                entity.HasKey(u => u.Id);

                entity.Property(u => u.FirstName)
                      .HasMaxLength(100);

                entity.Property(u => u.LastName)
                      .HasMaxLength(100);

                entity.Property(u => u.Email)
                      .HasMaxLength(255)
                      .IsRequired();

                entity.HasIndex(u => u.Email)
                      .IsUnique();

                entity.Property(u => u.PasswordHash)
                      .HasMaxLength(255)
                      .IsRequired();

                entity.Property(u => u.Country)
                      .HasMaxLength(100);

                entity.Property(u => u.Role)
                      .HasMaxLength(10)
                      .IsRequired();

                entity.Property(u => u.IsActive)
                      .HasDefaultValue(true);

                entity.Property(u => u.IsDeleted)
                      .HasDefaultValue(false);

                entity.Property(u => u.Token)
                      .HasMaxLength(1000);
            });

            modelBuilder.Entity<User>().HasQueryFilter(u => !u.IsDeleted);

            modelBuilder.Entity<Song>(entity =>
            {
                entity.ToTable("Songs");

                entity.HasKey(s => s.Id);

                entity.Property(s => s.Title)
                      .HasMaxLength(255)
                      .IsRequired();

                entity.Property(s => s.Duration);

                entity.Property(s => s.PlayCount);

                entity.Property(s => s.TrackNumber);

                entity.Property(s => s.CreationDate)
                      .HasColumnType("date");

                entity.Property(s => s.Mp3Url)
                      .HasMaxLength(1000);

                entity.Property(s => s.ImageUrl)
                      .HasMaxLength(1000);

                entity.HasOne(s => s.Album)
                      .WithMany(a => a.Songs)
                      .HasForeignKey(s => s.AlbumId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<Album>(entity =>
            {
                entity.ToTable("Albums");

                entity.HasKey(a => a.Id);

                entity.Property(a => a.Description).HasColumnType("varchar(max)");

                entity.Property(a => a.Title)
                      .HasMaxLength(255)
                      .IsRequired();

                entity.Property(a => a.Description)
                      .HasColumnType("varchar(max)");

                entity.Property(a => a.Genre)
                      .HasMaxLength(100);

                entity.Property(a => a.ReleaseDate)
                      .HasColumnType("date");

                entity.Property(a => a.Label)
                      .HasMaxLength(255);

                entity.HasOne(a => a.Artist)
                      .WithMany(ar => ar.Albums)
                      .HasForeignKey(a => a.ArtistId);

                entity.Property(a => a.ImageUrl)
                      .HasMaxLength(1000);

            });

            modelBuilder.Entity<Playlist>(entity =>
            {
                entity.ToTable("Playlists");

                entity.HasKey(p => p.Id);

                entity.Property(p => p.Name)
                      .HasMaxLength(255);

                entity.Property(p => p.Type)
                      .HasMaxLength(10)
                      .IsRequired();

                entity.Property(p => p.CreatedAt)
                      .HasDefaultValueSql("GETDATE()");

                entity.Property(p => p.UpdatedAt)
                      .HasDefaultValueSql("GETDATE()");

                entity.HasOne(p => p.User)
                      .WithMany(u => u.Playlists)
                      .HasForeignKey(p => p.UserId)
                      .OnDelete(DeleteBehavior.Cascade)
                      .IsRequired(false);
            });

            modelBuilder.Entity<Artist>(entity =>
            {
                entity.ToTable("Artists");

                entity.HasKey(a => a.Id);

                entity.Property(a => a.StageName)
                      .HasMaxLength(255);

                entity.Property(a => a.BandName)
                      .HasMaxLength(255);

                entity.Property(a => a.Location)
                      .HasMaxLength(255);

                entity.Property(a => a.Type)
                      .HasMaxLength(10)
                      .IsRequired();

                entity.Property(a => a.FirstName)
                      .HasMaxLength(100);

                entity.Property(a => a.LastName)
                      .HasMaxLength(100);

                entity.Property(a => a.Birthday)
                      .HasColumnType("date");

                entity.Property(a => a.ActiveStart)
                      .HasColumnType("date");

                entity.Property(a => a.ActiveEnd)
                      .HasColumnType("date");

                entity.Property(a => a.ImageUrl)
                      .HasMaxLength(1000);
            });

            modelBuilder.Entity<Artist>()
                        .HasMany(a => a.Members)
                        .WithMany(a => a.Bands)
                        .UsingEntity<Dictionary<string, object>>(
                            "ArtistsArtists",
                            j => j.HasOne<Artist>().WithMany().HasForeignKey("MembersId"),
                            j => j.HasOne<Artist>().WithMany().HasForeignKey("BandsId")
                        );


            modelBuilder.Entity<SongArtist>(entity =>
            {
                entity.ToTable("SongArtists");

                entity.HasKey(sa => sa.Id);

                entity.HasOne(sa => sa.Song)
                      .WithMany(s => s.SongArtists)
                      .HasForeignKey(sa => sa.SongId);

                entity.HasOne(sa => sa.Artist)
                      .WithMany(a => a.SongArtists)
                      .HasForeignKey(sa => sa.ArtistId);
            });

            modelBuilder.Entity<SongAlternativeTitles>(entity =>
            {
                entity.ToTable("SongAlternativeTitles");

                entity.HasKey(x => x.Id);

                entity.Property(x => x.AlternativeTitle).HasMaxLength(255);
                entity.Property(x => x.Language).HasMaxLength(100);

                entity.HasOne(x => x.Song)
                      .WithMany(s => s.AlternativeTitles)
                      .HasForeignKey(x => x.SongId);
            });

            modelBuilder.Entity<PlaylistSong>(entity =>
            {
                entity.ToTable("PlaylistSongs");

                entity.HasKey(x => x.Id);

                entity.Property(x => x.Position);

                entity.HasOne(x => x.Playlist)
                      .WithMany(p => p.PlaylistSongs)
                      .HasForeignKey(x => x.PlaylistId);

                entity.HasOne(x => x.Song)
                      .WithMany(s => s.PlaylistSongs)
                      .HasForeignKey(x => x.SongId);
            });

            modelBuilder.Entity<PlaylistFollower>(entity =>
            {
                entity.ToTable("PlaylistFollowers");

                entity.HasKey(pf => pf.Id);

                entity.HasOne(pf => pf.User)
                      .WithMany(u => u.PlaylistFollowers)
                      .HasForeignKey(pf => pf.UserId)
                      .OnDelete(DeleteBehavior.Restrict)
                      .IsRequired(false);

                entity.HasOne(pf => pf.Playlist)
                      .WithMany(p => p.PlaylistFollowers)
                      .HasForeignKey(pf => pf.PlaylistId);
            });

            modelBuilder.Entity<UserPlayHistory>(entity =>
            {
                entity.ToTable("UserPlayHistories");

                entity.HasKey(uph => uph.Id);

                entity.Property(uph => uph.PlayedAtUtc)
                      .IsRequired();

                entity.Property(uph => uph.Timezone)
                      .HasMaxLength(100);

                entity.HasOne(uph => uph.User)
                      .WithMany(u => u.PlayHistory)
                      .HasForeignKey(uph => uph.UserId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(uph => uph.Song)
                      .WithMany(s => s.UserPlayHistories)
                      .HasForeignKey(uph => uph.SongId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.Property(x => x.PlayCount);

                entity.HasIndex(uph => new { uph.UserId, uph.SongId, uph.PlayedAtUtc });
            });

            modelBuilder.Entity<UserAccessibilitySettings>(entity =>
            {
                entity.ToTable("UserAccessibilitySettings");

                entity.HasKey(uas => uas.Id);

                entity.Property(uas => uas.SpeechRate)
                      .HasDefaultValue(100);

                entity.Property(uas => uas.SpeechVolume)
                      .HasDefaultValue(100);

                entity.Property(uas => uas.SpeechVoice)
                      .HasMaxLength(100)
                      .HasDefaultValue("default");

                entity.Property(uas => uas.ColorScheme)
                      .HasMaxLength(50)
                      .HasDefaultValue("default");

                entity.Property(uas => uas.FontSize)
                      .HasDefaultValue(100);

                entity.Property(uas => uas.CreatedAt)
                      .IsRequired();

                entity.Property(uas => uas.UpdatedAt)
                      .IsRequired();

                entity.HasOne(uas => uas.User)
                      .WithOne(u => u.AccessibilitySettings)
                      .HasForeignKey<UserAccessibilitySettings>(uas => uas.UserId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(uas => uas.UserId)
                      .IsUnique();
            });
        }
    }
}

using Application.Contracts;
using Domain.Entities;
using Moq;

namespace Musify.Tests.Services
{
    public static class RepositoryMock
    {
        public static Mock<IUserRepository> GetMock()
        {
            var mock = new Mock<IUserRepository>();

            var seededUsers = new List<User>
            {
                new User { Id = 1, FirstName = "John", LastName = "Doe", Email = "john@example.com", Token = "" },
                new User { Id = 2, FirstName = "Jane", LastName = "Smith", Email = "jane@example.com", Token = "" },
            };

            mock.Setup(r => r.GetAllUsers()).ReturnsAsync(seededUsers);
            mock.Setup(r => r.GetUserById(1)).ReturnsAsync(seededUsers.First(u => u.Id == 1));
            mock.Setup(r => r.GetUserByEmail("john@example.com")).ReturnsAsync(seededUsers.First(u => u.Email == "john@example.com"));
            mock.Setup(r => r.GetUserByToken("")).ReturnsAsync(seededUsers.First(u => u.Id == 1));

            return mock;
        }

        public static Mock<ISongRepository> GetMockSongRepository()
        {
            var mock = new Mock<ISongRepository>();

            var seededSongs = new List<Song>
            {
                new Song
                {
                    Id           = 1,
                    Title        = "Sunrise Serenade",
                    Duration     = 252,
                    CreationDate = new DateTime(2020, 6, 15),
                    AlternativeTitles = new List<SongAlternativeTitles>
                    {
                        new SongAlternativeTitles {
                            Id               = 101,
                            SongId           = 1,
                            AlternativeTitle = "Aurore Sérénade",
                            Language         = "French"
                        },
                        new SongAlternativeTitles {
                            Id               = 102,
                            SongId           = 1,
                            AlternativeTitle = "Serenata del Alba",
                            Language         = "Spanish"
                        }
                    },
                    SongArtists = new List<SongArtist>
                    {
                        new SongArtist {
                            Id       = 201,
                            SongId   = 1,
                            ArtistId = 11,
                            Artist   = new Artist {
                                Id        = 11,
                                StageName = "Dawn Ensemble",
                                Type      = "band"
                            }
                        }
                    }
                },
                new Song
                {
                    Id           = 2,
                    Title        = "Midnight Echoes",
                    Duration     = 303,
                    CreationDate = new DateTime(2021, 1, 23),
                    AlternativeTitles = new List<SongAlternativeTitles>
                    {
                        new SongAlternativeTitles {
                            Id               = 103,
                            SongId           = 2,
                            AlternativeTitle = "Échos de Minuit",
                            Language         = "French"
                        },
                        new SongAlternativeTitles {
                            Id               = 104,
                            SongId           = 2,
                            AlternativeTitle = "Ecos de Medianoche",
                            Language         = "Spanish"
                        }
                    },
                    SongArtists = new List<SongArtist>
                    {
                        new SongArtist {
                            Id       = 202,
                            SongId   = 2,
                            ArtistId = 12,
                            Artist   = new Artist {
                                Id        = 12,
                                StageName = "Night Whispers",
                                Type      = "band"
                            }
                        }
                    }
                },
                new Song
                {
                    Id           = 3,
                    Title        = "Ocean Whispers",
                    Duration     = 225,
                    CreationDate = new DateTime(2019, 9, 5),
                    AlternativeTitles = new List<SongAlternativeTitles>
                    {
                        new SongAlternativeTitles {
                            Id               = 105,
                            SongId           = 3,
                            AlternativeTitle = "Murmures de l'Océan",
                            Language         = "French"
                        },
                        new SongAlternativeTitles {
                            Id               = 106,
                            SongId           = 3,
                            AlternativeTitle = "Susurros del Océano",
                            Language         = "Spanish"
                        }
                    },
                    SongArtists = new List<SongArtist>
                    {
                        new SongArtist {
                            Id       = 203,
                            SongId   = 3,
                            ArtistId = 13,
                            Artist   = new Artist {
                                Id        = 13,
                                StageName = "Wave Riders",
                                Type      = "band"
                            }
                        }
                    }
                },
                new Song
                {
                    Id           = 4,
                    Title        = "City Lights",
                    Duration     = 295,
                    CreationDate = new DateTime(2022, 3, 12),
                    AlternativeTitles = new List<SongAlternativeTitles>
                    {
                        new SongAlternativeTitles {
                            Id               = 107,
                            SongId           = 4,
                            AlternativeTitle = "Lumières de la Ville",
                            Language         = "French"
                        },
                        new SongAlternativeTitles {
                            Id               = 108,
                            SongId           = 4,
                            AlternativeTitle = "Luces de la Ciudad",
                            Language         = "Spanish"
                        }
                    },
                    SongArtists = new List<SongArtist>
                    {
                        new SongArtist {
                            Id       = 204,
                            SongId   = 4,
                            ArtistId = 14,
                            Artist   = new Artist {
                                Id        = 14,
                                StageName = "Urban Pulse",
                                Type      = "band"
                            }
                        }
                    }
                },
                new Song
                {
                    Id           = 5,
                    Title        = "Desert Sunrise",
                    Duration     = 380,
                    CreationDate = new DateTime(2020, 11, 30),
                    AlternativeTitles = new List<SongAlternativeTitles>
                    {
                        new SongAlternativeTitles {
                            Id               = 109,
                            SongId           = 5,
                            AlternativeTitle = "Lever de Soleil dans le Désert",
                            Language         = "French"
                        },
                        new SongAlternativeTitles {
                            Id               = 110,
                            SongId           = 5,
                            AlternativeTitle = "Amanecer en el Desierto",
                            Language         = "Spanish"
                        }
                    },
                    SongArtists = new List<SongArtist>
                    {
                        new SongArtist {
                            Id       = 205,
                            SongId   = 5,
                            ArtistId = 15,
                            Artist   = new Artist {
                                Id        = 15,
                                StageName = "Sandstorm Symphony",
                                Type      = "band"
                            }
                        }
                    }
                },
            };

            mock.Setup(r => r.GetAllSongs())
                .ReturnsAsync(seededSongs);

            mock.Setup(r => r.GetSongById(It.IsAny<int>()))
                .ReturnsAsync((int id) => seededSongs.Find(s => s.Id == id));

            mock.Setup(r => r.AddSong(It.IsAny<Song>()))
                .ReturnsAsync((Song song) =>
                {
                    song.Id = seededSongs.Max(s => s.Id) + 1;
                    seededSongs.Add(song);
                    return song;
                });

            mock.Setup(r => r.UpdateSong(It.IsAny<Song>()))
                .Returns(Task.CompletedTask)
                .Callback<Song>(song =>
                {
                    var idx = seededSongs.FindIndex(s => s.Id == song.Id);
                    if (idx >= 0) seededSongs[idx].Title = song.Title;
                });

            mock.Setup(r => r.DeleteSong(It.IsAny<Song>()))
                .Returns<Song>(toDelete =>
                {
                    var existing = seededSongs.FirstOrDefault(s => s.Id == toDelete.Id);
                    if (existing != null)
                        seededSongs.Remove(existing);
                    return Task.CompletedTask;
                });

            mock.Setup(r => r.SearchSongsByName(It.IsAny<string>()))
                .ReturnsAsync((string name) =>
                    seededSongs
                        .Where(s => s.Title.Contains(name, StringComparison.OrdinalIgnoreCase)
                                    || s.AlternativeTitles.Any(at =>
                                        at.AlternativeTitle?.Contains(name, StringComparison.OrdinalIgnoreCase) == true))
                        .ToList()
                );

            mock.Setup(r => r.GetTrendingSongs())
                .ReturnsAsync(() => seededSongs
                    .OrderByDescending(s => s.PlaylistSongs.Count)
                    .Take(3)
                    .ToList()
                );

            mock.Setup(r => r.GetSongByIdWithArtists(It.IsAny<int>()))
                .ReturnsAsync((int id) => seededSongs
                    .FirstOrDefault(s => s.Id == id)
                );

            mock.Setup(r => r.GetByIdWithAlternatives(It.IsAny<int>()))
                .ReturnsAsync((int id) => seededSongs
                    .FirstOrDefault(s => s.Id == id)
                );

            mock.Setup(r => r.SaveChanges())
                .Returns(Task.CompletedTask);

            return mock;
        }

        public static Mock<IPlaylistRepository> GetPlaylistMock()
        {
            var mock = new Mock<IPlaylistRepository>();

            var seededPlaylists = new List<Playlist>
            {
                new Playlist
                {
                    Id = 1,
                    Name = "My Favourites",
                    Type = "public",
                    UserId = 1,
                    PlaylistSongs = new List<PlaylistSong>
                    {
                        new PlaylistSong { Id = 1, PlaylistId = 1, SongId = 101, Position = 1 },
                        new PlaylistSong { Id = 2, PlaylistId = 1, SongId = 102, Position = 2 }
                    },
                    PlaylistFollowers = new List<PlaylistFollower>()
                },
                new Playlist
                {
                    Id = 2,
                    Name = "Chill Vibes",
                    Type = "private",
                    UserId = 2,
                    PlaylistSongs = new List<PlaylistSong>(),
                    PlaylistFollowers = new List<PlaylistFollower>()
                }
            };

            var seededAlbums = new List<Album>
            {
                new Album
                {
                    Id = 1,
                    Title = "Test Album",
                    Songs = new List<Song>
                    {
                        new Song { Id = 999, Title = "Test Song", AlbumId = 1 }
                    }
                }
            };

            mock.Setup(r => r.GetAllPlaylists()).ReturnsAsync(seededPlaylists);

            mock.Setup(r => r.GetPlaylistById(It.IsAny<int>()))
                .ReturnsAsync((int id) => seededPlaylists.FirstOrDefault(p => p.Id == id));

            mock.Setup(r => r.CreatePlaylist(It.IsAny<Playlist>()))
                .Returns(Task.CompletedTask);

            mock.Setup(r => r.UpdatePlaylist(It.IsAny<Playlist>()))
                .Returns(Task.CompletedTask);

            mock.Setup(r => r.DeletePlaylist(It.IsAny<int>()))
                .Returns(Task.CompletedTask);

            mock.Setup(r => r.GetSongsInPlaylist(It.Is<int>(id => id == 1))).ReturnsAsync((int playlistId) =>
            {
                var baseSongs = seededPlaylists.FirstOrDefault(p => p.Id == playlistId)?.PlaylistSongs ?? new List<PlaylistSong>();

                if (baseSongs.All(ps => ps.SongId != 999))
                    return baseSongs;
                return new List<PlaylistSong>();
            });

            // Updated to use direct Songs relationship instead of AlbumSongs
            mock.Setup(r => r.GetAlbumWithSongs(2)).ReturnsAsync(new Album
            {
                Id = 2,
                Songs = new List<Song> { new Song { Id = 999, AlbumId = 2 } }
            });

            mock.Setup(r => r.AddSongToPlaylist(It.IsAny<int>(), It.IsAny<int>()))
                .Returns(Task.CompletedTask);

            mock.Setup(r => r.RemoveSongFromPlaylist(It.IsAny<int>(), It.IsAny<int>()))
                .Returns(Task.CompletedTask);

            mock.Setup(r => r.RemoveAlbumFromPlaylist(It.IsAny<int>(), It.IsAny<int>()))
                .Returns(Task.CompletedTask);

            mock.Setup(r => r.GetAlbumsFromPlaylist(It.IsAny<int>()))
                .ReturnsAsync(seededAlbums);

            mock.Setup(r => r.AlbumExists(It.IsAny<int>()))
                .ReturnsAsync((int albumId) => seededAlbums.Any(a => a.Id == albumId));


            mock.Setup(r => r.AddAlbumSongsToPlaylist(It.IsAny<int>(), It.IsAny<int>()))
                .Returns(Task.CompletedTask);

            mock.Setup(r => r.GetPrivatePlaylists())
                .ReturnsAsync(seededPlaylists.Where(p => p.Type == "private"));

            mock.Setup(r => r.GetPublicPlaylists())
                .ReturnsAsync(seededPlaylists.Where(p => p.Type == "public"));

            mock.Setup(r => r.PlaylistExists(It.IsAny<int>()))
                .ReturnsAsync((int id) => seededPlaylists.Any(p => p.Id == id));

            mock.Setup(r => r.GetFollowedPlaylists(It.IsAny<int>()))
                .ReturnsAsync(seededPlaylists.Where(p => p.Type == "public"));

            mock.Setup(r => r.UpdatePlaylistSongsOrder(It.IsAny<IEnumerable<PlaylistSong>>()))
                .Returns(Task.CompletedTask);

            mock.Setup(r => r.FollowPublicPlaylist(It.IsAny<int>(), It.IsAny<int>()))
                .Returns(Task.CompletedTask);

            mock.Setup(r => r.UnfollowPublicPlaylist(It.IsAny<int>(), It.IsAny<int>()))
                .Returns(Task.CompletedTask);

            mock.Setup(r => r.SaveChanges())
                .Returns(Task.CompletedTask);

            mock.Setup(r => r.SearchPlaylistsByName(It.IsAny<string>()))
                .ReturnsAsync((string name) =>
                    seededPlaylists.Where(p => p.Name != null && p.Name.Contains(name)));

            return mock;
        }



        public static Mock<IArtistRepository> GetArtistMock()
        {
            var mock = new Mock<IArtistRepository>();

            var seededArtists = new List<Artist>
            {
                new Artist
                {
                    Id = 1,
                    FirstName = "John",
                    LastName = "Doe",
                    StageName = "JD",
                    Type = "person",
                    ActiveStart = new DateTime(2010, 1, 1),
                    ActiveEnd = null
                },
                new Artist
                {
                    Id = 2,
                    BandName = "The Rockers",
                    Type = "band",
                    Location = "NY",
                    ActiveStart = new DateTime(2005, 1, 1),
                    ActiveEnd = null
                },
                new Artist
                {
                    Id = 3,
                    FirstName = "Emily",
                    LastName = "Stone",
                    StageName = "EmStone",
                    Type = "person",
                    ActiveStart = new DateTime(2012, 5, 1)
                }
            };

            mock.Setup(r => r.GetAll()).ReturnsAsync(seededArtists);

            mock.Setup(r => r.GetAllArtists()).ReturnsAsync(seededArtists.Where(a => a.Type == "person"));

            mock.Setup(r => r.GetAllBands()).ReturnsAsync(seededArtists.Where(a => a.Type == "band"));

            mock.Setup(r => r.GetArtistById(It.IsAny<int>())).ReturnsAsync((int id) => seededArtists.FirstOrDefault(a => a.Id == id));

            mock.Setup(r => r.AddArtist(It.IsAny<Artist>())).Callback<Artist>(artist => seededArtists.Add(artist)).Returns(Task.CompletedTask);

            mock.Setup(r => r.UpdateArtist(It.IsAny<Artist>())).Returns(Task.CompletedTask);

            mock.Setup(r => r.DeleteArtist(It.IsAny<Artist>())).Callback<Artist>(artist => seededArtists.Remove(artist)).Returns(Task.CompletedTask);

            mock.Setup(r => r.AddBand(It.IsAny<Artist>())).Callback<Artist>(band => seededArtists.Add(band)).Returns(Task.CompletedTask);

            mock.Setup(r => r.RemoveBand(It.IsAny<Artist>())).Callback<Artist>(band => seededArtists.Remove(band)).Returns(Task.CompletedTask);

            mock.Setup(r => r.Search(It.IsAny<string>()))
                .ReturnsAsync((string name) =>
                    seededArtists.Where(a =>
                        (a.StageName != null && a.StageName.Contains(name, StringComparison.OrdinalIgnoreCase)) ||
                        (a.BandName != null && a.BandName.Contains(name, StringComparison.OrdinalIgnoreCase)) ||
                        (a.FirstName != null && a.FirstName.Contains(name, StringComparison.OrdinalIgnoreCase)) ||
                        (a.LastName != null && a.LastName.Contains(name, StringComparison.OrdinalIgnoreCase))
                    ));

            return mock;
        }

        public static Mock<IAlbumRepository> GetAlbumMock()
        {
            var mock = new Mock<IAlbumRepository>();

            var seededAlbums = new List<Album>
            {
                new Album
                {
                    Id = 1,
                    Title = "Debut Album",
                    Description = "First release",
                    Genre = "Pop",
                    ArtistId = 1,
                    ReleaseDate = new DateTime(2021, 3, 1),
                    Label = "Universal",
                    Songs = new List<Song>()
                },
                new Album
                {
                    Id = 2,
                    Title = "Night Sparks",
                    Description = "Second release",
                    Genre = "Electronic",
                    ArtistId = 4,
                    ReleaseDate = new DateTime(2023, 10, 15),
                    Label = "ElectroBeat",
                    Songs = new List<Song>()
                }
            };

            var seededSongs = new List<Song>
            {
                new Song { Id = 1, Title = "Song A", Duration = 210, CreationDate = new DateTime(2021, 1, 1), AlbumId = 1 }, // 3:30 in seconds
                new Song { Id = 2, Title = "Midnight Fire", Duration = 255, CreationDate = new DateTime(2023, 6, 12), AlbumId = 2 }, // 4:15 in seconds
                new Song { Id = 3, Title = "Rise Again", Duration = 178, CreationDate = new DateTime(2022, 11, 20), AlbumId = 2 } // 2:58 in seconds
            };

            // Set up album-song relationships
            seededAlbums[0].Songs.Add(seededSongs[0]); // Album 1 has Song A
            seededAlbums[1].Songs.Add(seededSongs[1]); // Album 2 has Midnight Fire
            seededAlbums[1].Songs.Add(seededSongs[2]); // Album 2 has Rise Again

            mock.Setup(r => r.GetAllAlbums()).ReturnsAsync(seededAlbums);

            mock.Setup(r => r.GetAllArtistAlbums(4)).ReturnsAsync(seededAlbums.Where(a => a.ArtistId == 4));

            mock.Setup(r => r.GetAllAlbumSongs(It.IsAny<int>()))
                .ReturnsAsync((int albumId) => seededSongs.Where(s => s.AlbumId == albumId));

            mock.Setup(r => r.GetAlbumsById(It.IsAny<int>()))
                .ReturnsAsync((int id) => seededAlbums.FirstOrDefault(a => a.Id == id));

            mock.Setup(r => r.SearchAlbums(It.IsAny<string>()))
                .ReturnsAsync((string query) => seededAlbums.Where(a => a.Title.Contains(query)));

            mock.Setup(r => r.SearchAlbumsByGenre(It.IsAny<string>()))
                .ReturnsAsync((string genre) => seededAlbums.Where(a => a.Genre.Contains(genre)));

            mock.Setup(r => r.CreateAlbums(It.IsAny<Album>()))
                .Returns(Task.CompletedTask);

            mock.Setup(r => r.UpdateAlbums(It.IsAny<Album>()))
                .Returns(Task.CompletedTask);

            mock.Setup(r => r.DeleteAlbums(It.IsAny<int>()))
                .Returns(Task.CompletedTask);

            mock.Setup(r => r.AddSongToAlbum(It.IsAny<int>(), It.IsAny<int>()))
                .Returns(Task.CompletedTask);

            mock.Setup(r => r.RemoveSongFromAlbum(It.IsAny<int>()))
                .Returns(Task.CompletedTask);

            mock.Setup(r => r.SongExistsInAlbum(It.IsAny<int>(), It.IsAny<int>()))
                .ReturnsAsync((int albumId, int songId) =>
                    seededSongs.Any(s => s.Id == songId && s.AlbumId == albumId));

            mock.Setup(r => r.GetSongAlbum(It.IsAny<int>()))
                .ReturnsAsync((int songId) =>
                {
                    var song = seededSongs.FirstOrDefault(s => s.Id == songId);
                    if (song?.AlbumId != null)
                        return seededAlbums.FirstOrDefault(a => a.Id == song.AlbumId);
                    return null;
                });

            mock.Setup(r => r.GetAlbumWithSongs(It.IsAny<int>()))
                .ReturnsAsync((int albumId) => seededAlbums.FirstOrDefault(a => a.Id == albumId));

            return mock;
        }


    }
}

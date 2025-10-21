using Domain.Entities;
using Musify.DTOs.SongDTOs;

namespace Musify.Mapping
{
    public static class SongMappingExtensions
    {
        public static void ToDto(this Song src, SongDTO dto)
        {
            dto.Id = src.Id;
            dto.Title = src.Title;
            dto.Duration = src.Duration > 0 ? src.Duration : 0;
            dto.CreationDate = src.CreationDate;
            dto.ImageUrl = $"/api/Song/photo/{src.Id}";
            dto.Mp3Url = $"/api/Song/streaming/{src.Id}";
            dto.AlbumId = src.AlbumId ?? 0;

            if (src.SongArtists?.Any() == true)
            {
                dto.ArtistIds = src.SongArtists
                    .Where(sa => sa.Artist != null)
                    .Select(sa => sa.Artist!.Id)
                    .ToArray();

                dto.ArtistsStageName = src.SongArtists
                    .Where(sa => sa.Artist != null)
                    .Select(sa => GetArtistDisplayName(sa.Artist!))
                    .Where(name => !string.IsNullOrWhiteSpace(name))
                    .ToArray();
            }
            else
            {
                dto.ArtistIds = Array.Empty<int>();
                dto.ArtistsStageName = Array.Empty<string>();
            }
        }

        public static void ToDto(this Song src, SongWithAlternativeTitlesDTO dto)
        {
            dto.Title = src.Title;
            dto.CreationDate = src.CreationDate;
            dto.Duration = src.Duration > 0 ? src.Duration : 0;
            dto.ImageUrl = $"/api/Songs/photo/{src.Id}";
            dto.Mp3Url = $"/api/Songs/streaming/{src.Id}";

            dto.AlternativeTitles = src.AlternativeTitles?
                           .Select(at => at.ToDto())
                           .ToList();

            dto.SongId = src.Id;
            dto.ArtistsStageName = src.SongArtists
                                    .Where(sa => sa.Artist != null)
                                    .Select(sa => GetArtistDisplayName(sa.Artist!))
                                    .Where(name => !string.IsNullOrWhiteSpace(name))
                                    .ToList();
        }

        public static void ToDto(this Song src, SongAlbumDTO dto)
        {
            dto.song = new SongDTO();
            ToDto(src, dto.song);
            dto.PlayCount = src.PlayCount;
            dto.AlbumId = src.AlbumId;
            dto.TrackNumber = src.TrackNumber;
        }

        


        private static string GetArtistDisplayName(Artist artist)
        {
            if (artist.Type == "band")
            {
                return artist.BandName ?? artist.StageName ?? string.Empty;
            }
            return artist.StageName ?? $"{artist.FirstName} {artist.LastName}".Trim();
        }


        public static AlternativeTitleDTO ToDto(this SongAlternativeTitles src) => new()
        {
            Title = src.AlternativeTitle!,
            Language = src.Language
        };

        public static Song ToEntity(this SongCreationDTO dto)
        {
            var song = new Song
            {
                Title = dto.Title,
                Duration = dto.Duration,
                CreationDate = dto.CreationDate == default(DateTime) ? DateTime.UtcNow : dto.CreationDate,
                AlbumId = dto.AlbumId,
                Mp3Url = dto.Mp3Url,
                ImageUrl = dto.ImageUrl
            };

            if (dto.ArtistIds?.Any() == true)
            {
                song.SongArtists = dto.ArtistIds
                    .Select(id => new SongArtist { ArtistId = id })
                    .ToList();
            }

            return song;
        }

        public static void ToEntity(this SongUpdateDTO dto, Song existing)
        {
            existing.Title = dto.Title;
            existing.ImageUrl = dto.ImageUrl;
            existing.Mp3Url = dto.Mp3Url;

            if (dto.ArtistIds != null)
            {
                existing.SongArtists = dto.ArtistIds
                    .Select(artistId => new SongArtist
                    {
                        ArtistId = artistId,
                        SongId = existing.Id
                    })
                    .ToList();
            }
        }

        public static List<SongAlternativeTitles> ToAlternativeEntities(this AlternativeTitlesSongDTO dto, int songId)
        {
            if (dto.Title.Count != dto.Language.Count)
                throw new ArgumentException(
                  "Titles and Languages count must match", nameof(dto));

            return dto.Title
                .Select((title, idx) => new SongAlternativeTitles
                {
                    SongId = songId,
                    AlternativeTitle = title,
                    Language = dto.Language[idx]
                })
                .ToList();
        }
    }
}


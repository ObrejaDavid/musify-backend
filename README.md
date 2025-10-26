# Musify Backend

## Overview

Musify is a backend application built with ASP.NET Core (.NET 8), designed to manage music-related data such as albums, songs, artists, playlists, and users. The solution follows a clean architecture, separating concerns into Domain, Application, Infrastructure, and Presentation layers.

## Architecture

- **Domain**: Contains core entities (Album, Song, Artist, Playlist, User, etc.) and business models.
- **Application**: Defines interfaces and use cases for business logic (e.g., `IAlbumService`, `ISongService`, `IArtistService`, `IPlaylistService`, `IUserService`).
- **Infrastructure**: Implements repositories for data access using Entity Framework Core with SQL Server (`MusifyDbContext`). Handles migrations and seeding.
- **Presentation (Musify)**: ASP.NET Core Web API exposing controllers for Albums, Songs, Artists, Playlists, Users, and Authentication.


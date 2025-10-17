using Application.Interfaces;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Moq;
using Musify.Controllers;
using Musify.DTOs.ArtistDTOs;
using Xunit;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using Azure.Storage.Blobs;

namespace Musify.Tests.Controllers
{
    public class ArtistControllerTests
    {
        private readonly Mock<IArtistService> _artistServiceMock;
        private readonly Mock<IConfiguration> _configurationMock;
        private readonly Mock<BlobServiceClient> _blobServiceClientMock;
        private readonly ArtistController _controller;

        public ArtistControllerTests()
        {
            _artistServiceMock = new Mock<IArtistService>();
            _configurationMock = new Mock<IConfiguration>();
            _blobServiceClientMock = new Mock<BlobServiceClient>();
            _controller = new ArtistController(_artistServiceMock.Object, _blobServiceClientMock.Object, _configurationMock.Object);
        }

        [Fact]
        public async Task GetArtistById_ReturnsOk_WhenArtistExists()
        {
            var artist = new Artist { Id = 1, FirstName = "John", StageName = "JD", ImageUrl = "img.jpg" };
            _artistServiceMock.Setup(s => s.GetArtistById(1)).ReturnsAsync(artist);

            var result = await _controller.GetArtistById(1);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var dto = Assert.IsType<ArtistDto>(okResult.Value);
            Assert.Equal("John", dto.FirstName);
        }

        [Fact]
        public async Task GetArtistById_ReturnsNotFound_WhenArtistDoesNotExist()
        {
            _artistServiceMock.Setup(s => s.GetArtistById(99)).ReturnsAsync((Artist)null);

            var result = await _controller.GetArtistById(99);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task GetAll_ReturnsAllArtists()
        {
            var artists = new List<Artist>
            {
                new Artist { Id = 1, FirstName = "A" },
                new Artist { Id = 2, FirstName = "B" }
            };
            _artistServiceMock.Setup(s => s.GetAll()).ReturnsAsync(artists);

            var result = await _controller.GetAll();

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var dtos = Assert.IsAssignableFrom<IEnumerable<ArtistDto>>(okResult.Value);
            Assert.Equal(2, dtos.Count());
        }

        [Fact]
        public async Task CreateArtist_ReturnsOk_WhenValid()
        {
            var dto = new ArtistCreateDTO
            {
                FirstName = "Alice",
                LastName = "Smith",
                StageName = "Ali",
                ActiveStart = DateTime.UtcNow,
                Birthday = new DateTime(1990, 1, 1), 
                Location = "LA",
                ImageUrl = "alice.jpg" 
            };

            _artistServiceMock.Setup(s => s.AddArtist(It.IsAny<Artist>())).Returns(Task.CompletedTask);

            var result = await _controller.CreateArtist(dto);

            Assert.IsType<OkResult>(result.Result);
            _artistServiceMock.Verify(s => s.AddArtist(It.IsAny<Artist>()), Times.Once);
        }

        [Fact]
        public async Task CreateArtist_ReturnsBadRequest_WhenDtoIsNull()
        {
            var result = await _controller.CreateArtist(null);

            var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
            var errors = Assert.IsType<List<string>>(badRequest.Value);
            Assert.Contains("DTO cannot be null.", errors);
        }

        [Fact]
        public async Task UpdateArtist_ReturnsOk_WhenValid()
        {
            var dto = new ArtistUpdateDTO
            {
                Id = 1,
                StageName = "JD",
                Location = "NY",
                ActiveStart = DateTime.UtcNow,
                ImageUrl = "img.jpg"
            };

            _artistServiceMock.Setup(s => s.UpdateArtist(It.IsAny<Artist>())).Returns(Task.CompletedTask);

            var result = await _controller.UpdateArtist(dto);

            Assert.IsType<OkResult>(result);
            _artistServiceMock.Verify(s => s.UpdateArtist(It.IsAny<Artist>()), Times.Once);
        }

        [Fact]
        public async Task DeleteArtist_ReturnsOk()
        {
            _artistServiceMock.Setup(s => s.GetArtistById(1)).ReturnsAsync(new Artist { Id = 1, Type = "person" });
            _artistServiceMock.Setup(s => s.DeleteArtist(It.IsAny<Artist>())).Returns(Task.CompletedTask);

            var result = await _controller.DeleteArtist(1);

            Assert.IsType<OkResult>(result);
            _artistServiceMock.Verify(s => s.DeleteArtist(It.IsAny<Artist>()), Times.Once);
        }

        [Fact]
        public async Task Search_ReturnsArtists_WhenFound()
        {
            var artists = new List<Artist> { new Artist { Id = 1, FirstName = "John" } };
            _artistServiceMock.Setup(s => s.Search("John")).ReturnsAsync(artists);

            var result = await _controller.Search("John");

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var found = Assert.IsAssignableFrom<IEnumerable<Artist>>(okResult.Value);
            Assert.Single(found);
        }

        [Fact]
        public async Task GetPhoto_ReturnsNotFound_WhenNoImage()
        {
            _artistServiceMock.Setup(s => s.GetArtistById(1)).ReturnsAsync(new Artist { Id = 1, ImageUrl = null });

            var result = await _controller.GetPhoto(1);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task CreateBand_ReturnsOk_WhenValid()
        {
            var dto = new BandCreateDTO
            {
                BandName = "The Band",
                Location = "LA",
                ActiveStart = DateTime.UtcNow
            };

            _artistServiceMock.Setup(s => s.AddBand(It.IsAny<Artist>())).Returns(Task.CompletedTask);

            var result = await _controller.CreateBand(dto);

            Assert.IsType<OkResult>(result.Result);
            _artistServiceMock.Verify(s => s.AddBand(It.IsAny<Artist>()), Times.Once);
        }

        [Fact]
        public async Task DeleteBand_ReturnsOk()
        {
            _artistServiceMock.Setup(s => s.GetBandById(2)).ReturnsAsync(new Artist { Id = 2, Type = "band" });
            _artistServiceMock.Setup(s => s.RemoveBand(It.IsAny<Artist>())).Returns(Task.CompletedTask);

            var result = await _controller.DeleteBand(2);

            Assert.IsType<OkResult>(result);
            _artistServiceMock.Verify(s => s.RemoveBand(It.IsAny<Artist>()), Times.Once);
        }

        [Fact]
        public async Task Controller_Propagates_Service_Exception()
        {
            _artistServiceMock.Setup(s => s.GetArtistById(It.IsAny<int>())).ThrowsAsync(new Exception("Service error"));

            await Assert.ThrowsAsync<Exception>(() => _controller.GetArtistById(1));
        }
    }
}

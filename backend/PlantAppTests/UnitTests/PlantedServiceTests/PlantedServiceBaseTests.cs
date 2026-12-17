using Microsoft.Extensions.Logging;
using Moq;
using PlantApp.Domain.Interfaces;
using PlantApp.Domain.Interfaces.Repository;
using PlantApp.Domain.Models;
using PlantApp.Domain.Models.Interfaces;
using PlantApp.Domain.Services.Data;

namespace PlantAppTests.UnitTests.PlantedServiceTests;

public class PlantedServiceBaseTests
{
    protected Mock<IPlantedRepository> _repositoryMock;
    protected Mock<IImageService> _imageServiceMock;
    protected Mock<IPlantRepository> _plantRepoMock;
    protected Mock<IGrowthLogRepository> _growthLogRepoMock;
    protected Mock<IRepository<Place>> _placeRepoMock;
    protected Mock<IRepository<PlantStatus>> _statusRepoMock;
    protected Mock<IPlantGroupRepository> _groupRepoMock;
    protected Mock<ICurrentUserContext> _userContextMock;
    protected Mock<ILogger<PlantedService>> _loggerMock;
    protected PlantedService _service;

    [SetUp]
    public void Setup()
    {
        _repositoryMock = new Mock<IPlantedRepository>();
        _imageServiceMock = new Mock<IImageService>();
        _plantRepoMock = new Mock<IPlantRepository>();
        _growthLogRepoMock = new Mock<IGrowthLogRepository>();
        _placeRepoMock = new Mock<IRepository<Place>>();
        _statusRepoMock = new Mock<IRepository<PlantStatus>>();
        _groupRepoMock = new Mock<IPlantGroupRepository>();
        _userContextMock = new Mock<ICurrentUserContext>();
        _loggerMock = new Mock<ILogger<PlantedService>>();

        _userContextMock.Setup(u => u.GetCurrentUserId()).Returns(1);
        _userContextMock.Setup(u => u.GetCurrentUserRoleId()).Returns(2); // not admin

        _service = new PlantedService(
            _repositoryMock.Object,
            _imageServiceMock.Object,
            _plantRepoMock.Object,
            _growthLogRepoMock.Object,
            _placeRepoMock.Object,
            _statusRepoMock.Object,
            _groupRepoMock.Object,
            _userContextMock.Object,
            _loggerMock.Object
        );
    }
}

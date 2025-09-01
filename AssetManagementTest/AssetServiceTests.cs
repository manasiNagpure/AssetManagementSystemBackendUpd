using AssetManagementSystem.Exceptions;
using AssetManagementSystem.Interfaces;
using AssetManagementSystem.Models;
using AssetManagementSystem.Services;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AssetManagementSystem.Tests.Services
{
    [TestFixture]
    public class AssetServiceTests
    {
        private Mock<IRepository<int, Asset>> _repoMock;
        private AssetService _service;

        [SetUp]
        public void Setup()
        {
            _repoMock = new Mock<IRepository<int, Asset>>();
            _service = new AssetService(_repoMock.Object);
        }

        //------------------------------------
        // ✅ Add Asset Tests
        //------------------------------------
        [Test]
        public async Task AddAsset_WhenUniqueAssetNo_ShouldAddAndReturnAsset()
        {
            var asset = new Asset { AssetId = 1, AssetNo = "AS1001", AssetName = "Laptop" };

            _repoMock.Setup(r => r.GetAll()).ReturnsAsync(new List<Asset>()); // Empty list
            _repoMock.Setup(r => r.Add(It.IsAny<Asset>())).ReturnsAsync(asset);

            var result = await _service.AddAsset(asset);

            Assert.IsNotNull(result);
            Assert.AreEqual("Available", result.AssetStatus);
            Assert.AreEqual(asset.AssetId, result.AssetId);
            _repoMock.Verify(r => r.Add(asset), Times.Once);
        }

        [Test]
        public void AddAsset_WhenDuplicateAssetNo_ShouldThrowDuplicateRequestException()
        {
            var asset = new Asset { AssetId = 1, AssetNo = "AS1001", AssetName = "Laptop" };
            var existing = new List<Asset> { new Asset { AssetNo = "AS1001" } };

            _repoMock.Setup(r => r.GetAll()).ReturnsAsync(existing);

            Assert.ThrowsAsync<DuplicateRequestException>(() => _service.AddAsset(asset));
            _repoMock.Verify(r => r.Add(It.IsAny<Asset>()), Times.Never);
        }

        //------------------------------------
        // ✅ Update Asset Tests
        //------------------------------------
        [Test]
        public async Task UpdateAsset_ShouldReturnUpdatedAsset()
        {
            var asset = new Asset { AssetId = 2, AssetNo = "AS2001", AssetName = "Monitor" };

            _repoMock.Setup(r => r.Update(2, asset)).ReturnsAsync(asset);

            var result = await _service.UpdateAsset(2, asset);

            Assert.AreEqual("Monitor", result.AssetName);
        }

        //------------------------------------
        // ✅ Delete Asset Tests
        //------------------------------------
        [Test]
        public async Task DeleteAsset_WhenFound_ShouldReturnDeletedAsset()
        {
            var asset = new Asset { AssetId = 5, AssetNo = "AS5001", AssetName = "Phone" };

            _repoMock.Setup(r => r.GetById(5)).ReturnsAsync(asset);
            _repoMock.Setup(r => r.Delete(5)).ReturnsAsync(asset);

            var result = await _service.DeleteAsset(5);

            Assert.AreEqual("Phone", result.AssetName);
        }

        [Test]
        public void DeleteAsset_WhenNotFound_ShouldThrowNotFoundException()
        {
            _repoMock.Setup(r => r.GetById(10)).ReturnsAsync((Asset)null);

            Assert.ThrowsAsync<NotFoundException>(() => _service.DeleteAsset(10));
        }

        //------------------------------------
        // ✅ Get Assets Tests (Paged)
        //------------------------------------
        [Test]
        public async Task GetAssets_WhenDataExists_ShouldReturnPagedAssets()
        {
            var assets = new List<Asset>
            {
                new Asset { AssetId = 1, AssetNo = "AS1001", AssetName = "Laptop" },
                new Asset { AssetId = 2, AssetNo = "AS1002", AssetName = "Monitor" },
                new Asset { AssetId = 3, AssetNo = "AS1003", AssetName = "Keyboard" }
            };

            _repoMock.Setup(r => r.GetPaged(1, 2)).ReturnsAsync(assets.Take(2));

            var result = await _service.GetAssets(1, 2);

            Assert.AreEqual(2, result.Count());
            Assert.AreEqual("Laptop", result.First().AssetName);
        }

        [Test]
        public void GetAssets_WhenEmpty_ShouldThrowNoEntriesException()
        {
            _repoMock.Setup(r => r.GetPaged(1, 5)).ReturnsAsync(new List<Asset>());

            Assert.ThrowsAsync<NoEntriesException>(() => _service.GetAssets(1, 5));
        }

        //------------------------------------
        // ✅ Get Asset By Id Tests
        //------------------------------------
        [Test]
        public async Task GetAssetById_WhenFound_ShouldReturnAsset()
        {
            var asset = new Asset { AssetId = 3, AssetNo = "AS3001", AssetName = "Printer" };

            _repoMock.Setup(r => r.GetById(3)).ReturnsAsync(asset);

            var result = await _service.GetAssetById(3);

            Assert.IsNotNull(result);
            Assert.AreEqual("Printer", result.AssetName);
        }

        [Test]
        public void GetAssetById_WhenNotFound_ShouldThrowNotFoundException()
        {
            _repoMock.Setup(r => r.GetById(99)).ReturnsAsync((Asset)null);

            Assert.ThrowsAsync<NotFoundException>(() => _service.GetAssetById(99));
        }
    }
}

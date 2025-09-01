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
    public class AssetAllocationServiceTests
    {
        private Mock<IRepository<int, AssetAllocation>> _repoMock;
        private AssetAllocationService _service;

        [SetUp]
        public void Setup()
        {
            _repoMock = new Mock<IRepository<int, AssetAllocation>>();
            _service = new AssetAllocationService(_repoMock.Object);
        }

        //------------------------------------
        // ✅ Allocate Asset Tests
        //------------------------------------
        [Test]
        public async Task AllocateAsset_WhenNotAlreadyAllocated_ShouldReturnAdded()
        {
            var allocation = new AssetAllocation { AssetAllocationId = 1, AssetId = 10, EmployeeId = 20, Status = "Active" };
            _repoMock.Setup(r => r.GetAll()).ReturnsAsync(new List<AssetAllocation>()); // No active allocation
            _repoMock.Setup(r => r.Add(allocation)).ReturnsAsync(allocation);

            var result = await _service.AllocateAsset(allocation);

            Assert.AreEqual(allocation, result);
            _repoMock.Verify(r => r.Add(allocation), Times.Once);
        }

        [Test]
        public void AllocateAsset_WhenAlreadyAllocated_ShouldThrowException()
        {
            var allocation = new AssetAllocation { AssetAllocationId = 2, AssetId = 10, EmployeeId = 30, Status = "Active" };
            var existing = new List<AssetAllocation> { new AssetAllocation { AssetId = 10, Status = "Active" } };

            _repoMock.Setup(r => r.GetAll()).ReturnsAsync(existing);

            Assert.ThrowsAsync<AssetAlreadyAllocatedException>(() => _service.AllocateAsset(allocation));
            _repoMock.Verify(r => r.Add(It.IsAny<AssetAllocation>()), Times.Never);
        }

        //------------------------------------
        // ✅ Update Allocation Tests
        //------------------------------------
        [Test]
        public async Task UpdateAllocation_ShouldReturnUpdated()
        {
            var allocation = new AssetAllocation { AssetAllocationId = 1, AssetId = 10, EmployeeId = 20, Status = "Active" };

            _repoMock.Setup(r => r.Update(1, allocation)).ReturnsAsync(allocation);

            var result = await _service.UpdateAllocation(1, allocation);

            Assert.AreEqual(1, result.AssetAllocationId);
        }

        //------------------------------------
        // ✅ Delete Allocation Tests
        //------------------------------------
        [Test]
        public async Task DeleteAllocation_WhenFound_ShouldReturnDeleted()
        {
            var allocation = new AssetAllocation { AssetAllocationId = 1, AssetId = 10, EmployeeId = 20 };

            _repoMock.Setup(r => r.GetById(1)).ReturnsAsync(allocation);
            _repoMock.Setup(r => r.Delete(1)).ReturnsAsync(allocation);

            var result = await _service.DeleteAllocation(1);

            Assert.AreEqual(allocation, result);
        }

        [Test]
        public void DeleteAllocation_WhenNotFound_ShouldThrowNotFoundException()
        {
            _repoMock.Setup(r => r.GetById(99)).ReturnsAsync((AssetAllocation)null);

            Assert.ThrowsAsync<NotFoundException>(() => _service.DeleteAllocation(99));
        }

        //------------------------------------
        // ✅ Get All Allocations Tests
        //------------------------------------
        [Test]
        public async Task GetAllAllocations_WhenDataExists_ShouldReturnAll()
        {
            var data = new List<AssetAllocation>
            {
                new AssetAllocation { AssetAllocationId = 1, AssetId = 10, EmployeeId = 20 },
                new AssetAllocation { AssetAllocationId = 2, AssetId = 11, EmployeeId = 21 }
            };

            _repoMock.Setup(r => r.GetAll()).ReturnsAsync(data);

            var result = await _service.GetAllAllocations();

            Assert.AreEqual(2, result.Count());
        }

        [Test]
        public void GetAllAllocations_WhenEmpty_ShouldThrowNoEntriesException()
        {
            _repoMock.Setup(r => r.GetAll()).ReturnsAsync(new List<AssetAllocation>());

            Assert.ThrowsAsync<NoEntriesException>(() => _service.GetAllAllocations());
        }

        //------------------------------------
        // ✅ Get Allocation By Id Tests
        //------------------------------------
        [Test]
        public async Task GetAllocationById_WhenFound_ShouldReturnAllocation()
        {
            var allocation = new AssetAllocation { AssetAllocationId = 1, AssetId = 10, EmployeeId = 20 };

            _repoMock.Setup(r => r.GetById(1)).ReturnsAsync(allocation);

            var result = await _service.GetAllocationById(1);

            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.AssetAllocationId);
        }

        [Test]
        public void GetAllocationById_WhenNotFound_ShouldThrowNotFoundException()
        {
            _repoMock.Setup(r => r.GetById(5)).ReturnsAsync((AssetAllocation)null);

            Assert.ThrowsAsync<NotFoundException>(() => _service.GetAllocationById(5));
        }
    }
}

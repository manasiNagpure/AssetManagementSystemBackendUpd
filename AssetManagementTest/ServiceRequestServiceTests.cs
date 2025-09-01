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
    public class ServiceRequestServiceTests
    {
        private Mock<IRepository<int, ServiceRequest>> _repoMock;
        private ServiceRequestService _service;

        [SetUp]
        public void Setup()
        {
            _repoMock = new Mock<IRepository<int, ServiceRequest>>();
            _service = new ServiceRequestService(_repoMock.Object);
        }

        //------------------------------------
        // ✅ AddRequest Tests
        //------------------------------------
        [Test]
        public async Task AddRequest_WhenNoDuplicate_ShouldReturnAddedRequest()
        {
            var request = new ServiceRequest { ServiceRequestId = 1, AssetAllocationId = 100, Description = "Fix Laptop" };

            _repoMock.Setup(r => r.GetAll()).ReturnsAsync(new List<ServiceRequest>());
            _repoMock.Setup(r => r.Add(request)).ReturnsAsync(request);

            var result = await _service.AddRequest(request);

            Assert.IsNotNull(result);
            Assert.AreEqual("Open", result.Status);
            Assert.AreEqual("Fix Laptop", result.Description);
            _repoMock.Verify(r => r.Add(request), Times.Once);
        }

        [Test]
        public void AddRequest_WhenDuplicateOpenExists_ShouldThrowDuplicateRequestException()
        {
            var request = new ServiceRequest { ServiceRequestId = 2, AssetAllocationId = 101, Description = "Replace Mouse" };
            var existing = new List<ServiceRequest>
            {
                new ServiceRequest { ServiceRequestId = 10, AssetAllocationId = 101, Status = "Open" }
            };

            _repoMock.Setup(r => r.GetAll()).ReturnsAsync(existing);

            Assert.ThrowsAsync<DuplicateRequestException>(() => _service.AddRequest(request));
            _repoMock.Verify(r => r.Add(It.IsAny<ServiceRequest>()), Times.Never);
        }

        //------------------------------------
        // ✅ UpdateRequest Tests
        //------------------------------------
        [Test]
        public async Task UpdateRequest_ShouldReturnUpdatedRequest()
        {
            var request = new ServiceRequest { ServiceRequestId = 3, AssetAllocationId = 200, Description = "Reinstall OS" };

            _repoMock.Setup(r => r.Update(3, request)).ReturnsAsync(request);

            var result = await _service.UpdateRequest(3, request);

            Assert.IsNotNull(result);
            Assert.AreEqual("Reinstall OS", result.Description);
        }

        //------------------------------------
        // ✅ DeleteRequest Tests
        //------------------------------------
        [Test]
        public async Task DeleteRequest_WhenFound_ShouldReturnDeletedRequest()
        {
            var request = new ServiceRequest { ServiceRequestId = 4, AssetAllocationId = 300, Description = "Fix Screen" };

            _repoMock.Setup(r => r.GetById(4)).ReturnsAsync(request);
            _repoMock.Setup(r => r.Delete(4)).ReturnsAsync(request);

            var result = await _service.DeleteRequest(4);

            Assert.AreEqual("Fix Screen", result.Description);
        }

        [Test]
        public void DeleteRequest_WhenNotFound_ShouldThrowNotFoundException()
        {
            _repoMock.Setup(r => r.GetById(999)).ReturnsAsync((ServiceRequest)null);

            Assert.ThrowsAsync<NotFoundException>(() => _service.DeleteRequest(999));
        }

        //------------------------------------
        // ✅ GetRequests Tests (Paged)
        //------------------------------------
        [Test]
        public async Task GetRequests_WhenDataExists_ShouldReturnRequests()
        {
            var requests = new List<ServiceRequest>
            {
                new ServiceRequest { ServiceRequestId = 1, AssetAllocationId = 10, Description = "Check Keyboard" },
                new ServiceRequest { ServiceRequestId = 2, AssetAllocationId = 11, Description = "Upgrade OS" }
            };

            _repoMock.Setup(r => r.GetPaged(1, 2)).ReturnsAsync(requests);

            var result = await _service.GetRequests(1, 2);

            Assert.AreEqual(2, result.Count());
            Assert.AreEqual("Check Keyboard", result.First().Description);
        }

        [Test]
        public void GetRequests_WhenEmpty_ShouldThrowNoEntriesException()
        {
            _repoMock.Setup(r => r.GetPaged(1, 5)).ReturnsAsync(new List<ServiceRequest>());

            Assert.ThrowsAsync<NoEntriesException>(() => _service.GetRequests(1, 5));
        }

        //------------------------------------
        // ✅ GetRequestById Tests
        //------------------------------------
        [Test]
        public async Task GetRequestById_WhenFound_ShouldReturnRequest()
        {
            var request = new ServiceRequest { ServiceRequestId = 5, AssetAllocationId = 500, Description = "Battery Issue" };

            _repoMock.Setup(r => r.GetById(5)).ReturnsAsync(request);

            var result = await _service.GetRequestById(5);

            Assert.IsNotNull(result);
            Assert.AreEqual("Battery Issue", result.Description);
        }

        [Test]
        public void GetRequestById_WhenNotFound_ShouldThrowNotFoundException()
        {
            _repoMock.Setup(r => r.GetById(888)).ReturnsAsync((ServiceRequest)null);

            Assert.ThrowsAsync<NotFoundException>(() => _service.GetRequestById(888));
        }
    }
}

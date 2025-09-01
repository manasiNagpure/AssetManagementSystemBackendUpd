using AssetManagementSystem.Exceptions;
using AssetManagementSystem.Interfaces;
using AssetManagementSystem.Models;
using AssetManagementSystem.Services;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AssetManagementSystem.Tests.Services
{
    [TestFixture]
    public class AuditRequestServiceTests
    {
        private Mock<IRepository<int, AuditRequest>> _repoMock;
        private AuditRequestService _service;

        [SetUp]
        public void Setup()
        {
            _repoMock = new Mock<IRepository<int, AuditRequest>>();
            _service = new AuditRequestService(_repoMock.Object);
        }

        //------------------------------------
        // ✅ CreateAuditRequest Tests
        //------------------------------------
        [Test]
        public async Task CreateAuditRequest_WhenNoDuplicate_ShouldAddRequest()
        {
            var request = new AuditRequest { AuditRequestId = 1, AssetId = 5, EmployeeId = 10 };

            _repoMock.Setup(r => r.GetAll()).ReturnsAsync(new List<AuditRequest>());
            _repoMock.Setup(r => r.Add(It.IsAny<AuditRequest>())).ReturnsAsync(request);

            var result = await _service.CreateAuditRequest(request);

            Assert.IsNotNull(result);
            Assert.AreEqual("Pending", result.Status);
            Assert.AreEqual(request, result);
            Assert.LessOrEqual((DateTime.UtcNow - result.AuditDate).TotalSeconds, 5); // AuditDate set close to now

            _repoMock.Verify(r => r.Add(request), Times.Once);
        }

        [Test]
        public void CreateAuditRequest_WhenDuplicatePendingExists_ShouldThrowDuplicateRequestException()
        {
            var request = new AuditRequest { AuditRequestId = 2, AssetId = 5, EmployeeId = 10, Status = "Pending" };
            var existing = new List<AuditRequest>
            {
                new AuditRequest { AuditRequestId = 99, AssetId = 5, EmployeeId = 10, Status = "Pending" }
            };

            _repoMock.Setup(r => r.GetAll()).ReturnsAsync(existing);

            Assert.ThrowsAsync<DuplicateRequestException>(() => _service.CreateAuditRequest(request));
            _repoMock.Verify(r => r.Add(It.IsAny<AuditRequest>()), Times.Never);
        }

        //------------------------------------
        // ✅ GetAuditRequests Tests (Paged)
        //------------------------------------
        [Test]
        public async Task GetAuditRequests_WhenDataExists_ShouldReturnPagedRequests()
        {
            var audits = new List<AuditRequest>
            {
                new AuditRequest { AuditRequestId = 1, AssetId = 5, EmployeeId = 10 },
                new AuditRequest { AuditRequestId = 2, AssetId = 6, EmployeeId = 11 }
            };

            _repoMock.Setup(r => r.GetPaged(1, 2)).ReturnsAsync(audits);

            var result = await _service.GetAuditRequests(1, 2);

            Assert.AreEqual(2, result.Count());
        }

        [Test]
        public void GetAuditRequests_WhenEmpty_ShouldThrowNoEntriesException()
        {
            _repoMock.Setup(r => r.GetPaged(1, 5)).ReturnsAsync(new List<AuditRequest>());

            Assert.ThrowsAsync<NoEntriesException>(() => _service.GetAuditRequests(1, 5));
        }

        //------------------------------------
        // ✅ GetAuditRequestById Tests
        //------------------------------------
        [Test]
        public async Task GetAuditRequestById_WhenFound_ShouldReturnAuditRequest()
        {
            var audit = new AuditRequest { AuditRequestId = 3, AssetId = 20, EmployeeId = 30 };

            _repoMock.Setup(r => r.GetById(3)).ReturnsAsync(audit);

            var result = await _service.GetAuditRequestById(3);

            Assert.IsNotNull(result);
            Assert.AreEqual(3, result.AuditRequestId);
        }

        [Test]
        public void GetAuditRequestById_WhenNotFound_ShouldThrowNotFoundException()
        {
            _repoMock.Setup(r => r.GetById(99)).ReturnsAsync((AuditRequest)null);

            Assert.ThrowsAsync<NotFoundException>(() => _service.GetAuditRequestById(99));
        }
    }
}

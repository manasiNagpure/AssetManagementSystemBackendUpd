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
    public class EmployeeServiceTests
    {
        private Mock<IRepository<int, Employee>> _repoMock;
        private EmployeeService _service;

        [SetUp]
        public void Setup()
        {
            _repoMock = new Mock<IRepository<int, Employee>>();
            _service = new EmployeeService(_repoMock.Object);
        }

        //------------------------------------
        // ✅ AddEmployee Tests
        //------------------------------------
        [Test]
        public async Task AddEmployee_ShouldReturnAddedEmployee()
        {
            var employee = new Employee { EmployeeId = 1, Name = "John Doe" };

            _repoMock.Setup(r => r.Add(employee)).ReturnsAsync(employee);

            var result = await _service.AddEmployee(employee);

            Assert.IsNotNull(result);
            Assert.AreEqual("John Doe", result.Name);
            _repoMock.Verify(r => r.Add(employee), Times.Once);
        }

        //------------------------------------
        // ✅ UpdateEmployee Tests
        //------------------------------------
        [Test]
        public async Task UpdateEmployee_ShouldReturnUpdatedEmployee()
        {
            var employee = new Employee { EmployeeId = 2, Name = "Alice" };

            _repoMock.Setup(r => r.Update(2, employee)).ReturnsAsync(employee);

            var result = await _service.UpdateEmployee(2, employee);

            Assert.IsNotNull(result);
            Assert.AreEqual("Alice", result.Name);
        }

        //------------------------------------
        // ✅ DeleteEmployee Tests
        //------------------------------------
        [Test]
        public async Task DeleteEmployee_WhenFound_ShouldReturnDeletedEmployee()
        {
            var employee = new Employee { EmployeeId = 3, Name = "Bob" };

            _repoMock.Setup(r => r.GetById(3)).ReturnsAsync(employee);
            _repoMock.Setup(r => r.Delete(3)).ReturnsAsync(employee);

            var result = await _service.DeleteEmployee(3);

            Assert.AreEqual("Bob", result.Name);
        }

        [Test]
        public void DeleteEmployee_WhenNotFound_ShouldThrowNotFoundException()
        {
            _repoMock.Setup(r => r.GetById(99)).ReturnsAsync((Employee)null);

            Assert.ThrowsAsync<NotFoundException>(() => _service.DeleteEmployee(99));
        }

        //------------------------------------
        // ✅ GetEmployees Tests (Paged)
        //------------------------------------
        [Test]
        public async Task GetEmployees_WhenDataExists_ShouldReturnEmployees()
        {
            var employees = new List<Employee>
            {
                new Employee { EmployeeId = 1, Name = "A" },
                new Employee { EmployeeId = 2, Name = "B" }
            };

            _repoMock.Setup(r => r.GetPaged(1, 2)).ReturnsAsync(employees);

            var result = await _service.GetEmployees(1, 2);

            Assert.AreEqual(2, result.Count());
            Assert.AreEqual("A", result.First().Name);
        }

        [Test]
        public void GetEmployees_WhenEmpty_ShouldThrowNoEntriesException()
        {
            _repoMock.Setup(r => r.GetPaged(1, 5)).ReturnsAsync(new List<Employee>());

            Assert.ThrowsAsync<NoEntriesException>(() => _service.GetEmployees(1, 5));
        }

        //------------------------------------
        // ✅ GetEmployeeById Tests
        //------------------------------------
        [Test]
        public async Task GetEmployeeById_WhenFound_ShouldReturnEmployee()
        {
            var employee = new Employee { EmployeeId = 4, Name = "Charlie" };

            _repoMock.Setup(r => r.GetById(4)).ReturnsAsync(employee);

            var result = await _service.GetEmployeeById(4);

            Assert.IsNotNull(result);
            Assert.AreEqual("Charlie", result.Name);
        }

        [Test]
        public void GetEmployeeById_WhenNotFound_ShouldThrowNotFoundException()
        {
            _repoMock.Setup(r => r.GetById(5)).ReturnsAsync((Employee)null);

            Assert.ThrowsAsync<NotFoundException>(() => _service.GetEmployeeById(5));
        }
    }
}

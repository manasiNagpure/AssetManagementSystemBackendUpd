using AssetManagementSystem.Interfaces;
using AssetManagementSystem.Models;
using AssetManagementSystem.Models.DTOs;
using AssetManagementSystem.Services;
using AutoMapper;
using Moq;
using NUnit.Framework;
using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace AssetManagementSystem.Tests.Services
{
    [TestFixture]
    public class AuthServiceTests
    {
        private Mock<IRepository<int, Employee>> _employeeRepoMock;
        private Mock<IRepository<string, User>> _userRepoMock;
        private Mock<IMapper> _mapperMock;
        private Mock<ITokenService> _tokenServiceMock;

        private AuthService _service;

        [SetUp]
        public void Setup()
        {
            _employeeRepoMock = new Mock<IRepository<int, Employee>>();
            _userRepoMock = new Mock<IRepository<string, User>>();
            _mapperMock = new Mock<IMapper>();
            _tokenServiceMock = new Mock<ITokenService>();

            _service = new AuthService(
                _employeeRepoMock.Object,
                _userRepoMock.Object,
                _mapperMock.Object,
                _tokenServiceMock.Object
            );
        }

        // ---------------- REGISTER TESTS ----------------

        [Test]
        public void Register_WhenUsernameExists_ShouldThrowException()
        {
            var req = new RegisterRequestDTO { Username = "john" };
            _userRepoMock.Setup(r => r.GetById("john")).ReturnsAsync(new User());

            var ex = Assert.ThrowsAsync<Exception>(async () => await _service.Register(req));
            Assert.AreEqual("Username already exists.", ex.Message);
        }

        [Test]
        public async Task Register_WhenValid_ShouldReturnDTO()
        {
            var req = new RegisterRequestDTO
            {
                Username = "john",
                Password = "123",
                Name = "John Doe",
                Role = "Employee",
                Gender = "Male",
                ContactNumber = "123456789",
                Address = "Somewhere"
            };

            _userRepoMock.Setup(r => r.GetById(req.Username)).ReturnsAsync((User)null);

            var emp = new Employee { EmployeeId = 1, Name = req.Name, Role = req.Role };
            _employeeRepoMock.Setup(r => r.Add(It.IsAny<Employee>())).ReturnsAsync(emp);

            _userRepoMock.Setup(r => r.Add(It.IsAny<User>())).ReturnsAsync(new User());

            var empDto = new EmployeeDTO { EmployeeId = 1, Name = req.Name };
            _mapperMock.Setup(m => m.Map<EmployeeDTO>(emp)).Returns(empDto);

            var result = await _service.Register(req);

            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.EmployeeId);
            _employeeRepoMock.Verify(r => r.Add(It.IsAny<Employee>()), Times.Once);
            _userRepoMock.Verify(r => r.Add(It.IsAny<User>()), Times.Once);
        }

        [Test]
        public void Register_WhenRepositoryFails_ShouldRethrowException()
        {
            var req = new RegisterRequestDTO { Username = "john" };
            _userRepoMock.Setup(r => r.GetById("john")).ThrowsAsync(new Exception("DB error"));

            var ex = Assert.ThrowsAsync<Exception>(async () => await _service.Register(req));
            Assert.AreEqual("DB error", ex.Message);
        }

        // ---------------- LOGIN TESTS ----------------

        [Test]
        public void Login_WhenUserNotFound_ShouldThrowException()
        {
            var req = new LoginRequestDTO { Username = "john", Password = "123" };
            _userRepoMock.Setup(r => r.GetById("john")).ReturnsAsync((User)null);

            var ex = Assert.ThrowsAsync<Exception>(async () => await _service.Login(req));
            Assert.AreEqual("Invalid username or password.", ex.Message);
        }

        [Test]
        public void Login_WhenPasswordIncorrect_ShouldThrowException()
        {
            var req = new LoginRequestDTO { Username = "john", Password = "wrong" };

            // prepare correct hash for "rightpass"
            var salt = new byte[128];
            using var hmacInit = new HMACSHA512();
            salt = hmacInit.Key;
            var correctHash = hmacInit.ComputeHash(Encoding.UTF8.GetBytes("rightpass"));

            var user = new User
            {
                Username = "john",
                PasswordSalt = salt,
                PasswordHash = correctHash,
                EmployeeId = 1,
                Role = "Employee"
            };
            _userRepoMock.Setup(r => r.GetById("john")).ReturnsAsync(user);

            var ex = Assert.ThrowsAsync<Exception>(async () => await _service.Login(req));
            Assert.AreEqual("Invalid username or password.", ex.Message);
        }

        [Test]
        public async Task Login_WhenValid_ShouldReturnToken()
        {
            var req = new LoginRequestDTO { Username = "john", Password = "123" };

            // Create salt/hash matching password "123"
            byte[] salt;
            byte[] hash;
            using (var hmac = new HMACSHA512())
            {
                salt = hmac.Key;
                hash = hmac.ComputeHash(Encoding.UTF8.GetBytes("123"));
            }

            var user = new User
            {
                Username = "john",
                PasswordSalt = salt,
                PasswordHash = hash,
                EmployeeId = 1,
                Role = "Employee"
            };

            var emp = new Employee { EmployeeId = 1, Name = "John Doe", Role = "Employee" };

            _userRepoMock.Setup(r => r.GetById("john")).ReturnsAsync(user);
            _employeeRepoMock.Setup(r => r.GetById(1)).ReturnsAsync(emp);

            var empDto = new EmployeeDTO { EmployeeId = 1, Username = "john", Name = "John Doe", Role = "Employee" };
            _mapperMock.Setup(m => m.Map<EmployeeDTO>(emp)).Returns(empDto);

            _tokenServiceMock.Setup(t => t.GenerateToken(empDto)).ReturnsAsync("fake-jwt-token");

            var token = await _service.Login(req);

            Assert.AreEqual("fake-jwt-token", token);
        }

        [Test]
        public void Login_WhenRepositoryFails_ShouldRethrowException()
        {
            var req = new LoginRequestDTO { Username = "john", Password = "123" };
            _userRepoMock.Setup(r => r.GetById("john")).ThrowsAsync(new Exception("DB error"));

            var ex = Assert.ThrowsAsync<Exception>(async () => await _service.Login(req));
            Assert.AreEqual("DB error", ex.Message);
        }
    }
}

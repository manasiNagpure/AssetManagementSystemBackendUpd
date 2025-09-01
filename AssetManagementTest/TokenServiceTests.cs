using AssetManagementSystem.Models.DTOs;
using AssetManagementSystem.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssetManagementSystem.Tests.Services
{
    [TestFixture]
    public class TokenServiceTests
    {
        private IConfiguration _configuration;

        [SetUp]
        public void Setup()
        {
            var jwtKey = Convert.ToBase64String(Encoding.UTF8.GetBytes("ThisIsASecretKeyForTesting123!"));
            var inMemorySettings = new Dictionary<string, string>
            {
                {"Jwt:Key", jwtKey}
            };
            _configuration = new ConfigurationBuilder()
                                .AddInMemoryCollection(inMemorySettings)
                                .Build();
        }

        //------------------------------------
        // ✅ Constructor Tests
        //------------------------------------
        [Test]
        public void Constructor_WhenKeyMissing_ShouldThrowArgumentNullException()
        {
            var badConfig = new ConfigurationBuilder().Build(); // No Jwt:Key

            Assert.Throws<ArgumentNullException>(() => new TokenService(badConfig));
        }

        //------------------------------------
        // ✅ GenerateToken Tests
        //------------------------------------
        [Test]
  
        public async Task GenerateToken_WhenUserIsValid_ShouldReturnValidJwt()
        {
            var service = new TokenService(_configuration);
            var user = new EmployeeDTO { Username = "alice", Role = "Admin" };

            var tokenString = await service.GenerateToken(user);
            Assert.IsNotNull(tokenString);
            Assert.IsNotEmpty(tokenString);

            var handler = new JwtSecurityTokenHandler();
            Assert.IsTrue(handler.CanReadToken(tokenString));

            var token = handler.ReadJwtToken(tokenString);

            // Debug: Print all claims
            foreach (var claim in token.Claims)
            {
                Console.WriteLine($"Type: {claim.Type}, Value: {claim.Value}");
            }

            // Actual claim types created with ClaimTypes.Name and ClaimTypes.Role
            var nameClaim = token.Claims.FirstOrDefault(c => c.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name");
            var roleClaim = token.Claims.FirstOrDefault(c => c.Type == "http://schemas.microsoft.com/ws/2008/06/identity/claims/role");

            Assert.AreEqual("alice", nameClaim?.Value);
            Assert.AreEqual("Admin", roleClaim?.Value);

            Assert.Greater(token.ValidTo, DateTime.UtcNow);
        }

    }
}

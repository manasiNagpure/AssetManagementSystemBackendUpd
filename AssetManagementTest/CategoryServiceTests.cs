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
    public class CategoryServiceTests
    {
        private Mock<IRepository<int, AssetCategory>> _repoMock;
        private CategoryService _service;

        [SetUp]
        public void Setup()
        {
            _repoMock = new Mock<IRepository<int, AssetCategory>>();
            _service = new CategoryService(_repoMock.Object);
        }

        //------------------------------------
        // ✅ GetCategories Tests
        //------------------------------------
        [Test]
        public async Task GetCategories_WhenDataExists_ShouldReturnCategories()
        {
            var categories = new List<AssetCategory>
            {
                new AssetCategory { AssetCategoryId = 1, CategoryName = "Hardware" },
                new AssetCategory { AssetCategoryId = 2, CategoryName = "Software" }
            };

            _repoMock.Setup(r => r.GetPaged(1, 2)).ReturnsAsync(categories);

            var result = await _service.GetCategories(1, 2);

            Assert.AreEqual(2, result.Count());
            Assert.AreEqual("Hardware", result.First().CategoryName);
        }

        [Test]
        public void GetCategories_WhenEmpty_ShouldThrowNoEntriesException()
        {
            _repoMock.Setup(r => r.GetPaged(1, 5)).ReturnsAsync(new List<AssetCategory>());

            Assert.ThrowsAsync<NoEntriesException>(() => _service.GetCategories(1, 5));
        }

        //------------------------------------
        // ✅ AddCategory Tests
        //------------------------------------
        [Test]
        public async Task AddCategory_WhenUnique_ShouldAddCategory()
        {
            var category = new AssetCategory { AssetCategoryId = 1, CategoryName = "Networking" };

            _repoMock.Setup(r => r.GetAll()).ReturnsAsync(new List<AssetCategory>());
            _repoMock.Setup(r => r.Add(category)).ReturnsAsync(category);

            var result = await _service.AddCategory(category);

            Assert.IsNotNull(result);
            Assert.AreEqual("Networking", result.CategoryName);
            _repoMock.Verify(r => r.Add(category), Times.Once);
        }

        [Test]
        public void AddCategory_WhenDuplicateName_ShouldThrowDuplicateRequestException()
        {
            var category = new AssetCategory { AssetCategoryId = 1, CategoryName = "Hardware" };
            var existing = new List<AssetCategory> { new AssetCategory { CategoryName = "Hardware" } };

            _repoMock.Setup(r => r.GetAll()).ReturnsAsync(existing);

            Assert.ThrowsAsync<DuplicateRequestException>(() => _service.AddCategory(category));
            _repoMock.Verify(r => r.Add(It.IsAny<AssetCategory>()), Times.Never);
        }

        //------------------------------------
        // ✅ UpdateCategory Tests
        //------------------------------------
        [Test]
        public async Task UpdateCategory_ShouldReturnUpdatedCategory()
        {
            var category = new AssetCategory { AssetCategoryId = 2, CategoryName = "Security" };

            _repoMock.Setup(r => r.Update(2, category)).ReturnsAsync(category);

            var result = await _service.UpdateCategory(2, category);

            Assert.AreEqual("Security", result.CategoryName);
        }

        //------------------------------------
        // ✅ DeleteCategory Tests
        //------------------------------------
        [Test]
        public async Task DeleteCategory_WhenFound_ShouldReturnDeletedCategory()
        {
            var category = new AssetCategory { AssetCategoryId = 3, CategoryName = "Storage" };

            _repoMock.Setup(r => r.GetById(3)).ReturnsAsync(category);
            _repoMock.Setup(r => r.Delete(3)).ReturnsAsync(category);

            var result = await _service.DeleteCategory(3);

            Assert.AreEqual("Storage", result.CategoryName);
        }

        [Test]
        public void DeleteCategory_WhenNotFound_ShouldThrowNotFoundException()
        {
            _repoMock.Setup(r => r.GetById(5)).ReturnsAsync((AssetCategory)null);

            Assert.ThrowsAsync<NotFoundException>(() => _service.DeleteCategory(5));
        }
    }
}

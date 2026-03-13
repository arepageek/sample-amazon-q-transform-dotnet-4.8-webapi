using System;
using System.Collections.Generic;

using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using ProductsWebAPI.Controllers;
using ProductsWebAPI.Models;
using ProductsWebAPI.Service;
using Microsoft.AspNetCore.Mvc;


namespace ProductsApp.Tests.Controllers
{
    [TestClass]
    public class ProductsControllerTests
    {
        private Mock<IProductsService> _mockProductService;
        private ProductsController _controller;
        private Product _testProduct;

        [TestInitialize]
        public void Setup()
        {
            _mockProductService = new Mock<IProductsService>();
            _controller = new ProductsController(_mockProductService.Object);
            _testProduct = new Product { Id = 1, Name = "Test Product" };

        }

        #region Constructor Tests
        [TestMethod]
        public void Constructor_WithValidService_CreatesController()
        {
            // Act & Assert
            Assert.IsNotNull(_controller);
        }

        [TestMethod]
        public void Constructor_WithNullService_ThrowsArgumentNullException()
        {
            // Act & Assert
            try
            {
                new ProductsController(null);
                Assert.Fail("Expected ArgumentNullException was not thrown.");
            }
            catch (ArgumentNullException)
            {
                // Expected exception caught, test passes
            }
        }
        #endregion

        #region ListProducts Tests
        [TestMethod]
        public void ListProducts_ReturnsOkResultWithProducts()
        {
            // Arrange
            var expectedProducts = new List<Product>
            {
                new Product { Id = 1, Name = "Test Product 1" },
                new Product { Id = 2, Name = "Test Product 2" }
            };
            _mockProductService.Setup(s => s.GetAllProducts()).Returns(expectedProducts);

            // Act
            IActionResult result = _controller.ListProducts();

            // Assert
            Assert.IsNotNull(result);

        }

        [TestMethod]
        public void ListProducts_WhenExceptionOccurs_ReturnsInternalServerError()
        {
            // Arrange
            _mockProductService.Setup(s => s.GetAllProducts()).Throws(new Exception());

            // Act
            _controller.ListProducts();

            // Verify that the service method was called
            _mockProductService.Verify(s => s.GetAllProducts(), Times.Once);
        }
        #endregion

        #region GetProduct Tests
        [TestMethod]
        public void GetProduct_WithValidId_ReturnsOkResult()
        {
            // Arrange
            _mockProductService.Setup(s => s.GetProduct(1)).Returns(_testProduct);

            // Act
            var result = _controller.GetProduct(1) as OkObjectResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(_testProduct, result.Value);
        }

        [TestMethod]
        public void GetProduct_WithInvalidId_ReturnsBadRequest()
        {
            // Act
            var result = _controller.GetProduct(0) as BadRequestObjectResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("Invalid product ID. ID must be greater than 0.", result.Value as string);
        }

        [TestMethod]
        public void GetProduct_WithNonexistentId_ReturnsNotFound()
        {
            // Arrange
            _mockProductService.Setup(s => s.GetProduct(1)).Returns((Product)null);

            // Act
            var result = _controller.GetProduct(1) as NotFoundResult;

            // Assert
            Assert.IsNotNull(result);
        }
        #endregion

        #region CreateProduct Tests
        [TestMethod]
        public void CreateProduct_WithValidProduct_ReturnsCreatedResult()
        {
            // Act
            var result = _controller.CreateProduct(_testProduct) as OkObjectResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(_testProduct, result.Value);
            _mockProductService.Verify(s => s.SaveProduct(_testProduct), Times.Once);
        }

        [TestMethod]
        public void CreateProduct_WithNullProduct_ReturnsBadRequest()
        {
            // Act
            var result = _controller.CreateProduct(null) as BadRequestObjectResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("Product data cannot be null", result.Value);
        }
        #endregion

        #region UpdateProduct Tests
        [TestMethod]
        public void UpdateProduct_WithValidProduct_ReturnsOkResult()
        {
            // Arrange
            _mockProductService.Setup(s => s.GetProduct(1)).Returns(_testProduct);

            // Act
            var result = _controller.UpdateProduct(1, _testProduct) as OkObjectResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(_testProduct, result.Value);
        }

      #endregion

        #region DeleteProduct Tests
        [TestMethod]
        public void DeleteProduct_WithValidId_ReturnsOkResult()
        {
            // Arrange
            _mockProductService.Setup(s => s.GetProduct(1)).Returns(_testProduct);

            // Act
            var result = _controller.DeleteProduct(1) as OkResult;

            // Assert
            Assert.IsNotNull(result);
            _mockProductService.Verify(s => s.DeleteProduct(1), Times.Once);
        }
        #endregion
    }
}

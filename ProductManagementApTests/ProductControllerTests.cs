using Microsoft.EntityFrameworkCore;
using ProductManagementApi.Data;
using ProductManagementApi.Data.Entitity;
using ProductManagementApi.Controllers;
using Microsoft.Extensions.Logging;
using AutoMapper;
using ProductManagementApi.Models;
using Moq;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace ProductManagementApTests
{
    [TestClass]
    public sealed class ProductControllerTests
    {        
        private ProductController _controller;
        private Mock<IProductRepository> _mockRepo;        
        private IMapper _mapper;

        [TestInitialize]
        public void SetUp()
        {
            _mockRepo = new Mock<IProductRepository>();

            var loggerFactory = LoggerFactory.Create(builder => {
                builder.AddFilter("LuckyPennySoftware.AutoMapper.License", LogLevel.None)
                    .AddConsole(); });
            
            var _logger = NullLogger<ProductController>.Instance;

            var mapperConfig = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<ProductModel, Product>().ReverseMap();                
            }, loggerFactory);
            _mapper = mapperConfig.CreateMapper();

            _controller = new ProductController(_mockRepo.Object, _logger, _mapper);
        }

        [TestMethod]
        public async  Task GetAllProducts_Return_OKResult_WithProductList()
        {
            //arrange
            var productList = new List<Product>() {
                new Product { Id =1, ProductName = "Jelly Beans", Price=10},
                new Product { Id =2, ProductName = "Choc Bar", Price=20},
            };
            _mockRepo.Setup(repo => repo.GetAllProductsAsync()).ReturnsAsync(productList);

            //act
            var result =  await _controller.GetProducts();
            //assert
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.AreEqual(200, okResult.StatusCode);            
        }

        [TestMethod]
        public async Task AddProduct_Return_CreateAtActionResult()
        {
            //arrange                        
            _mockRepo.Setup(repo => repo.AddProductAsync(It.IsAny<Product>())).ReturnsAsync(true);

            //act
            var result = await _controller.AddProduct(new ProductModel { ProductName = "Zappo", Price = 40 });

            //assert
            var createResult  = result as CreatedAtActionResult;

            Assert.IsNotNull(createResult);
            Assert.AreEqual(201, createResult.StatusCode);
        }

        [TestMethod]
        public async Task AddProduct_With_Price0_ReturnsBadRequest()
        {
            //arrange                        
            _controller.ModelState.AddModelError("Price", "Price must be greater than 0");

            //act
            var result = await _controller.AddProduct(new ProductModel { ProductName = "Zappo", Price = 0 });

            //assert
            var badRequestResult = result as BadRequestObjectResult;

            Assert.IsNotNull(badRequestResult);
            Assert.AreEqual(400, badRequestResult.StatusCode);
        }

        [TestMethod]
        public async Task UpdateProduct_With_InvalidProductId_ReturnsBadRequest()
        {
            //arrange                        
            _mockRepo.Setup(repo => repo.UpdateProductAsync(It.IsAny<Product>())).ReturnsAsync(false);

            //act
            var result = await _controller.UpdateProduct(new ProductModel { Id = 1, ProductName = "Zappo", Price = 0 });

            //assert
            var badRequestResult = result as BadRequestResult;

            Assert.IsNotNull(badRequestResult);
            Assert.AreEqual(400, badRequestResult.StatusCode);
        }

        [TestMethod]
        public async Task UpdateProduct_With_Valid_Data_Return_NoContent()
        {
            //arrange                        
            _mockRepo.Setup(repo => repo.UpdateProductAsync(It.IsAny<Product>())).ReturnsAsync(true);

            //act
            var result = await _controller.UpdateProduct(new ProductModel { Id = 1, ProductName = "Zappo", Price = 40 });

            //assert
            var noContentResult = result as NoContentResult;

            Assert.IsNotNull(noContentResult);
            Assert.AreEqual(204, noContentResult.StatusCode);
        }

        [TestMethod]
        public async Task DeleteProduct_With_Valid_Id_Return_NoContent()
        {
            //arrange                        
            _mockRepo.Setup(repo => repo.GetProductByIdAsync(4)).ReturnsAsync(new Product { Id=4});
            _mockRepo.Setup(repo => repo.DeleteProductAsync(It.IsAny<Product>())).ReturnsAsync(true);

            //act
            var result = await _controller.DeleteProduct(4);

            //assert
            var noContentResult = result as NoContentResult;

            Assert.IsNotNull(noContentResult);
            Assert.AreEqual(204, noContentResult.StatusCode);
        }

        [TestMethod]
        public async Task DeleteProduct_With_Invalid_Id_Return_BadRequest()
        {
            //arrange
            Product nullProduct = null;
            _mockRepo.Setup(repo => repo.GetProductByIdAsync(4)).ReturnsAsync(nullProduct);

            //act
            var result = await _controller.DeleteProduct(4);

            //assert
            var notFoundResult = result as NotFoundResult;

            Assert.IsNotNull(notFoundResult);
            Assert.AreEqual(404, notFoundResult.StatusCode);
        }
    }
}

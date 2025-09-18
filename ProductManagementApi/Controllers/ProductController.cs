using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using ProductManagementApi.Data;
using ProductManagementApi.Data.Entitity;
using ProductManagementApi.Models;

namespace ProductManagementApi.Controllers
{
    [ApiController]
    [Route("api/products")]
    public class ProductController : ControllerBase
    {
        private readonly IProductRepository _productRepository;
        private readonly ILogger<ProductController> _logger;
        private readonly IMapper _mapper;

        public ProductController(IProductRepository productRepository, ILogger<ProductController> logger, IMapper mapper)
        {
            _productRepository = productRepository;
            _logger = logger;
            _mapper = mapper;
        }
        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            try
            {
                var products = await _productRepository.GetAllProductsAsync();

                _mapper.Map<List<ProductModel>>(products);

                return Ok(products);                
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProductController.GetProducts : An error occured. {ex.Message}");
                return BadRequest(new { Description = ex.Message, Success = false });
            }
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetProduct(int id)
        {
            try
            {
                var product = await _productRepository.GetProductByIdAsync(id);

                if (product == null) // not found
                {
                    return NotFound();
                }
                return Ok(_mapper.Map<ProductModel>(product));
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProductController.GetProduct(id) : An error occured. {ex.Message}");
                return BadRequest(new { Description = ex.Message, Success = false });
            }
        }

        [HttpPost]        
        public async Task<IActionResult> AddProduct([FromBody] ProductModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(string.Join(",", ModelState.Select(x => x.Key + ":" + x.Value).ToArray()));
                }

                var product = _mapper.Map<Product>(model);

                var isSuccess = await _productRepository.AddProductAsync(product);

                return isSuccess ? CreatedAtAction(nameof(GetProduct),new { id = product.Id}, product) : BadRequest();
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProductController.AddProduct(id) : An error occured. {ex.Message}");
                return BadRequest(new { Description = ex.Message, Success = false });
            }
        }

        [HttpPut]
        public async Task<IActionResult> UpdateProduct([FromBody] ProductModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(string.Join(",", ModelState.Select(x => x.Key + ":" + x.Value).ToArray()));
                }

                var product = _mapper.Map<Product>(model);

                var isSuccess = await _productRepository.UpdateProductAsync(product);

                return isSuccess ? NoContent() : BadRequest ();
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProductController.UpdateProduct(id) : An error occured. {ex.Message}");
                return BadRequest(new { Description = ex.Message, Success = false });
            }
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            try
            {
                var product = await _productRepository.GetProductByIdAsync(id);

                if (product == null) return NotFound();

                var isSuccess = await _productRepository.DeleteProductAsync(product);

                return isSuccess ? NoContent() : BadRequest();
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProductController.DeleteProduct(id) : An error occured. {ex.Message}");
                return BadRequest(new { Description = ex.Message, Success = false });
            }
        }
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EcommerceAPI.Services;
using SharedDTOs;
using Microsoft.AspNetCore.SignalR;
using EcommerceAPI.Hubs;

namespace EcommerceAPI.Controllers
{
    [ApiController]
    // [Authorize]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/products")]
    public class ProductsController : ControllerBase
    {
        private readonly ProductService _productService;
        private readonly IHubContext<ProductHub> _hubContext;

        public ProductsController(ProductService productService, IHubContext<ProductHub> hubContext)
        {
            _productService = productService;
            _hubContext = hubContext;
        }

        // GET ALL PRODUCTS
        [HttpGet]
        public async Task<IEnumerable<ProductResponseDTO>> GetProducts()
        {
            var products = await _productService.GetProducts();
            return products.Select(p => new ProductResponseDTO
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price
                });
        }

        // GET PRODUCT BY ID
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductResponseDTO>> GetProduct(int id)
        {
            var product = await _productService.GetProducts(); // Fetches EVERYTHING 
            var result = product.FirstOrDefault(p => p.Id == id); // Filters in memory - not ideal for large datasets, Will chaange in the next version to query the database directly for the specific product

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        // CREATE PRODUCT
        [HttpPost]
        public async Task<ActionResult<ProductResponseDTO>> CreateProduct(CreateProductDTO product)
        {
            var result = await _productService.CreateProduct(product);
            await _hubContext.Clients.All.SendAsync("ProductChanged");
            return Ok(result);
        }

        // UPDATE PRODUCT
        [HttpPut("{id}")]
        public async Task<ActionResult<ProductResponseDTO>> UpdateProduct(int id, CreateProductDTO dto)
        {
            var updated = await _productService.UpdateProduct(id, dto);
            await _hubContext.Clients.All.SendAsync("ProductChanged");

            if (updated == null)
                return NotFound();

            return Ok(updated);
        }

        // DELETE PRODUCT
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteProduct(int id)
        {
            var deleted = await _productService.DeleteProduct(id);
            await _hubContext.Clients.All.SendAsync("ProductChanged");

            if (!deleted)
                return NotFound();

            return Ok();
        }
    }
}
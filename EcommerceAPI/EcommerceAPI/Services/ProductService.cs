using SharedDTOs;
using EcommerceAPI.Models;
using EcommerceAPI.Repositories;

namespace EcommerceAPI.Services
{
    public class ProductService
    {
        private readonly IProductRepository _repository;

        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<ProductResponseDTO> CreateProduct(CreateProductDTO dto)
        {
            var product = new Product
            {
                Name = dto.Name,
                Price = dto.Price,
                Stock = dto.Stock
            };

            var created = await _repository.AddProduct(product);

            return new ProductResponseDTO
            {
                Id = created.Id,
                Name = created.Name,
                Price = created.Price,
                Stock = created.Stock
            };
        }

        public async Task<IEnumerable<ProductResponseDTO>> GetProducts()
        {
            var products = await _repository.GetAllProducts();

            return products.Select(p => new ProductResponseDTO
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Stock = p.Stock
            });
        }

        public async Task<ProductResponseDTO?> GetProductById(int id)
        {
            var product = await _repository.GetProductById(id);

            if (product == null)
                return null;

            return new ProductResponseDTO
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                Stock = product.Stock
            };
        }

        public async Task<ProductResponseDTO?> UpdateProduct(int id, CreateProductDTO dto)
        {
            var product = await _repository.GetProductById(id);
            if (product == null) return null;

            product.Name = dto.Name;
            product.Price = dto.Price;
            product.Stock = dto.Stock;

            var updated = await _repository.UpdateProduct(product);

            return new ProductResponseDTO
            {
                Id = updated.Id,
                Name = updated.Name,
                Price = updated.Price,
                Stock = updated.Stock   
            };
        }

        public async Task<bool> DeleteProduct(int id)
        {
            var product = await _repository.GetProductById(id);
            if (product == null) return false;

            await _repository.DeleteProduct(id);
            return true;
        }
    }
}
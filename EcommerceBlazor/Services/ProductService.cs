using System.Net.Http.Json;
using SharedDTOs;

namespace MyBlazorUI.Services;


public class ProductService
{
    private readonly HttpClient _http;

    public ProductService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<ProductResponseDTO>> GetProducts()
    {
        return await _http.GetFromJsonAsync<List<ProductResponseDTO>>("https://localhost:54109/api/v1/products");
    }

    public async Task<ProductResponseDTO> CreateProduct(CreateProductDTO product)
    {
        var response = await _http.PostAsJsonAsync("https://localhost:54109/api/v1/products", product);
        return await response.Content.ReadFromJsonAsync<ProductResponseDTO>();
    }

    public async Task DeleteProduct(int id)
    {
        await _http.DeleteAsync($"https://localhost:54109/api/v1/products/{id}");
    }

    public async Task<ProductResponseDTO> UpdateProduct(int id, CreateProductDTO product)
    {
        var response = await _http.PutAsJsonAsync($"https://localhost:54109/api/v1/products/{id}", product);
        return await response.Content.ReadFromJsonAsync<ProductResponseDTO>();
    }
}
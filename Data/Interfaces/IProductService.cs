using DTOs;

namespace Interfaces
{
    public interface IProductService
    {
        Task<ProductresponseDto> GetProductByIdAsync(string id);
        Task<IEnumerable<ProductresponseDto>> ListAllAsync();
        Task<ProductresponseDto> CreateProductAsync(createProductDto productDto);
        Task UpdateProductAsync(string id, UpdateProductDto productDto);
        Task DeleteProductAsync(string id);
    }
}

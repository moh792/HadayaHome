using HadayaModels;
using Interfaces;
using Repository;
using DTOs;
using HadayaMapper;
namespace Services
{
    public class productService : IProductService
    {
        private readonly IWorkFlow _repo;

        public productService(IWorkFlow Repo)
        {
            _repo = Repo;
            
        }

        public async Task<ProductresponseDto> GetProductByIdAsync(string id)
        {
            var product = await _repo.product.GetByPublicIdAsync(p => p.ProductId == id);
            if (product == null)
            
                throw new InvalidOperationException("Product not found");
            
            else
            return ProductMapper.ToDto(product);
        }

        public async Task<IEnumerable<ProductresponseDto>> ListAllAsync()
        {
            var products = await _repo.product.ListAllAsync();
            return products.Select(ProductMapper.ToDto);
        }

        public async Task<ProductresponseDto> CreateProductAsync (createProductDto productDto)
        {
            var product = ProductMapper.ToModel(productDto);
            await _repo.product.AddAsync(product);
            await _repo.SavechangesAsync();
            return ProductMapper.ToDto(product);
        }

        public async Task UpdateProductAsync(string id, UpdateProductDto productDto)
        {
            var product =await _repo.product.GetByPublicIdAsync(p => p.ProductId == id);
            if (product == null)
            
                throw new InvalidOperationException("Product not found");
            else
            {
                ProductMapper.UpdateProduct( productDto, product);
                _repo.product.UpdateAsync(product);
            }
        }

        public async Task DeleteProductAsync(string id)
        {
            var product = await _repo.product.GetByPublicIdAsync(p => p.ProductId == id);
            if (product == null)
            
                throw new InvalidOperationException("Product not found");
            
            else{
                    _repo.product.DeleteAsync(product);
                    await _repo.SavechangesAsync();
            }
        }
    }
}
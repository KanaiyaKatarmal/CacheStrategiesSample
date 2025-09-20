using CacheStrategiesSample.Data;
using CacheStrategiesSample.Repository;
using Microsoft.Extensions.Caching.Hybrid;

namespace CacheStrategiesSample.Services
{
    public class ProductService : IProductService
    {
        private readonly IRepository<Product> _productRepository;
        private readonly HybridCache _cache;

        public ProductService(IRepository<Product> productRepository, HybridCache cache)
        {
            _productRepository = productRepository;
            _cache = cache;
        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            return await _productRepository.GetAllAsync();
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            // Use a unique cache key per product
            string cacheKey = $"Product_{id}";

            // Try to get from cache or create if not exists
            var product = await _cache.GetOrCreateAsync<Product?>(cacheKey, async _ =>
            {
               // Fetch from repository if not in cache
                return await _productRepository.GetByIdAsync(id);
            });

            return product;
        }

        public async Task<Product> CreateAsync(Product product)
        {
            return await _productRepository.AddAsync(product);
        }
    }
}

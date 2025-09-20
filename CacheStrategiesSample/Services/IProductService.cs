using CacheStrategiesSample.Data;
using System.Collections.Generic;
using System.Threading.Tasks;


namespace CacheStrategiesSample.Services
{
    public interface IProductService
	{
		Task<IEnumerable<Product>> GetAllAsync();
		Task<Product?> GetByIdAsync(int id);
		Task<Product> CreateAsync(Product product);
	}
}
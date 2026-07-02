using BackendProject.DataAccess.Abstract;
using BackendProject.DataAccess.Concrete.EntityFramework;
using BackendProject.Entities.Concrete;

namespace BackendProject.DataAccess.Concrete
{
    public class ProductRepository : RepositoryBase<Product, BackendContext>, IProductRepository
    {
        public ProductRepository(BackendContext context) : base(context)
        {
        }

        public async Task AddProductAsync(Product product)
        {
           await AddAsync(product);
        }

        public void DeleteProduct(Product product)
        {
            Delete(product);
        }

        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            return await GetAllAsync();
        }

        public async Task<Product?> GetProductByIdAsync(int id)
        {
            var products=await GetByFilterAsync(x=>x.Id.Equals(id));
            return products.SingleOrDefault();
        }

        public void UpdateProduct(Product product)
        {
           Update(product);
        }
    }
}
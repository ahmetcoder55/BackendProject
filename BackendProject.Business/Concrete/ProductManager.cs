using BackendProject.Business.Abstract;
using BackendProject.DataAccess.Abstract;
using BackendProject.Entities.Concrete;

namespace BackendProject.Business.Concrete
{
    public class ProductManager : IProductService
    {
        private readonly IRepositoryManager _manager;

        public ProductManager(IRepositoryManager manager)
        {
            _manager = manager;
        }

        public async Task<Product> CreateProductAsync(Product product)
        {
            if(product is null)
            {
                throw new Exception($"Product is null Id:{product.Id.ToString()}");
            }
            await _manager.Products.AddProductAsync(product);
            await _manager.SaveAsync();
            return product;
        }

        public async Task DeleteProductAsync(int id)
        {
           var product=await _manager.Products.GetProductByIdAsync(id);
           if(product is null)
            {
                throw new Exception($"product is not found! Name:{product.Name} is not found");
            }
            _manager.Products.DeleteProduct(product);
            await _manager.SaveAsync();
        }

        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            return await _manager.Products.GetAllProductsAsync();
        }

        public async Task<Product?> GetProductByIdAsync(int id)
        {
            return await _manager.Products.GetProductByIdAsync(id);
        }

        public async Task UpdateProductAsync(Product product)
        {
           if(product is null)
            {
                throw new Exception($"Product is not found! Id:{product.Id}");
            }
            _manager.Products.UpdateProduct(product);
            await _manager.SaveAsync();

        }
    }
}
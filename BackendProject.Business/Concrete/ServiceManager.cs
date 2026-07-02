using BackendProject.Business.Abstract;
using BackendProject.DataAccess.Abstract;

namespace BackendProject.Business.Concrete
{
    public class ServiceManager : IServiceManager
    {
         private readonly Lazy<IProductService> _productService;

        public ServiceManager(IRepositoryManager manager)
        {
        _productService=new Lazy<IProductService>(()=>new ProductManager(manager));        }

        public IProductService Products => _productService.Value;
    }
}
using BackendProject.DataAccess.Abstract;
using BackendProject.DataAccess.Concrete.EntityFramework;

namespace BackendProject.DataAccess.Concrete
{
    public class RepositoryManager : IRepositoryManager
    {
        private readonly BackendContext _context;

        private readonly Lazy<IProductRepository> _productRepository;

        public RepositoryManager(BackendContext context)
        {
            _context = context;
            _productRepository = new Lazy<IProductRepository>(() => new ProductRepository(_context));
        }

        public IProductRepository Products => _productRepository.Value;
        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
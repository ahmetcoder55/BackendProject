namespace BackendProject.DataAccess.Abstract
{
    public interface IRepositoryManager
    {
        IProductRepository Products {get;}
        Task SaveAsync();
    }
}
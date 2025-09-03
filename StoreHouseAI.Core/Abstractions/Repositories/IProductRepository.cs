// Repository/Interfaces/IProductRepository.cs
using StoreHouseAI.Core.Models;
using System.Linq.Expressions;

namespace StoreHouseAI.Core.Interfaces
{
    public interface IProductRepository
    {
        Task<Product?> GetByIdAsync(int id);
        Task<IEnumerable<Product>> GetAllAsync();
        Task<IEnumerable<Product>> FindAsync(Expression<Func<Product, bool>> predicate);
        Task<Product?> FirstOrDefaultAsync(Expression<Func<Product, bool>> predicate);
        Task AddAsync(Product entity);
        void Update(Product entity);
        void Delete(Product entity);
        Task<bool> ExistsAsync(int id);
        Task<int> CountAsync();
        Task<int> CountAsync(Expression<Func<Product, bool>> predicate);
    }
}

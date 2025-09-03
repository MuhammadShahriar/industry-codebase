
using Microsoft.EntityFrameworkCore;
using StoreHouseAI.Core.Interfaces;
using StoreHouseAI.Core.Models;
using System.Linq.Expressions;

namespace StoreHouseAI.Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        protected readonly DbContext _context;
        protected readonly DbSet<Product> _dbSet;

        public ProductRepository(DbContext context)
        {
            _context = context;
            _dbSet = _context.Set<Product>();
        }

        public virtual async Task AddAsync(Product entity) => await _dbSet.AddAsync(entity);

        public virtual async Task<IEnumerable<Product>> FindAsync(Expression<Func<Product, bool>> predicate)
            => await _dbSet.Where(predicate).ToListAsync();

        public virtual async Task<Product?> FirstOrDefaultAsync(Expression<Func<Product, bool>> predicate)
            => await _dbSet.FirstOrDefaultAsync(predicate);

        public virtual async Task<IEnumerable<Product>> GetAllAsync() => await _dbSet.ToListAsync();

        public virtual async Task<Product?> GetByIdAsync(int id) => await _dbSet.FindAsync(id);

        public virtual void Add(Product entity) => _dbSet.AddAsync(entity);

        public virtual void Update(Product entity) => _dbSet.Update(entity);

        public virtual void Delete(Product entity) => _dbSet.Remove(entity);

        public IQueryable<Product> Query() => _dbSet.AsQueryable();

        public virtual async Task<bool> ExistsAsync(int id)
            => await _dbSet.AnyAsync(e => EF.Property<int>(e, "Id") == id);

        public virtual async Task<int> CountAsync() => await _dbSet.CountAsync();

        public virtual async Task<int> CountAsync(Expression<Func<Product, bool>> predicate)
            => await _dbSet.CountAsync(predicate);
    }
}

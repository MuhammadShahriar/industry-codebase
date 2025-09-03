

using StoreHouseAI.Core.Interfaces;
using StoreHouseAI.Core.Models;
using StoreHouseAI.Infrastructure.Repositories;
using StoreHouseAI.Core.Interfaces;
using StoreHouseAI.Infrastructure.Data;

namespace StoreHouseAI.Infrastructure
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public IProductRepository Products { get; private set; }

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            Products = new ProductRepository(_context);
        }

        public async Task<int> Commit()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }

}

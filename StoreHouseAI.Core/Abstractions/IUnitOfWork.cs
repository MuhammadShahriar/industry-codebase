// Repository/Interfaces/IUnitOfWork.cs
using StoreHouseAI.Core.Models;
using StoreHouseAI.Core.Interfaces;

namespace StoreHouseAI.Core.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IProductRepository Products { get; }

        Task<int> Commit();
    }
}

using System.Dynamic;

namespace Repositories.Contracts
{
    public interface IRepositoryManager
    {
        IProductRepository Product { get;  }
        void Save();
    }
}
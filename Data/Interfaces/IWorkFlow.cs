using HadayaModels;

namespace Interfaces
{
    public interface IWorkFlow : IDisposable
    {
        IGenericRepository<Product> product {get;}
        IGenericRepository<Order> order {get;}
        IGenericRepository<CartItems> cartItem {get;}
        public Task SavechangesAsync();
    }
}
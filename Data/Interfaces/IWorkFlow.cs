using HadayaModels;

namespace Interfaces
{
    public interface IWorkFlow : IDisposable
    {
        IGenericRepository<Product> product { get; }
        IOrderRepository order { get; }
        ICartItemRepository CartItem { get; }
        Task SavechangesAsync();
    }
}
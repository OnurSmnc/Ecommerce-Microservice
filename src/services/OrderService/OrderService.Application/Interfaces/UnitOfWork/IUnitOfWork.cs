using OrderService.Application.Interfaces.Repositories;

namespace OrderService.Application.Interfaces.UnitOfWork
{
    public interface IUnitOfWork : IAsyncDisposable
    {
        IReadRepository<T> GetReadRepository<T>() where T : class, new()
        {
            return null!;
        }
        IWriteRepository<T> GetWriteRepository<T>() where T : class, new();

        Task<int> SaveChangesAsync();
        int Save();
    }
}

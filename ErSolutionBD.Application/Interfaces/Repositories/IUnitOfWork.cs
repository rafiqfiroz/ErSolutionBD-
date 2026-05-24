using ErSolutionBD.Application.Interfaces.Repositories;

namespace ErSolutionBD.Application.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        ICategoryRepository Categories { get; }
        IInstrumentRepository Instruments { get; }
        IProductRepository Products { get; }  // ADD THIS

        Task<int> CompleteAsync();
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    }
}
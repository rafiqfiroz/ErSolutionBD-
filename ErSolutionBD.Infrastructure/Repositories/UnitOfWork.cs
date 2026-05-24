using ErSolutionBD.Application.Interfaces;
using ErSolutionBD.Application.Interfaces.Repositories;
using ErSolutionBD.Infrastructure.Data;
using ErSolutionBD.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore.Storage;

namespace ErSolutionBD.Infrastructure
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        private IDbContextTransaction? _transaction;
        private ICategoryRepository? _categoryRepository;
        private IInstrumentRepository? _instrumentRepository;
        private IProductRepository? _productRepository;

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
        }

        public ICategoryRepository Categories =>
            _categoryRepository ??= new CategoryRepository(_context);

        public IInstrumentRepository Instruments =>
            _instrumentRepository ??= new InstrumentRepository(_context);

        public IProductRepository Products =>
            _productRepository ??= new ProductRepository(_context);

        public async Task<int> CompleteAsync() => await _context.SaveChangesAsync();

        public async Task BeginTransactionAsync()
        {
            _transaction = await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.CommitAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public async Task RollbackTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public void Dispose()
        {
            _transaction?.Dispose();
            _context.Dispose();
        }
    }
}
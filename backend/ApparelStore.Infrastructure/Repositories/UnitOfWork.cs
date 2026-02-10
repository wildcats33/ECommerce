using ApparelStore.Core.Interfaces;
using ApparelStore.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Storage;

namespace ApparelStore.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApparelStoreDbContext _context;
    private IDbContextTransaction? _transaction;
    private Dictionary<Type, object> _repositories;

    public IProductRepository Products { get; }
    public ICartRepository Carts { get; }
    public IOrderRepository Orders { get; }

    public UnitOfWork(ApparelStoreDbContext context)
    {
        _context = context;
        _repositories = new Dictionary<Type, object>();
        
        Products = new ProductRepository(_context);
        Carts = new CartRepository(_context);
        Orders = new OrderRepository(_context);
    }

    public IRepository<T> Repository<T>() where T : class
    {
        var type = typeof(T);
        if (!_repositories.ContainsKey(type))
        {
            _repositories[type] = new Repository<T>(_context);
        }
        return (IRepository<T>)_repositories[type];
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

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

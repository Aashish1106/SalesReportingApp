using Microsoft.EntityFrameworkCore.Storage;
using SalesReportingApp.Domain.Entities;
using SalesReportingApp.Domain.Interfaces;
using SalesReportingApp.Repository.Data;
using SalesReportingApp.Repository.Repositories;

namespace SalesReportingApp.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        private IDbContextTransaction _transaction;

        public IOrderRepository Orders { get; }
        public IProductRepository Products { get; }
        public IRepository<Customer> Customers { get; }
        public IRepository<User> Users { get; }

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
            Orders = new OrderRepository(context);
            Products = new ProductRepository(context);
            Customers = new Repository<Customer>(context);
            Users = new Repository<User>(context);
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
            try
            {
                await _context.SaveChangesAsync();
                if (_transaction != null)
                    await _transaction.CommitAsync();
            }
            catch
            {
                await RollbackTransactionAsync();
                throw;
            }
            finally
            {
                if (_transaction != null)
                {
                    await _transaction.DisposeAsync();
                    _transaction = null;
                }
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
            _context?.Dispose();
        }
    }
}
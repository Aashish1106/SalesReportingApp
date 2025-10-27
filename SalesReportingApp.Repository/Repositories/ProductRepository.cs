using Microsoft.EntityFrameworkCore;
using SalesReportingApp.Domain.Entities;
using SalesReportingApp.Domain.Interfaces;
using SalesReportingApp.Repository.Data;

namespace SalesReportingApp.Repository.Repositories
{
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        public ProductRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Product> GetByNameAsync(string productName)
        {
            return await _dbSet.FirstOrDefaultAsync(p => p.ProductName == productName);
        }
    }
}

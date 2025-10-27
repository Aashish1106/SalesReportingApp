using SalesReportingApp.Domain.Entities;

namespace SalesReportingApp.Domain.Interfaces
{
    public interface IProductRepository : IRepository<Product>
    {
        Task<Product> GetByNameAsync(string productName);
    }
}
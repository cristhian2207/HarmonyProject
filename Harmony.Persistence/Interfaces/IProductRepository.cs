using Harmony.Persistence.BaseRepository;
using Harmony.Persistence.Entity.Entities;
using Harmony.Persistence.ViewModels;

namespace Harmony.Persistence.Interfaces
{
    public interface IProductRepository : IBaseRepository<Product>
    {
        List<Product> GetWithFilter(FilterViewModel filter);
    }
}

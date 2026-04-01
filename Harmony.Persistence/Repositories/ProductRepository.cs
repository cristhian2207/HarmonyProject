using Harmony.Persistence.BaseRepository;
using Harmony.Persistence.Context;
using Harmony.Persistence.Entity.Entities;
using Harmony.Persistence.Interfaces;
using Harmony.Persistence.ViewModels;

namespace Harmony.Persistence.Repositories
{
    public class ProductRepository : BaseRepository<Product> , IProductRepository
    {
        private readonly HarmonyContext _context;
        public ProductRepository(HarmonyContext context) : base(context)
        {
            _context = context;
        }

        //GetWithFilter
        public List<Product> GetWithFilter(FilterViewModel filter)
        {
            var productlist = GetAll();

            var ListProductResult = productlist.Select(vm => new Product
            {
                Name = vm.Name,
                Description = vm.Description,
                Id = vm.Id,
                ImagePath = vm.ImagePath,
                Price = vm.Price,

            }).ToList();

            if (!string.IsNullOrEmpty(filter.ProductName))
            {
                ListProductResult = ListProductResult.Where(m => m.Name.Contains(filter.ProductName)).ToList();
            }
            return ListProductResult;
        }
    }
}

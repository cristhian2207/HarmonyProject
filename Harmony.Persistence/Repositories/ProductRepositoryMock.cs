using Harmony.Persistence.Entity.Entities;
using Harmony.Persistence.Interfaces;
using Harmony.Persistence.ViewModels;

namespace Harmony.Persistence.Repositories
{
    public class ProductRepositoryMock : IProductRepository
    {
        List<Product> products =
        [
            new Product() { Id = 1, Description = "Descripcion", Name = "Producto 1", Price = 1 },
            new Product() { Id = 2, Description = "Descripcion del segundo producto", Name = "Producto 2", Price = 2 },
            new Product() { Id = 3, Description = "Descripcion del tercer producto", Name = "Producto 3", Price = 3 },
            new Product() { Id = 4, Description = "Descripcion del cuarto producto", Name = "Producto 4", Price = 4 },
        ];

        public Product Add(Product entity)
        {
            products.Add(entity);
            return products.Last();
        }

        public List<Product> GetAll() => products;

        public List<Product> GetAllWithInclude(List<string> properties) => products.Where(_ => _.Description.Contains(properties.FirstOrDefault())).ToList();

        public Product GetById(int Id) => products.Find(_ => _.Id.Equals(Id));

        public List<Product> GetWithFilter(FilterViewModel filter)
        {
            throw new NotImplementedException();
        }

        public void Remove(Product entity) => products.Remove(entity);
        public void Update(Product entity, int Id) => products[Id] = entity; 
    }
}

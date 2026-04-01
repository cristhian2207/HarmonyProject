

using Harmony.Persistence.Entity.Common;

namespace Harmony.Persistence.Entity.Entities
{
    public class Product : BaseEntity
    {
        public string Name { get; set; }
        public string? Description { get; set; }
        public string ImagePath { get; set; }
        public double Price { get; set; }
    }
}

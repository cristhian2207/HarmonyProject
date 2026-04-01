using Harmony.Persistence.Entity.Entities;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace Harmony.Persistence.Context
{
    public class HarmonyContext : DbContext
    {
        public HarmonyContext(DbContextOptions<HarmonyContext> options) : base(options) { }

        public DbSet<Users> Users { get; set; }
        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            #region Creacion de tablas
            builder.Entity<Users>().ToTable("User");
            builder.Entity<Product>().ToTable("Products");

            #endregion

            #region Primary Keys
            builder.Entity<Users>().HasKey(u => u.Id);
            builder.Entity<Product>().HasKey(p => p.Id);

            #endregion
        }
    }
}

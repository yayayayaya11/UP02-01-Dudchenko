using System.Data.Entity;
using System.Data.Entity.Infrastructure;

namespace BuildStore.Models
{
    /// <summary>Контекст Database First для существующей базы SQL Server.</summary>
    public sealed class BuildStoreEntities : DbContext
    {
        static BuildStoreEntities()
        {
            Database.SetInitializer<BuildStoreEntities>(null);
        }

        public BuildStoreEntities() : base("name=BuildStoreEntities")
        {
            Configuration.LazyLoadingEnabled = false;
            Configuration.ProxyCreationEnabled = false;
        }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            throw new UnintentionalCodeFirstException();
        }

        public DbSet<Role> Roles { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Manufacturer> Manufacturers { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Unit> Units { get; set; }
        public DbSet<OrderStatus> OrderStatuses { get; set; }
        public DbSet<PickupPoint> PickupPoints { get; set; }
        public DbSet<UserRow> Users { get; set; }
        public DbSet<ProductRow> Products { get; set; }
        public DbSet<OrderRow> Orders { get; set; }
        public DbSet<OrderItemRow> OrderItems { get; set; }
    }
}

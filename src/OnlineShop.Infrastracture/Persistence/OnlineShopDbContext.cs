using OnlineShop.Domain.Entities.product;
using OnlineShop.Domain.Entities.category;
using OnlineShop.Domain.Entities.brand;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Domain.Entities.specification;
using OnlineShop.Domain.Common;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Infrastracture.Persistence.Configurations.BrandC;
using OnlineShop.Infrastracture.Persistence.Configurations.CategoryC;
using OnlineShop.Infrastracture.Persistence.Configurations.ProductC;
using OnlineShop.Infrastracture.Persistence.Configurations.SpecificationC;
using OnlineShop.Domain.Common.Auditable;


namespace OnlineShop.Infrastracture.Persistence
{
    public class OnlineShopDbContext : DbContext, IApplicationDbContext
    {
        public OnlineShopDbContext(DbContextOptions<OnlineShopDbContext> options)
        : base(options)
        {
        }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }
        public DbSet<ProductVariant> ProductVariants { get; set; }
        public DbSet<ProductCategory> ProductCategories { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Specification> Specifications { get; set; }
        public DbSet<SpecificationOption> SpecificationOptions { get; set; }
        public DbSet<VariantSpecificationValue> VariantSpecificationValues { get; set; }
        public DbSet<Brand> Brands { get; set; }

        public override int SaveChanges()
        {
            return SaveChanges(true);
        }

        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            UpdateAuditFields();

            return base.SaveChanges(acceptAllChangesOnSuccess);
        }

        public override Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default)
        {
            return SaveChangesAsync(true, cancellationToken);
        }

        public override Task<int> SaveChangesAsync(
            bool acceptAllChangesOnSuccess,
            CancellationToken cancellationToken = default)
        {
            UpdateAuditFields();

            return base.SaveChangesAsync(
                acceptAllChangesOnSuccess,
                cancellationToken);
        }
        private void UpdateAuditFields()
        {
            var entries = ChangeTracker.Entries()
                .Where(entry =>
                    entry.State == EntityState.Added ||
                    entry.State == EntityState.Modified ||
                    entry.State == EntityState.Deleted);

            foreach (var entry in entries)
            {
                if (entry.State == EntityState.Deleted &&
                    entry.Entity is ISoftDeletable softDeletable)
                {
                    entry.State = EntityState.Modified;

                    softDeletable.IsDeleted = true;
                    softDeletable.DeletedOn = DateTime.UtcNow;
                }

                if (entry.Entity is IHaveCreator creator &&
                    entry.State == EntityState.Added)
                {
                    if (creator.CreatedOn == default)
                    {
                        creator.CreatedOn = DateTime.UtcNow;
                    }
                }

                if (entry.Entity is IHaveAudit audit &&
                    entry.State == EntityState.Modified)
                {
                    entry.Property(nameof(IHaveCreator.CreatedOn)).IsModified = false;

                    audit.LastModifiedOn = DateTime.UtcNow;
                }
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new ProductConfiguration());
            modelBuilder.ApplyConfiguration(new ProductCategoryConfiguration());
            modelBuilder.ApplyConfiguration(new ProductImageConfiguration());
            modelBuilder.ApplyConfiguration(new ProductVariantConfiguration());
            modelBuilder.ApplyConfiguration(new BrandConfiguration());
            modelBuilder.ApplyConfiguration(new CategoryConfiguration());
            modelBuilder.ApplyConfiguration(new SpecificationConfiguration());
            modelBuilder.ApplyConfiguration(new SpecificationOptionConfiguration());
            modelBuilder.ApplyConfiguration(new VariantSpecificationValueConfiguration());

        }
    }
}
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineShop.Domain.Entities.product;

namespace OnlineShop.Infrastracture.Persistence.Configurations.ProductC;

public class ProductVariantConfiguration : IEntityTypeConfiguration<ProductVariant>
{
    public void Configure(EntityTypeBuilder<ProductVariant> builder)
    {
        builder.ToTable("ProductVariants");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(200);
        builder.Property(x => x.SKU)
            .IsRequired()
            .HasMaxLength(100);
        builder.Property(x => x.Price)
            .HasPrecision(18, 2);
        builder.Property(x => x.PurchasePrice)
            .HasPrecision(18, 2);
        builder.HasOne(x => x.Product)
            .WithMany(x => x.Variants)
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(x => x.Images)
            .WithOne(x => x.ProductVariant)
            .HasForeignKey(x => x.ProductVariantId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(x => x.SpecificationValues)
            .WithOne(x => x.ProductVariant)
            .HasForeignKey(x => x.ProductVariantId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasQueryFilter(x => !x.IsDeleted);
        builder.HasIndex(x => x.SKU)
            .IsUnique();
        builder.HasIndex(x => x.ProductId);
    }
}
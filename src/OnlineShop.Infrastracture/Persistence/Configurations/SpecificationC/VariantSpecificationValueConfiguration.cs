
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineShop.Domain.Entities.specification;

namespace OnlineShop.Infrastracture.Persistence.Configurations.SpecificationC;

public class VariantSpecificationValueConfiguration
    : IEntityTypeConfiguration<VariantSpecificationValue>
{
    public void Configure(EntityTypeBuilder<VariantSpecificationValue> builder)
    {
        builder.ToTable("VariantSpecificationValues");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Value)
            .HasMaxLength(1000);

        builder.HasOne(x => x.ProductVariant)
            .WithMany(x => x.SpecificationValues)
            .HasForeignKey(x => x.ProductVariantId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Specification)
            .WithMany()
            .HasForeignKey(x => x.SpecificationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.SpecificationOption)
            .WithMany()
            .HasForeignKey(x => x.SpecificationOptionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(x => !x.IsDeleted);

        builder.HasIndex(x => x.ProductVariantId);

        builder.HasIndex(x => x.SpecificationId);
    }
}

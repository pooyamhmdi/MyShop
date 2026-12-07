
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineShop.Domain.Entities.specification;

namespace OnlineShop.Infrastracture.Persistence.Configurations.SpecificationC;

public class SpecificationOptionConfiguration
    : IEntityTypeConfiguration<SpecificationOption>
{
    public void Configure(EntityTypeBuilder<SpecificationOption> builder)
    {
        builder.ToTable("SpecificationOptions");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Value)
            .IsRequired()
            .HasMaxLength(200);

        builder.HasOne(x => x.Specification)
            .WithMany(x => x.Options)
            .HasForeignKey(x => x.SpecificationId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasQueryFilter(x => !x.IsDeleted);

        builder.HasIndex(x => x.SpecificationId);
    }
}

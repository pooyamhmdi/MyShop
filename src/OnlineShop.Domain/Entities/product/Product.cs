using OnlineShop.Domain.Common;
using OnlineShop.Domain.Common.Auditable;
using OnlineShop.Domain.Entities.brand;

namespace OnlineShop.Domain.Entities.product
{
    public class Product : BaseEntity, IHaveAudit, ISoftDeletable
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public Brand Brand { get; set; } = null!;
        public long BrandId { get; set; }
        public ICollection<ProductCategory> Categories { get; set; }
        = new List<ProductCategory>();
        public ICollection<ProductImage> Images { get; set; }
        = new List<ProductImage>();
        public ICollection<ProductVariant> Variants { get; set; }
        = new List<ProductVariant>();
        public DateTime CreatedOn { get; set; }
        public int? CreatorId { get; set; }

        public DateTime? LastModifiedOn { get; set; }
        public int? LastModifiedById { get; set; }

        public bool IsDeleted { get; set; }
        public DateTime? DeletedOn { get; set; }
    }
}
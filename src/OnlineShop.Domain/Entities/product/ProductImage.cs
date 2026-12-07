using OnlineShop.Domain.Common;
using OnlineShop.Domain.Common.Auditable;

namespace OnlineShop.Domain.Entities.product
{
    public class ProductImage : BaseEntity, IHaveAudit, ISoftDeletable
    {
        public string ImageUrl { get; set; } = string.Empty;

        public bool IsMain { get; set; }

        public int DisplayOrder { get; set; }

        public Product? Product { get; set; }

        public long? ProductId { get; set; }

        public ProductVariant? ProductVariant { get; set; }

        public long? ProductVariantId { get; set; }
        public DateTime CreatedOn { get; set; }
        public int? CreatorId { get; set; }

        public DateTime? LastModifiedOn { get; set; }
        public int? LastModifiedById { get; set; }

        public bool IsDeleted { get; set; }
        public DateTime? DeletedOn { get; set; }
    }
}

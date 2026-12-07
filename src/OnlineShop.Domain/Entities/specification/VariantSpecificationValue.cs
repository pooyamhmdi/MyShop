using OnlineShop.Domain.Common;
using OnlineShop.Domain.Common.Auditable;
using OnlineShop.Domain.Entities.product;

namespace OnlineShop.Domain.Entities.specification
{
    public class VariantSpecificationValue : BaseEntity, IHaveAudit, ISoftDeletable
    {
        public ProductVariant ProductVariant { get; set; } = null!;
        public long ProductVariantId { get; set; }

        public Specification Specification { get; set; } = null!;
        public long SpecificationId { get; set; }

        public SpecificationOption? SpecificationOption { get; set; }
        public long? SpecificationOptionId { get; set; }

        public string? Value { get; set; }
        public DateTime CreatedOn { get; set; }
        public int? CreatorId { get; set; }

        public DateTime? LastModifiedOn { get; set; }
        public int? LastModifiedById { get; set; }

        public bool IsDeleted { get; set; }
        public DateTime? DeletedOn { get; set; }
    }
}

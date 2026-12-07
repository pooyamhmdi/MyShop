using OnlineShop.Domain.Common;
using OnlineShop.Domain.Common.Auditable;

namespace OnlineShop.Domain.Entities.specification
{
    public class SpecificationOption : BaseEntity, IHaveAudit, ISoftDeletable
    {
        public string Value { get; set; } = string.Empty;

        public Specification Specification { get; set; } = null!;
        public long SpecificationId { get; set; }
        public DateTime CreatedOn { get; set; }
        public int? CreatorId { get; set; }

        public DateTime? LastModifiedOn { get; set; }
        public int? LastModifiedById { get; set; }

        public bool IsDeleted { get; set; }
        public DateTime? DeletedOn { get; set; }
    }
}

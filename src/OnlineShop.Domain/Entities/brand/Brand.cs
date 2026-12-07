using OnlineShop.Domain.Common;
using OnlineShop.Domain.Common.Auditable;
using OnlineShop.Domain.Entities.product;

namespace OnlineShop.Domain.Entities.brand
{
    public class Brand : BaseEntity, IHaveAudit, ISoftDeletable
    {
        public string Name { get; set; } = string.Empty;
        public ICollection<Product> Products { get; set; }
        = new List<Product>();
        public DateTime CreatedOn { get; set; }
        public int? CreatorId { get; set; }

        public DateTime? LastModifiedOn { get; set; }
        public int? LastModifiedById { get; set; }

        public bool IsDeleted { get; set; }
        public DateTime? DeletedOn { get; set; }
    }
}

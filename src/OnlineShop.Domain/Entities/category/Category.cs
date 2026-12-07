using OnlineShop.Domain.Common;
using OnlineShop.Domain.Common.Auditable;
using OnlineShop.Domain.Entities.product;

namespace OnlineShop.Domain.Entities.category
{
    public class Category : BaseEntity, IHaveAudit, ISoftDeletable
    {
        public string Name { get; set; } = string.Empty;
        public Category? ParentCategory { get; set; }
        public long? ParentCategoryId { get; set; }
        public ICollection<Category> SubCategories { get; set; }
        = new List<Category>();
        public ICollection<ProductCategory> Products { get; set; }
        = new List<ProductCategory>();
        public DateTime CreatedOn { get; set; }
        public int? CreatorId { get; set; }

        public DateTime? LastModifiedOn { get; set; }
        public int? LastModifiedById { get; set; }

        public bool IsDeleted { get; set; }
        public DateTime? DeletedOn { get; set; }

    }
}
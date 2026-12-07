namespace OnlineShop.Domain.Common.Auditable;

public interface IHaveCreator
{
    DateTime CreatedOn { get; set; }
    int? CreatorId { get; set; }
}
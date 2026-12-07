namespace OnlineShop.Domain.Common.Auditable;

public interface IHaveAudit : IHaveCreator
{
    DateTime? LastModifiedOn { get; set; }
    int? LastModifiedById { get; set; }
}

namespace OnlineShop.Api.Controllers.Requests.Managements.ProductVariants
{
  public class SpecificationValueRequest
  {
    public long SpecificationId { get; set; }
    public long? SpecificationOptionId { get; set; }
    public string? Value { get; set; }
  }
}
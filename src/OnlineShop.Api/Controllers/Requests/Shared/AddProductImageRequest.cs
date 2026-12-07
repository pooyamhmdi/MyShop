using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace  OnlineShop.Api.Controllers.Requests.Shared;

public class AddProductImageRequest
{
    [Required]
    public IFormFile File { get; set; } = null!;

    public bool IsMain { get; set; }

    public int DisplayOrder { get; set; }
}

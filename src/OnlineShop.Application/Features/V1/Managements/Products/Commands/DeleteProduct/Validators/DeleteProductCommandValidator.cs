using FluentValidation;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;

namespace OnlineShop.Application.Features.V1.Managements.Products.Commands.DeleteProduct.Validators
{
    public class DeleteProductCommandValidator : AbstractValidator<DeleteProductCommand>
    {
        private readonly IApplicationDbContext _context;
        public DeleteProductCommandValidator(IApplicationDbContext context)
        {
            _context = context;
            RuleFor(x => x.ProductId)
                .Cascade(CascadeMode.Stop)
                .GreaterThan(0)
                .MustAsync(ProductExists)
                .WithMessage("Product not found.");
        }

        private async Task<bool> ProductExists(long productId, CancellationToken cancellationToken)
        {
            return await _context.Products
                .AnyAsync(p => p.Id == productId, cancellationToken);
        }
    }
}
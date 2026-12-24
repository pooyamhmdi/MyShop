using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;

namespace OnlineShop.Application.Features.V1.Managements.ProductVariants.Commands.DeleteProductVariant
{
    public class DeleteProductVariantCommandHandler : IRequestHandler<DeleteProductVariantCommand, bool>
    {
        private readonly IApplicationDbContext _context;
        public DeleteProductVariantCommandHandler(IApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<bool> Handle(DeleteProductVariantCommand request, CancellationToken cancellationToken)
        {
            var variant = await _context.ProductVariants.SingleOrDefaultAsync(p => p.Id == request.variantId, cancellationToken);
            if (variant is null)
                throw new KeyNotFoundException("variant was not found");
            variant.IsDeleted = true;
            variant.DeletedOn = DateTime.UtcNow;
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
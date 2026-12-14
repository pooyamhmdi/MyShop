using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;

namespace OnlineShop.Application.Features.V1.Managements.ProductImages.Commands.SetMainProductImage;

public class SetMainProductImageCommandHandler
    : IRequestHandler<SetMainProductImageCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public SetMainProductImageCommandHandler(
        IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(
        SetMainProductImageCommand request,
        CancellationToken cancellationToken)
    {
        var selectedImage = await _context.ProductImages
            .SingleOrDefaultAsync(
                image => image.Id == request.ImageId
                    && image.ProductId == request.ProductId,
                cancellationToken);

        if (selectedImage is null)
            return false;

        var currentMainImage = await _context.ProductImages
            .SingleOrDefaultAsync(
                image => image.ProductId == request.ProductId
                    && image.IsMain,
                cancellationToken);

        if (currentMainImage is not null)
            currentMainImage.IsMain = false;

        selectedImage.IsMain = true;

        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}

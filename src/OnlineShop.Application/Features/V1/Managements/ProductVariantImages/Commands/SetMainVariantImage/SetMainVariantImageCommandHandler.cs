
using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;

namespace OnlineShop.Application.Features.V1.Managements.ProductVariantImages.Commands.SetMainVariantImage;

public class SetMainVariantImageCommandHandler
    : IRequestHandler<SetMainVariantImageCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public SetMainVariantImageCommandHandler(
        IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(
        SetMainVariantImageCommand request,
        CancellationToken cancellationToken)
    {
        var images = await _context.ProductImages
            .Where(image => image.ProductVariantId == request.VariantId)
            .ToListAsync(cancellationToken);

        var selectedImage = images
            .FirstOrDefault(image => image.Id == request.ImageId);

        if (selectedImage is null)
            return false;

        foreach (var image in images)
        {
            image.IsMain = image.Id == request.ImageId;
        }

        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}

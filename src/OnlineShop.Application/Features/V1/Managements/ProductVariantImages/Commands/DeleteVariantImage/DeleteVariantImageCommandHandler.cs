
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OnlineShop.Application.Common.Interfaces;

namespace OnlineShop.Application.Features.V1.Managements.ProductVariantImages.Commands.DeleteVariantImage;

public class DeleteVariantImageCommandHandler
    : IRequestHandler<DeleteVariantImageCommand, bool>
{
    private readonly IApplicationDbContext _context;
    private readonly IImageStorage _imageStorage;
    private readonly ILogger<DeleteVariantImageCommandHandler> _logger;

    public DeleteVariantImageCommandHandler(
        IApplicationDbContext context,
        IImageStorage imageStorage,
        ILogger<DeleteVariantImageCommandHandler> logger)
    {
        _context = context;
        _imageStorage = imageStorage;
        _logger = logger;
    }

    public async Task<bool> Handle(
        DeleteVariantImageCommand request,
        CancellationToken cancellationToken)
    {
        var images = await _context.ProductImages
            .Where(image => image.ProductVariantId == request.VariantId)
            .OrderBy(image => image.DisplayOrder)
            .ToListAsync(cancellationToken);

        var imageToDelete = images
            .FirstOrDefault(image => image.Id == request.ImageId);

        if (imageToDelete is null)
            return false;

        var imageUrl = imageToDelete.ImageUrl;
        var wasMain = imageToDelete.IsMain;

        images.Remove(imageToDelete);

        if (wasMain && images.Count > 0)
            images[0].IsMain = true;

        for (var i = 0; i < images.Count; i++)
        {
            images[i].DisplayOrder = i;
        }

        _context.ProductImages.Remove(imageToDelete);

        await _context.SaveChangesAsync(cancellationToken);

        try
        {
            await _imageStorage.DeleteAsync(imageUrl, cancellationToken);
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "Failed to delete variant image file {ImageUrl} after database deletion.",
                imageUrl);
        }

        return true;
    }
}

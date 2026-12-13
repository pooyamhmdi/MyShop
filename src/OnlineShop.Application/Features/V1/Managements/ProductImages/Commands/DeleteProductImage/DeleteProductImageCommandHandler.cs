using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OnlineShop.Application.Common.Interfaces;

namespace OnlineShop.Application.Features.V1.Managements.ProductImages.Commands.DeleteProductImage;

public class DeleteProductImageCommandHandler
    : IRequestHandler<DeleteProductImageCommand, bool>
{
    private readonly IApplicationDbContext _context;
    private readonly IImageStorage _imageStorage;
    private readonly ILogger<DeleteProductImageCommandHandler> _logger;

    public DeleteProductImageCommandHandler(
        IApplicationDbContext context,
        IImageStorage imageStorage,
        ILogger<DeleteProductImageCommandHandler> logger)
    {
        _context = context;
        _imageStorage = imageStorage;
        _logger = logger;
    }

    public async Task<bool> Handle(DeleteProductImageCommand request, CancellationToken cancellationToken)
    {
        var image = await _context.ProductImages
            .SingleOrDefaultAsync(i => i.ProductId == request.ProductId && i.Id == request.ImageId, cancellationToken);
        if (image is null)
            return false;

        var imageUrl = image.ImageUrl;
        var wasMain = image.IsMain;

        var productImages = await _context.ProductImages
            .Where(i => i.ProductId == request.ProductId && i.Id != request.ImageId)
            .OrderBy(i => i.DisplayOrder)
            .ToListAsync(cancellationToken);

        if (wasMain && productImages.Count > 0)
        {
            productImages[0].IsMain = true;
        }
        for (int i = 0; i < productImages.Count; i++)
        {
            productImages[i].DisplayOrder = i;
        }
        _context.ProductImages.Remove(image);
        await _context.SaveChangesAsync(cancellationToken);
        try
        {
            await _imageStorage.DeleteAsync(imageUrl, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to delete physical image file for ImageId: {ImageId}",
                request.ImageId);
        }
        return true;
    }
}
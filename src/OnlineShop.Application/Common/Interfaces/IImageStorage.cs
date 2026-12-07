namespace OnlineShop.Application.Common.Interfaces;

public interface IImageStorage
{
    Task<string> SaveAsync(
        Stream content,
        string fileName,
        string contentType,
        CancellationToken cancellationToken);

    Task DeleteAsync(
        string imageUrl,
        CancellationToken cancellationToken);
}
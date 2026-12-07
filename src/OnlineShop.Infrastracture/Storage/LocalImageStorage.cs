using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OnlineShop.Application.Common.Interfaces;

namespace OnlineShop.Infrastracture.Storage;

public class LocalImageStorage : IImageStorage
{
    private readonly IHostEnvironment _environment;
    private readonly ILogger<LocalImageStorage> _logger;

    private const string ImageDirectory = "uploads/images";
    private const string PublicPathPrefix = "/uploads/images/";

    private const long MaxImageSizeBytes = 5L * 1024 * 1024;
    private const int HeaderLength = 12;
    private const int BufferSize = 81920;

    private static readonly Dictionary<string, string> AllowedExtensions = new()
    {
        { ".jpg", "image/jpeg" },
        { ".jpeg", "image/jpeg" },
        { ".png", "image/png" },
        { ".webp", "image/webp" }
    };

    private static readonly byte[] PngSignature =
    {
        0x89, 0x50, 0x4E, 0x47,
        0x0D, 0x0A, 0x1A, 0x0A
    };

    public LocalImageStorage(
        IHostEnvironment environment,
        ILogger<LocalImageStorage> logger)
    {
        _environment = environment;
        _logger = logger;
    }

    public async Task<string> SaveAsync(
        Stream content,
        string fileName,
        string contentType,
        CancellationToken cancellationToken)
    {
        if (content is null || !content.CanRead)
        {
            throw new ArgumentException("Image content is not readable.");
        }

        if (string.IsNullOrWhiteSpace(fileName))
        {
            throw new ArgumentException("File name is required.");
        }

        if (string.IsNullOrWhiteSpace(contentType))
        {
            throw new ArgumentException("Content type is required.");
        }

        var extension = Path.GetExtension(fileName).ToLowerInvariant();

        if (!AllowedExtensions.TryGetValue(
                extension,
                out var expectedContentType) ||
            !string.Equals(
                contentType,
                expectedContentType,
                StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidDataException("Unsupported image format.");
        }

        // Read the first 12 bytes of the file.

        var header = new byte[HeaderLength];
        var bytesRead = 0;

        while (bytesRead < header.Length)
        {
            var read = await content.ReadAsync(
                header.AsMemory(bytesRead),
                cancellationToken);

            if (read == 0)
                break;

            bytesRead += read;
        }

        // Validate the actual file signature.

        if (!HasValidImageSignature(header, bytesRead, extension))
        {
            throw new InvalidDataException(
                "Image content does not match its declared format.");
        }

        var directoryPath = Path.Combine(
            _environment.ContentRootPath,
            "wwwroot",
            ImageDirectory);

        Directory.CreateDirectory(directoryPath);

        var storedFileName = $"{Guid.NewGuid():N}{extension}";

        var filePath = Path.Combine(directoryPath, storedFileName);

        try
        {
            await using (var fileStream = new FileStream(
                filePath,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None,
                bufferSize: BufferSize,
                useAsync: true))
            {
                // Write the header that was already read.

                await fileStream.WriteAsync(
                    header.AsMemory(0, bytesRead),
                    cancellationToken);

                // Copy the remaining content with a size limit.

                await CopyRemainingContentAsync(
                    content,
                    fileStream,
                    bytesRead,
                    cancellationToken);
            }

            return $"{PublicPathPrefix}{storedFileName}";
        }
        catch
        {
            // Remove partially uploaded files.

            try
            {
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
            }
            catch (Exception cleanupException)
            {
                _logger.LogError(
                    cleanupException,
                    "Failed to delete partially uploaded image {FilePath}.",
                    filePath);
            }

            throw;
        }
    }

    private static bool HasValidImageSignature(
        byte[] header,
        int bytesRead,
        string extension)
    {
        return extension switch
        {
            ".jpg" or ".jpeg" =>
                bytesRead >= 3 &&
                header[0] == 0xFF &&
                header[1] == 0xD8 &&
                header[2] == 0xFF,

            ".png" =>
                bytesRead >= PngSignature.Length &&
                header.AsSpan(0, PngSignature.Length)
                    .SequenceEqual(PngSignature),

            ".webp" =>
                bytesRead >= 12 &&
                header[0] == (byte)'R' &&
                header[1] == (byte)'I' &&
                header[2] == (byte)'F' &&
                header[3] == (byte)'F' &&
                header[8] == (byte)'W' &&
                header[9] == (byte)'E' &&
                header[10] == (byte)'B' &&
                header[11] == (byte)'P',

            _ => false
        };
    }

    private static async Task CopyRemainingContentAsync(
        Stream content,
        Stream destination,
        long bytesAlreadyRead,
        CancellationToken cancellationToken)
    {
        var buffer = new byte[BufferSize];

        long totalBytesCopied = bytesAlreadyRead;

        while (true)
        {
            var bytesRead = await content.ReadAsync(
                buffer.AsMemory(0, buffer.Length),
                cancellationToken);

            if (bytesRead == 0)
                break;

            totalBytesCopied += bytesRead;

            if (totalBytesCopied > MaxImageSizeBytes)
            {
                throw new InvalidDataException(
                    "Image cannot exceed 5 MB.");
            }

            await destination.WriteAsync(
                buffer.AsMemory(0, bytesRead),
                cancellationToken);
        }
    }

    public Task DeleteAsync(
        string imageUrl,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (string.IsNullOrWhiteSpace(imageUrl) ||
            !imageUrl.StartsWith(
                PublicPathPrefix,
                StringComparison.Ordinal))
        {
            return Task.CompletedTask;
        }

        var fileName = imageUrl[PublicPathPrefix.Length..];

        if (string.IsNullOrWhiteSpace(fileName) ||
            fileName is "." or ".." ||
            fileName.Contains('/') ||
            fileName.Contains('\\'))
        {
            return Task.CompletedTask;
        }

        var filePath = Path.Combine(
            _environment.ContentRootPath,
            "wwwroot",
            ImageDirectory,
            fileName);

        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }

        return Task.CompletedTask;
    }
}

using ELearning.Application.Models;
using ELearning.Application.Services;

namespace ELearning.Infrastructure.Services;

public class FileStorageService : IFileStorageService
{
    private readonly string _uploadsRoot;

    public FileStorageService(string uploadsRoot)
    {
        _uploadsRoot = uploadsRoot;
    }

    public async Task<StoredFileInfo> SaveAsync(Stream content, string originalFileName, string folder
        , CancellationToken ct = default)
    {
        var safeFolder = SanitizeFolder(folder);
        var fileExtension = Path.GetExtension(originalFileName).ToLowerInvariant();

        var storedName = $"{Guid.NewGuid():N}{fileExtension}";

        var directory = Path.Combine(_uploadsRoot, safeFolder);
        Directory.CreateDirectory(directory);
        var fullPath = Path.Combine(directory, storedName);

        await using var file = File.Create(fullPath);
        await content.CopyToAsync(file, ct); // Copy the content to the file

        return new StoredFileInfo(
            StoredFileName: storedName,
            OriginalFileName: Path.GetFileName(originalFileName),
            Url: $"/uploads/{safeFolder}/{storedName}",
            SizeBytes: file.Length);
    }

    private static string SanitizeFolder(string folder)
    {
        var segments = folder
            .Replace('\\', '/')
            .Split('/', StringSplitOptions.RemoveEmptyEntries)
            .Select(s => new string(s.Where(c => char.IsLetterOrDigit(c) || c is '-' or '_').ToArray()))
            .Where(s => s.Length > 0);

        var result = string.Join('/', segments);
        return result.Length == 0 ? "misc" : result;
    }
}

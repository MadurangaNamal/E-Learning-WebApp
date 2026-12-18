using ELearning.Application.Models;

namespace ELearning.Application.Services;

public interface IFileStorageService
{
    Task<StoredFileInfo> SaveAsync(Stream content, string originalFileName, string folder, CancellationToken ct = default);
}

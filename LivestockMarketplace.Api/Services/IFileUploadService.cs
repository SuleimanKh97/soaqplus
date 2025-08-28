using Microsoft.AspNetCore.Http;

namespace LivestockMarketplace.Api.Services
{
    public interface IFileUploadService
    {
        // Image upload
        Task<string?> UploadImageAsync(IFormFile file, string folder = "products");
        Task<List<string>> UploadMultipleImagesAsync(IEnumerable<IFormFile> files, string folder = "products");
        Task<bool> DeleteImageAsync(string imageUrl);
        
        // Video upload
        Task<string?> UploadVideoAsync(IFormFile file, string folder = "products");
        Task<List<string>> UploadMultipleVideosAsync(IEnumerable<IFormFile> files, string folder = "products");
        Task<bool> DeleteVideoAsync(string videoUrl);
        
        // File validation
        bool IsValidImageFile(IFormFile file);
        bool IsValidVideoFile(IFormFile file);
        
        // Storage management
        Task<bool> CleanupOrphanedFilesAsync();
        Task<long> GetStorageUsageAsync();
        Task<bool> CompressImageAsync(string imagePath);
        
        // Utility methods
        string GetFileExtension(IFormFile file);
        string GenerateUniqueFileName(string originalFileName);
        bool IsFileSizeValid(IFormFile file, long maxSizeInBytes);
    }
}
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Drawing;
using System.Drawing.Imaging;
using LivestockMarketplace.Api.Data;

namespace LivestockMarketplace.Api.Services
{
    public class FileUploadService : IFileUploadService
    {
        private readonly IWebHostEnvironment _environment;
        private readonly IConfiguration _configuration;
        private readonly LivestockMarketplaceContext _context;
        private readonly ILogger<FileUploadService> _logger;

        // Allowed file extensions
        private readonly string[] _allowedImageExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
        private readonly string[] _allowedVideoExtensions = { ".mp4", ".avi", ".mov", ".wmv", ".webm" };

        // File size limits (in bytes)
        private readonly long _maxImageSize = 10 * 1024 * 1024; // 10MB
        private readonly long _maxVideoSize = 100 * 1024 * 1024; // 100MB

        public FileUploadService(
            IWebHostEnvironment environment,
            IConfiguration configuration,
            LivestockMarketplaceContext context,
            ILogger<FileUploadService> logger)
        {
            _environment = environment;
            _configuration = configuration;
            _context = context;
            _logger = logger;
        }

        public async Task<string?> UploadImageAsync(IFormFile file, string folder = "products")
        {
            try
            {
                if (!IsValidImageFile(file))
                {
                    return null;
                }

                var uploadsPath = Path.Combine(_environment.WebRootPath, "uploads", folder, "images");
                Directory.CreateDirectory(uploadsPath);

                var fileName = GenerateUniqueFileName(file.FileName);
                var filePath = Path.Combine(uploadsPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                // Optionally compress the image
                await CompressImageAsync(filePath);

                var relativeUrl = $"/uploads/{folder}/images/{fileName}";
                _logger.LogInformation("Image uploaded successfully: {FileName}", fileName);

                return relativeUrl;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading image: {FileName}", file.FileName);
                return null;
            }
        }

        public async Task<List<string>> UploadMultipleImagesAsync(IEnumerable<IFormFile> files, string folder = "products")
        {
            var uploadedUrls = new List<string>();

            foreach (var file in files)
            {
                var url = await UploadImageAsync(file, folder);
                if (!string.IsNullOrEmpty(url))
                {
                    uploadedUrls.Add(url);
                }
            }

            return uploadedUrls;
        }

        public async Task<bool> DeleteImageAsync(string imageUrl)
        {
            try
            {
                if (string.IsNullOrEmpty(imageUrl))
                    return false;

                var filePath = Path.Combine(_environment.WebRootPath, imageUrl.TrimStart('/'));

                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                    _logger.LogInformation("Image deleted successfully: {ImageUrl}", imageUrl);
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting image: {ImageUrl}", imageUrl);
                return false;
            }
        }

        public async Task<string?> UploadVideoAsync(IFormFile file, string folder = "products")
        {
            try
            {
                if (!IsValidVideoFile(file))
                {
                    return null;
                }

                var uploadsPath = Path.Combine(_environment.WebRootPath, "uploads", folder, "videos");
                Directory.CreateDirectory(uploadsPath);

                var fileName = GenerateUniqueFileName(file.FileName);
                var filePath = Path.Combine(uploadsPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                var relativeUrl = $"/uploads/{folder}/videos/{fileName}";
                _logger.LogInformation("Video uploaded successfully: {FileName}", fileName);

                return relativeUrl;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading video: {FileName}", file.FileName);
                return null;
            }
        }

        public async Task<List<string>> UploadMultipleVideosAsync(IEnumerable<IFormFile> files, string folder = "products")
        {
            var uploadedUrls = new List<string>();

            foreach (var file in files)
            {
                var url = await UploadVideoAsync(file, folder);
                if (!string.IsNullOrEmpty(url))
                {
                    uploadedUrls.Add(url);
                }
            }

            return uploadedUrls;
        }

        public async Task<bool> DeleteVideoAsync(string videoUrl)
        {
            try
            {
                if (string.IsNullOrEmpty(videoUrl))
                    return false;

                var filePath = Path.Combine(_environment.WebRootPath, videoUrl.TrimStart('/'));

                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                    _logger.LogInformation("Video deleted successfully: {VideoUrl}", videoUrl);
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting video: {VideoUrl}", videoUrl);
                return false;
            }
        }

        public bool IsValidImageFile(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return false;

            var extension = GetFileExtension(file).ToLowerInvariant();
            if (!_allowedImageExtensions.Contains(extension))
                return false;

            if (!IsFileSizeValid(file, _maxImageSize))
                return false;

            // Additional validation: check file signature
            try
            {
                using var stream = file.OpenReadStream();
                var image = Image.FromStream(stream);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool IsValidVideoFile(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return false;

            var extension = GetFileExtension(file).ToLowerInvariant();
            if (!_allowedVideoExtensions.Contains(extension))
                return false;

            if (!IsFileSizeValid(file, _maxVideoSize))
                return false;

            return true;
        }

        public async Task<bool> CleanupOrphanedFilesAsync()
        {
            try
            {
                var imageUrls = await _context.ProductImages.Select(i => i.ImageUrl).ToListAsync();
                var videoUrls = await _context.ProductVideos.Select(v => v.VideoUrl).ToListAsync();

                var uploadsPath = Path.Combine(_environment.WebRootPath, "uploads", "products");
                
                if (!Directory.Exists(uploadsPath))
                    return true;

                // Clean up orphaned images
                var imagesPath = Path.Combine(uploadsPath, "images");
                if (Directory.Exists(imagesPath))
                {
                    var imageFiles = Directory.GetFiles(imagesPath);
                    foreach (var file in imageFiles)
                    {
                        var fileName = Path.GetFileName(file);
                        var relativeUrl = $"/uploads/products/images/{fileName}";
                        
                        if (!imageUrls.Contains(relativeUrl))
                        {
                            File.Delete(file);
                            _logger.LogInformation("Cleaned up orphaned image: {FileName}", fileName);
                        }
                    }
                }

                // Clean up orphaned videos
                var videosPath = Path.Combine(uploadsPath, "videos");
                if (Directory.Exists(videosPath))
                {
                    var videoFiles = Directory.GetFiles(videosPath);
                    foreach (var file in videoFiles)
                    {
                        var fileName = Path.GetFileName(file);
                        var relativeUrl = $"/uploads/products/videos/{fileName}";
                        
                        if (!videoUrls.Contains(relativeUrl))
                        {
                            File.Delete(file);
                            _logger.LogInformation("Cleaned up orphaned video: {FileName}", fileName);
                        }
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during file cleanup");
                return false;
            }
        }

        public async Task<long> GetStorageUsageAsync()
        {
            try
            {
                var uploadsPath = Path.Combine(_environment.WebRootPath, "uploads");
                
                if (!Directory.Exists(uploadsPath))
                    return 0;

                long totalSize = 0;
                var files = Directory.GetFiles(uploadsPath, "*", SearchOption.AllDirectories);
                
                foreach (var file in files)
                {
                    var fileInfo = new FileInfo(file);
                    totalSize += fileInfo.Length;
                }

                return totalSize;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculating storage usage");
                return 0;
            }
        }

        public async Task<bool> CompressImageAsync(string imagePath)
        {
            try
            {
                using (var originalImage = Image.FromFile(imagePath))
                {
                    // Skip compression if image is already small enough
                    if (new FileInfo(imagePath).Length < 500 * 1024) // 500KB
                        return true;

                    // Calculate new dimensions (max 1920x1080)
                    var maxWidth = 1920;
                    var maxHeight = 1080;
                    var ratioX = (double)maxWidth / originalImage.Width;
                    var ratioY = (double)maxHeight / originalImage.Height;
                    var ratio = Math.Min(ratioX, ratioY);

                    var newWidth = (int)(originalImage.Width * ratio);
                    var newHeight = (int)(originalImage.Height * ratio);

                    using (var resizedImage = new Bitmap(newWidth, newHeight))
                    using (var graphics = Graphics.FromImage(resizedImage))
                    {
                        graphics.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
                        graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                        graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;

                        graphics.DrawImage(originalImage, 0, 0, newWidth, newHeight);

                        // Save with JPEG compression
                        var jpegCodec = ImageCodecInfo.GetImageDecoders()
                            .FirstOrDefault(codec => codec.FormatID == ImageFormat.Jpeg.Guid);

                        if (jpegCodec != null)
                        {
                            var encoderParameters = new EncoderParameters(1);
                            encoderParameters.Param[0] = new EncoderParameter(Encoder.Quality, 85L);

                            resizedImage.Save(imagePath, jpegCodec, encoderParameters);
                        }
                        else
                        {
                            resizedImage.Save(imagePath, ImageFormat.Jpeg);
                        }
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error compressing image: {ImagePath}", imagePath);
                return false;
            }
        }

        public string GetFileExtension(IFormFile file)
        {
            return Path.GetExtension(file.FileName);
        }

        public string GenerateUniqueFileName(string originalFileName)
        {
            var extension = Path.GetExtension(originalFileName);
            var fileName = Path.GetFileNameWithoutExtension(originalFileName);
            var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            var guid = Guid.NewGuid().ToString("N")[..8];
            
            return $"{fileName}_{timestamp}_{guid}{extension}";
        }

        public bool IsFileSizeValid(IFormFile file, long maxSizeInBytes)
        {
            return file.Length <= maxSizeInBytes;
        }
    }
}
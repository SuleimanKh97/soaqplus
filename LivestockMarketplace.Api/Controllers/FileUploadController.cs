using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using LivestockMarketplace.Api.Services;
using LivestockMarketplace.Api.Data;
using LivestockMarketplace.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace LivestockMarketplace.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class FileUploadController : ControllerBase
    {
        private readonly IFileUploadService _fileUploadService;
        private readonly LivestockMarketplaceContext _context;
        private readonly ILogger<FileUploadController> _logger;

        public FileUploadController(
            IFileUploadService fileUploadService,
            LivestockMarketplaceContext context,
            ILogger<FileUploadController> logger)
        {
            _fileUploadService = fileUploadService;
            _context = context;
            _logger = logger;
        }

        [HttpPost("images/single")]
        public async Task<ActionResult<object>> UploadSingleImage(IFormFile file, [FromQuery] string folder = "products")
        {
            try
            {
                if (file == null)
                {
                    return BadRequest(new { message = "No file provided" });
                }

                if (!_fileUploadService.IsValidImageFile(file))
                {
                    return BadRequest(new { message = "Invalid image file. Supported formats: JPG, PNG, GIF, WebP. Max size: 10MB" });
                }

                var imageUrl = await _fileUploadService.UploadImageAsync(file, folder);

                if (string.IsNullOrEmpty(imageUrl))
                {
                    return StatusCode(500, new { message = "Failed to upload image" });
                }

                return Ok(new
                {
                    message = "Image uploaded successfully",
                    imageUrl = imageUrl,
                    fileName = file.FileName,
                    size = file.Length
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading single image");
                return StatusCode(500, new { message = "An error occurred while uploading the image" });
            }
        }

        [HttpPost("images/multiple")]
        public async Task<ActionResult<object>> UploadMultipleImages([FromForm] List<IFormFile> files, [FromQuery] string folder = "products")
        {
            try
            {
                if (files == null || !files.Any())
                {
                    return BadRequest(new { message = "No files provided" });
                }

                if (files.Count > 10) // Limit to 10 images
                {
                    return BadRequest(new { message = "Maximum 10 images allowed per upload" });
                }

                var validFiles = files.Where(f => _fileUploadService.IsValidImageFile(f)).ToList();
                var invalidFiles = files.Where(f => !_fileUploadService.IsValidImageFile(f)).ToList();

                if (!validFiles.Any())
                {
                    return BadRequest(new { message = "No valid image files found" });
                }

                var uploadedUrls = await _fileUploadService.UploadMultipleImagesAsync(validFiles, folder);

                return Ok(new
                {
                    message = "Images uploaded successfully",
                    uploadedImages = uploadedUrls.Select((url, index) => new
                    {
                        imageUrl = url,
                        fileName = validFiles[index].FileName,
                        size = validFiles[index].Length
                    }),
                    totalUploaded = uploadedUrls.Count,
                    invalidFiles = invalidFiles.Select(f => f.FileName)
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading multiple images");
                return StatusCode(500, new { message = "An error occurred while uploading images" });
            }
        }

        [HttpPost("videos/single")]
        public async Task<ActionResult<object>> UploadSingleVideo(IFormFile file, [FromQuery] string folder = "products")
        {
            try
            {
                if (file == null)
                {
                    return BadRequest(new { message = "No file provided" });
                }

                if (!_fileUploadService.IsValidVideoFile(file))
                {
                    return BadRequest(new { message = "Invalid video file. Supported formats: MP4, AVI, MOV, WMV, WebM. Max size: 100MB" });
                }

                var videoUrl = await _fileUploadService.UploadVideoAsync(file, folder);

                if (string.IsNullOrEmpty(videoUrl))
                {
                    return StatusCode(500, new { message = "Failed to upload video" });
                }

                return Ok(new
                {
                    message = "Video uploaded successfully",
                    videoUrl = videoUrl,
                    fileName = file.FileName,
                    size = file.Length
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading single video");
                return StatusCode(500, new { message = "An error occurred while uploading the video" });
            }
        }

        [HttpPost("videos/multiple")]
        public async Task<ActionResult<object>> UploadMultipleVideos([FromForm] List<IFormFile> files, [FromQuery] string folder = "products")
        {
            try
            {
                if (files == null || !files.Any())
                {
                    return BadRequest(new { message = "No files provided" });
                }

                if (files.Count > 5) // Limit to 5 videos
                {
                    return BadRequest(new { message = "Maximum 5 videos allowed per upload" });
                }

                var validFiles = files.Where(f => _fileUploadService.IsValidVideoFile(f)).ToList();
                var invalidFiles = files.Where(f => !_fileUploadService.IsValidVideoFile(f)).ToList();

                if (!validFiles.Any())
                {
                    return BadRequest(new { message = "No valid video files found" });
                }

                var uploadedUrls = await _fileUploadService.UploadMultipleVideosAsync(validFiles, folder);

                return Ok(new
                {
                    message = "Videos uploaded successfully",
                    uploadedVideos = uploadedUrls.Select((url, index) => new
                    {
                        videoUrl = url,
                        fileName = validFiles[index].FileName,
                        size = validFiles[index].Length
                    }),
                    totalUploaded = uploadedUrls.Count,
                    invalidFiles = invalidFiles.Select(f => f.FileName)
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading multiple videos");
                return StatusCode(500, new { message = "An error occurred while uploading videos" });
            }
        }

        [HttpPost("products/{productId}/images")]
        [Authorize(Roles = "Seller,Admin")]
        public async Task<ActionResult<object>> UploadProductImages(int productId, [FromForm] List<IFormFile> files)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var userRole = User.FindFirst(ClaimTypes.Role)?.Value;

                // Verify product ownership
                var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == productId);
                if (product == null)
                {
                    return NotFound(new { message = "Product not found" });
                }

                if (product.SellerId != userId && userRole != "Admin")
                {
                    return Forbid("You can only upload images for your own products");
                }

                if (files == null || !files.Any())
                {
                    return BadRequest(new { message = "No files provided" });
                }

                var validFiles = files.Where(f => _fileUploadService.IsValidImageFile(f)).ToList();
                if (!validFiles.Any())
                {
                    return BadRequest(new { message = "No valid image files found" });
                }

                var uploadedUrls = await _fileUploadService.UploadMultipleImagesAsync(validFiles, "products");
                var productImages = new List<ProductImage>();

                // Get the current max display order
                var maxDisplayOrder = await _context.ProductImages
                    .Where(pi => pi.ProductId == productId)
                    .MaxAsync(pi => (int?)pi.DisplayOrder) ?? 0;

                foreach (var (url, index) in uploadedUrls.Select((url, index) => (url, index)))
                {
                    var productImage = new ProductImage
                    {
                        ProductId = productId,
                        ImageUrl = url,
                        AltText = validFiles[index].FileName,
                        DisplayOrder = maxDisplayOrder + index + 1,
                        IsPrimary = false, // Can be set later
                        CreatedAt = DateTime.UtcNow
                    };

                    _context.ProductImages.Add(productImage);
                    productImages.Add(productImage);
                }

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Product images uploaded successfully",
                    images = productImages.Select(pi => new
                    {
                        id = pi.Id,
                        imageUrl = pi.ImageUrl,
                        altText = pi.AltText,
                        displayOrder = pi.DisplayOrder,
                        isPrimary = pi.IsPrimary
                    })
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading product images");
                return StatusCode(500, new { message = "An error occurred while uploading product images" });
            }
        }

        [HttpPost("products/{productId}/videos")]
        [Authorize(Roles = "Seller,Admin")]
        public async Task<ActionResult<object>> UploadProductVideos(int productId, [FromForm] List<IFormFile> files)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var userRole = User.FindFirst(ClaimTypes.Role)?.Value;

                // Verify product ownership
                var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == productId);
                if (product == null)
                {
                    return NotFound(new { message = "Product not found" });
                }

                if (product.SellerId != userId && userRole != "Admin")
                {
                    return Forbid("You can only upload videos for your own products");
                }

                if (files == null || !files.Any())
                {
                    return BadRequest(new { message = "No files provided" });
                }

                var validFiles = files.Where(f => _fileUploadService.IsValidVideoFile(f)).ToList();
                if (!validFiles.Any())
                {
                    return BadRequest(new { message = "No valid video files found" });
                }

                var uploadedUrls = await _fileUploadService.UploadMultipleVideosAsync(validFiles, "products");
                var productVideos = new List<ProductVideo>();

                // Get the current max display order
                var maxDisplayOrder = await _context.ProductVideos
                    .Where(pv => pv.ProductId == productId)
                    .MaxAsync(pv => (int?)pv.DisplayOrder) ?? 0;

                foreach (var (url, index) in uploadedUrls.Select((url, index) => (url, index)))
                {
                    var productVideo = new ProductVideo
                    {
                        ProductId = productId,
                        VideoUrl = url,
                        Title = validFiles[index].FileName,
                        DisplayOrder = maxDisplayOrder + index + 1,
                        Duration = 0, // Could be calculated using video processing libraries
                        CreatedAt = DateTime.UtcNow
                    };

                    _context.ProductVideos.Add(productVideo);
                    productVideos.Add(productVideo);
                }

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Product videos uploaded successfully",
                    videos = productVideos.Select(pv => new
                    {
                        id = pv.Id,
                        videoUrl = pv.VideoUrl,
                        title = pv.Title,
                        displayOrder = pv.DisplayOrder,
                        duration = pv.Duration
                    })
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading product videos");
                return StatusCode(500, new { message = "An error occurred while uploading product videos" });
            }
        }

        [HttpDelete("images")]
        public async Task<ActionResult> DeleteImage([FromQuery] string imageUrl)
        {
            try
            {
                if (string.IsNullOrEmpty(imageUrl))
                {
                    return BadRequest(new { message = "Image URL is required" });
                }

                var result = await _fileUploadService.DeleteImageAsync(imageUrl);

                if (!result)
                {
                    return NotFound(new { message = "Image not found or could not be deleted" });
                }

                return Ok(new { message = "Image deleted successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting image");
                return StatusCode(500, new { message = "An error occurred while deleting the image" });
            }
        }

        [HttpDelete("videos")]
        public async Task<ActionResult> DeleteVideo([FromQuery] string videoUrl)
        {
            try
            {
                if (string.IsNullOrEmpty(videoUrl))
                {
                    return BadRequest(new { message = "Video URL is required" });
                }

                var result = await _fileUploadService.DeleteVideoAsync(videoUrl);

                if (!result)
                {
                    return NotFound(new { message = "Video not found or could not be deleted" });
                }

                return Ok(new { message = "Video deleted successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting video");
                return StatusCode(500, new { message = "An error occurred while deleting the video" });
            }
        }

        [HttpGet("storage/usage")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<object>> GetStorageUsage()
        {
            try
            {
                var usageBytes = await _fileUploadService.GetStorageUsageAsync();
                var usageMB = usageBytes / (1024.0 * 1024.0);
                var usageGB = usageMB / 1024.0;

                return Ok(new
                {
                    usageBytes = usageBytes,
                    usageMB = Math.Round(usageMB, 2),
                    usageGB = Math.Round(usageGB, 2)
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting storage usage");
                return StatusCode(500, new { message = "An error occurred while calculating storage usage" });
            }
        }

        [HttpPost("storage/cleanup")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> CleanupOrphanedFiles()
        {
            try
            {
                var result = await _fileUploadService.CleanupOrphanedFilesAsync();

                if (!result)
                {
                    return StatusCode(500, new { message = "File cleanup failed" });
                }

                return Ok(new { message = "Orphaned files cleaned up successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during file cleanup");
                return StatusCode(500, new { message = "An error occurred during file cleanup" });
            }
        }
    }
}
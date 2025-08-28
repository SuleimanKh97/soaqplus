using Microsoft.EntityFrameworkCore;
using AutoMapper;
using LivestockMarketplace.Api.Data;
using LivestockMarketplace.Api.Models;
using LivestockMarketplace.Api.DTOs;

namespace LivestockMarketplace.Api.Services
{
    public interface IProductService
    {
        Task<ProductDto?> CreateProductAsync(ProductCreateDto productDto, int sellerId);
        Task<ProductDto?> GetProductByIdAsync(int id);
        Task<IEnumerable<ProductDto>> GetProductsAsync(int? categoryId = null, string? search = null, int page = 1, int pageSize = 20);
        Task<IEnumerable<ProductDto>> GetSellerProductsAsync(int sellerId);
        Task<ProductDto?> UpdateProductAsync(int id, ProductUpdateDto productDto, int userId);
        Task<bool> DeleteProductAsync(int id, int userId);
        Task<bool> ApproveProductAsync(int id, bool isApproved);
        Task<IEnumerable<ProductDto>> GetPendingProductsAsync();
        Task<IEnumerable<CategoryDto>> GetCategoriesAsync();
    }

    public class ProductService : IProductService
    {
        private readonly LivestockMarketplaceContext _context;
        private readonly IMapper _mapper;

        public ProductService(LivestockMarketplaceContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ProductDto?> CreateProductAsync(ProductCreateDto productDto, int sellerId)
        {
            var product = _mapper.Map<Product>(productDto);
            product.SellerId = sellerId;
            product.Status = ProductStatus.Pending;
            product.IsApproved = false;
            product.CreatedAt = DateTime.UtcNow;

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return await GetProductByIdAsync(product.Id);
        }

        public async Task<ProductDto?> GetProductByIdAsync(int id)
        {
            var product = await _context.Products
                .Include(p => p.Seller)
                .Include(p => p.Category)
                .Include(p => p.Images)
                .Include(p => p.Videos)
                .FirstOrDefaultAsync(p => p.Id == id);

            return product != null ? _mapper.Map<ProductDto>(product) : null;
        }

        public async Task<IEnumerable<ProductDto>> GetProductsAsync(int? categoryId = null, string? search = null, int page = 1, int pageSize = 20)
        {
            var query = _context.Products
                .Include(p => p.Seller)
                .Include(p => p.Category)
                .Include(p => p.Images)
                .Where(p => p.IsApproved && p.IsAvailable && p.Status == ProductStatus.Approved);

            if (categoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(p => p.Title.Contains(search) || 
                                       p.Description.Contains(search) ||
                                       p.Breed!.Contains(search));
            }

            var products = await query
                .OrderByDescending(p => p.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return _mapper.Map<IEnumerable<ProductDto>>(products);
        }

        public async Task<IEnumerable<ProductDto>> GetSellerProductsAsync(int sellerId)
        {
            var products = await _context.Products
                .Include(p => p.Seller)
                .Include(p => p.Category)
                .Include(p => p.Images)
                .Include(p => p.Videos)
                .Where(p => p.SellerId == sellerId)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            return _mapper.Map<IEnumerable<ProductDto>>(products);
        }

        public async Task<ProductDto?> UpdateProductAsync(int id, ProductUpdateDto productDto, int userId)
        {
            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == id && p.SellerId == userId);

            if (product == null)
            {
                return null;
            }

            // Map non-null properties
            if (!string.IsNullOrEmpty(productDto.Title))
                product.Title = productDto.Title;
            
            if (!string.IsNullOrEmpty(productDto.Description))
                product.Description = productDto.Description;
            
            if (productDto.CategoryId.HasValue)
                product.CategoryId = productDto.CategoryId.Value;
            
            if (productDto.Price.HasValue)
                product.Price = productDto.Price.Value;
            
            if (productDto.Breed != null)
                product.Breed = productDto.Breed;
            
            if (productDto.Age.HasValue)
                product.Age = productDto.Age.Value;
            
            if (productDto.Gender != null)
                product.Gender = productDto.Gender;
            
            if (productDto.Weight.HasValue)
                product.Weight = productDto.Weight.Value;
            
            if (productDto.HealthStatus != null)
                product.HealthStatus = productDto.HealthStatus;
            
            if (productDto.VaccinationRecord != null)
                product.VaccinationRecord = productDto.VaccinationRecord;
            
            if (productDto.Location != null)
                product.Location = productDto.Location;
            
            if (productDto.IsAvailable.HasValue)
                product.IsAvailable = productDto.IsAvailable.Value;

            product.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return await GetProductByIdAsync(id);
        }

        public async Task<bool> DeleteProductAsync(int id, int userId)
        {
            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == id && p.SellerId == userId);

            if (product == null)
            {
                return false;
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ApproveProductAsync(int id, bool isApproved)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return false;
            }

            product.IsApproved = isApproved;
            product.Status = isApproved ? ProductStatus.Approved : ProductStatus.Rejected;
            product.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<ProductDto>> GetPendingProductsAsync()
        {
            var products = await _context.Products
                .Include(p => p.Seller)
                .Include(p => p.Category)
                .Include(p => p.Images)
                .Where(p => p.Status == ProductStatus.Pending)
                .OrderBy(p => p.CreatedAt)
                .ToListAsync();

            return _mapper.Map<IEnumerable<ProductDto>>(products);
        }

        public async Task<IEnumerable<CategoryDto>> GetCategoriesAsync()
        {
            var categories = await _context.Categories
                .Where(c => c.IsActive)
                .OrderBy(c => c.Name)
                .ToListAsync();

            return _mapper.Map<IEnumerable<CategoryDto>>(categories);
        }
    }
}
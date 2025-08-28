using Microsoft.EntityFrameworkCore;
using AutoMapper;
using LivestockMarketplace.Api.Data;
using LivestockMarketplace.Api.Models;
using LivestockMarketplace.Api.DTOs;

namespace LivestockMarketplace.Api.Services
{
    public class AuctionService : IAuctionService
    {
        private readonly LivestockMarketplaceContext _context;
        private readonly IMapper _mapper;

        public AuctionService(LivestockMarketplaceContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<AuctionDto?> CreateAuctionAsync(int sellerId, AuctionCreateDto createDto)
        {
            try
            {
                // Validate seller and product
                var seller = await _context.Users.FindAsync(sellerId);
                var product = await _context.Products
                    .FirstOrDefaultAsync(p => p.Id == createDto.ProductId && p.SellerId == sellerId);

                if (seller == null || product == null)
                {
                    return null;
                }

                // Check if product already has an active auction
                var existingAuction = await _context.Auctions
                    .FirstOrDefaultAsync(a => a.ProductId == createDto.ProductId && 
                                            (a.Status == AuctionStatus.Pending || 
                                             a.Status == AuctionStatus.Approved || 
                                             a.Status == AuctionStatus.Active));

                if (existingAuction != null)
                {
                    return null; // Product already has an active auction
                }

                // Validate auction times
                if (createDto.StartTime <= DateTime.UtcNow || createDto.EndTime <= createDto.StartTime)
                {
                    return null;
                }

                var auction = _mapper.Map<Auction>(createDto);
                auction.SellerId = sellerId;
                auction.Status = AuctionStatus.Pending; // Requires admin approval
                auction.IsApproved = false;
                auction.CreatedAt = DateTime.UtcNow;

                _context.Auctions.Add(auction);
                await _context.SaveChangesAsync();

                // Load with navigation properties
                var savedAuction = await _context.Auctions
                    .Include(a => a.Product)
                    .Include(a => a.Seller)
                    .Include(a => a.WinningBidder)
                    .Include(a => a.Bids)
                        .ThenInclude(b => b.Bidder)
                    .FirstOrDefaultAsync(a => a.Id == auction.Id);

                return _mapper.Map<AuctionDto>(savedAuction);
            }
            catch
            {
                return null;
            }
        }

        public async Task<IEnumerable<AuctionDto>> GetAuctionsAsync(string? status = null, bool? isApproved = null)
        {
            try
            {
                var query = _context.Auctions
                    .Include(a => a.Product)
                    .Include(a => a.Seller)
                    .Include(a => a.WinningBidder)
                    .Include(a => a.Bids)
                        .ThenInclude(b => b.Bidder)
                    .AsQueryable();

                // Filter by status
                if (!string.IsNullOrEmpty(status) && Enum.TryParse<AuctionStatus>(status, true, out var auctionStatus))
                {
                    query = query.Where(a => a.Status == auctionStatus);
                }

                // Filter by approval status
                if (isApproved.HasValue)
                {
                    query = query.Where(a => a.IsApproved == isApproved.Value);
                }

                var auctions = await query
                    .OrderByDescending(a => a.CreatedAt)
                    .ToListAsync();

                return _mapper.Map<IEnumerable<AuctionDto>>(auctions);
            }
            catch
            {
                return new List<AuctionDto>();
            }
        }

        public async Task<AuctionDto?> GetAuctionByIdAsync(int auctionId)
        {
            try
            {
                var auction = await _context.Auctions
                    .Include(a => a.Product)
                        .ThenInclude(p => p.Images)
                    .Include(a => a.Product)
                        .ThenInclude(p => p.Videos)
                    .Include(a => a.Seller)
                    .Include(a => a.WinningBidder)
                    .Include(a => a.Bids)
                        .ThenInclude(b => b.Bidder)
                    .FirstOrDefaultAsync(a => a.Id == auctionId);

                return auction != null ? _mapper.Map<AuctionDto>(auction) : null;
            }
            catch
            {
                return null;
            }
        }

        public async Task<IEnumerable<AuctionDto>> GetUserAuctionsAsync(int userId)
        {
            try
            {
                var auctions = await _context.Auctions
                    .Include(a => a.Product)
                    .Include(a => a.Seller)
                    .Include(a => a.WinningBidder)
                    .Include(a => a.Bids)
                        .ThenInclude(b => b.Bidder)
                    .Where(a => a.SellerId == userId)
                    .OrderByDescending(a => a.CreatedAt)
                    .ToListAsync();

                return _mapper.Map<IEnumerable<AuctionDto>>(auctions);
            }
            catch
            {
                return new List<AuctionDto>();
            }
        }

        public async Task<bool> DeleteAuctionAsync(int auctionId, int userId)
        {
            try
            {
                var auction = await _context.Auctions
                    .Include(a => a.Bids)
                    .FirstOrDefaultAsync(a => a.Id == auctionId);

                if (auction == null)
                {
                    return false;
                }

                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                {
                    return false;
                }

                // Only seller or admin can delete, and only if auction hasn't started or has no bids
                if (auction.SellerId != userId && user.Role != UserRole.Admin)
                {
                    return false;
                }

                if (auction.Status == AuctionStatus.Active && auction.Bids.Any())
                {
                    return false; // Cannot delete active auction with bids
                }

                _context.Auctions.Remove(auction);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> ApproveAuctionAsync(int auctionId, AuctionApprovalDto approvalDto)
        {
            try
            {
                var auction = await _context.Auctions.FindAsync(auctionId);
                if (auction == null || auction.Status != AuctionStatus.Pending)
                {
                    return false;
                }

                auction.IsApproved = approvalDto.IsApproved;
                auction.AdminNotes = approvalDto.AdminNotes;

                if (approvalDto.IsApproved)
                {
                    auction.Status = AuctionStatus.Approved;
                    
                    // If start time has passed, make it active
                    if (auction.StartTime <= DateTime.UtcNow)
                    {
                        auction.Status = AuctionStatus.Active;
                    }
                }
                else
                {
                    auction.Status = AuctionStatus.Rejected;
                }

                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<IEnumerable<AuctionDto>> GetPendingAuctionsAsync()
        {
            try
            {
                var auctions = await _context.Auctions
                    .Include(a => a.Product)
                    .Include(a => a.Seller)
                    .Include(a => a.WinningBidder)
                    .Include(a => a.Bids)
                        .ThenInclude(b => b.Bidder)
                    .Where(a => a.Status == AuctionStatus.Pending)
                    .OrderBy(a => a.CreatedAt)
                    .ToListAsync();

                return _mapper.Map<IEnumerable<AuctionDto>>(auctions);
            }
            catch
            {
                return new List<AuctionDto>();
            }
        }

        public async Task<bool> StartWeeklyAuctionsAsync()
        {
            try
            {
                var now = DateTime.UtcNow;
                
                // Find approved auctions that should start now
                var auctionsToStart = await _context.Auctions
                    .Where(a => a.Status == AuctionStatus.Approved && 
                               a.StartTime <= now)
                    .ToListAsync();

                foreach (var auction in auctionsToStart)
                {
                    auction.Status = AuctionStatus.Active;
                }

                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> EndExpiredAuctionsAsync()
        {
            try
            {
                var now = DateTime.UtcNow;
                
                // Find active auctions that should end
                var expiredAuctions = await _context.Auctions
                    .Include(a => a.Bids)
                        .ThenInclude(b => b.Bidder)
                    .Where(a => a.Status == AuctionStatus.Active && 
                               a.EndTime <= now)
                    .ToListAsync();

                foreach (var auction in expiredAuctions)
                {
                    auction.Status = AuctionStatus.Ended;
                    
                    // Set winning bidder
                    var winningBid = auction.Bids
                        .OrderByDescending(b => b.Amount)
                        .FirstOrDefault();

                    if (winningBid != null && 
                        (auction.ReservePrice == null || winningBid.Amount >= auction.ReservePrice))
                    {
                        auction.WinningBidderId = winningBid.BidderId;
                        auction.CurrentHighestBid = winningBid.Amount;
                        
                        // Mark winning bid
                        winningBid.IsWinning = true;
                    }
                }

                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<BidDto?> PlaceBidAsync(int auctionId, int bidderId, BidCreateDto bidDto)
        {
            try
            {
                var auction = await _context.Auctions
                    .Include(a => a.Bids)
                    .FirstOrDefaultAsync(a => a.Id == auctionId);

                var bidder = await _context.Users.FindAsync(bidderId);

                if (auction == null || bidder == null || auction.Status != AuctionStatus.Active)
                {
                    return null;
                }

                // Check if auction has ended
                if (auction.EndTime <= DateTime.UtcNow)
                {
                    return null;
                }

                // Cannot bid on own auction
                if (auction.SellerId == bidderId)
                {
                    return null;
                }

                // Check minimum bid amount
                var minimumBid = auction.CurrentHighestBid ?? auction.StartingPrice;
                if (bidDto.Amount <= minimumBid)
                {
                    return null;
                }

                var bid = new Bid
                {
                    AuctionId = auctionId,
                    BidderId = bidderId,
                    Amount = bidDto.Amount,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Bids.Add(bid);

                // Update auction's current highest bid
                auction.CurrentHighestBid = bidDto.Amount;

                await _context.SaveChangesAsync();

                // Load with navigation properties
                var savedBid = await _context.Bids
                    .Include(b => b.Bidder)
                    .FirstOrDefaultAsync(b => b.Id == bid.Id);

                return _mapper.Map<BidDto>(savedBid);
            }
            catch
            {
                return null;
            }
        }

        public async Task<IEnumerable<BidDto>> GetAuctionBidsAsync(int auctionId)
        {
            try
            {
                var bids = await _context.Bids
                    .Include(b => b.Bidder)
                    .Where(b => b.AuctionId == auctionId)
                    .OrderByDescending(b => b.Amount)
                    .ThenByDescending(b => b.CreatedAt)
                    .ToListAsync();

                return _mapper.Map<IEnumerable<BidDto>>(bids);
            }
            catch
            {
                return new List<BidDto>();
            }
        }

        public async Task<IEnumerable<AuctionDto>> GetActiveAuctionsAsync()
        {
            try
            {
                var auctions = await _context.Auctions
                    .Include(a => a.Product)
                    .Include(a => a.Seller)
                    .Include(a => a.WinningBidder)
                    .Include(a => a.Bids)
                        .ThenInclude(b => b.Bidder)
                    .Where(a => a.Status == AuctionStatus.Active && a.EndTime > DateTime.UtcNow)
                    .OrderBy(a => a.EndTime)
                    .ToListAsync();

                return _mapper.Map<IEnumerable<AuctionDto>>(auctions);
            }
            catch
            {
                return new List<AuctionDto>();
            }
        }

        public async Task<IEnumerable<AuctionDto>> GetEndingSoonAuctionsAsync()
        {
            try
            {
                var endingSoon = DateTime.UtcNow.AddHours(24); // Ending within 24 hours
                
                var auctions = await _context.Auctions
                    .Include(a => a.Product)
                    .Include(a => a.Seller)
                    .Include(a => a.WinningBidder)
                    .Include(a => a.Bids)
                        .ThenInclude(b => b.Bidder)
                    .Where(a => a.Status == AuctionStatus.Active && 
                               a.EndTime > DateTime.UtcNow && 
                               a.EndTime <= endingSoon)
                    .OrderBy(a => a.EndTime)
                    .ToListAsync();

                return _mapper.Map<IEnumerable<AuctionDto>>(auctions);
            }
            catch
            {
                return new List<AuctionDto>();
            }
        }

        public async Task<IEnumerable<AuctionDto>> GetWeeklyAuctionsAsync()
        {
            try
            {
                var startOfWeek = DateTime.UtcNow.Date.AddDays(-(int)DateTime.UtcNow.DayOfWeek);
                var endOfWeek = startOfWeek.AddDays(7);

                var auctions = await _context.Auctions
                    .Include(a => a.Product)
                    .Include(a => a.Seller)
                    .Include(a => a.WinningBidder)
                    .Include(a => a.Bids)
                        .ThenInclude(b => b.Bidder)
                    .Where(a => a.StartTime >= startOfWeek && 
                               a.StartTime < endOfWeek &&
                               (a.Status == AuctionStatus.Approved || 
                                a.Status == AuctionStatus.Active || 
                                a.Status == AuctionStatus.Ended))
                    .OrderBy(a => a.StartTime)
                    .ToListAsync();

                return _mapper.Map<IEnumerable<AuctionDto>>(auctions);
            }
            catch
            {
                return new List<AuctionDto>();
            }
        }

        public async Task<bool> ScheduleWeeklyAuctionAsync(int productId, DateTime startTime)
        {
            try
            {
                var product = await _context.Products.FindAsync(productId);
                if (product == null)
                {
                    return false;
                }

                // Check if there's already an auction for this product
                var existingAuction = await _context.Auctions
                    .FirstOrDefaultAsync(a => a.ProductId == productId && 
                                            (a.Status == AuctionStatus.Pending || 
                                             a.Status == AuctionStatus.Approved || 
                                             a.Status == AuctionStatus.Active));

                if (existingAuction != null)
                {
                    return false;
                }

                // Create weekly auction (typically 7 days)
                var auction = new Auction
                {
                    Title = $"Weekly Auction: {product.Title}",
                    Description = $"Weekly auction for {product.Title}",
                    ProductId = productId,
                    SellerId = product.SellerId,
                    StartingPrice = product.Price * 0.8m, // Start at 80% of listed price
                    StartTime = startTime,
                    EndTime = startTime.AddDays(7), // 7-day auction
                    Status = AuctionStatus.Pending,
                    IsApproved = false,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Auctions.Add(auction);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
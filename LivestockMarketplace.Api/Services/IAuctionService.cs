using LivestockMarketplace.Api.DTOs;

namespace LivestockMarketplace.Api.Services
{
    public interface IAuctionService
    {
        // Auction management
        Task<AuctionDto?> CreateAuctionAsync(int sellerId, AuctionCreateDto createDto);
        Task<IEnumerable<AuctionDto>> GetAuctionsAsync(string? status = null, bool? isApproved = null);
        Task<AuctionDto?> GetAuctionByIdAsync(int auctionId);
        Task<IEnumerable<AuctionDto>> GetUserAuctionsAsync(int userId);
        Task<bool> DeleteAuctionAsync(int auctionId, int userId);
        
        // Admin operations
        Task<bool> ApproveAuctionAsync(int auctionId, AuctionApprovalDto approvalDto);
        Task<IEnumerable<AuctionDto>> GetPendingAuctionsAsync();
        Task<bool> StartWeeklyAuctionsAsync();
        Task<bool> EndExpiredAuctionsAsync();
        
        // Bidding operations
        Task<BidDto?> PlaceBidAsync(int auctionId, int bidderId, BidCreateDto bidDto);
        Task<IEnumerable<BidDto>> GetAuctionBidsAsync(int auctionId);
        Task<IEnumerable<AuctionDto>> GetActiveAuctionsAsync();
        Task<IEnumerable<AuctionDto>> GetEndingSoonAuctionsAsync();
        
        // Weekly auction system
        Task<IEnumerable<AuctionDto>> GetWeeklyAuctionsAsync();
        Task<bool> ScheduleWeeklyAuctionAsync(int productId, DateTime startTime);
    }
}
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using LivestockMarketplace.Api.Services;
using LivestockMarketplace.Api.DTOs;

namespace LivestockMarketplace.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AuctionController : ControllerBase
    {
        private readonly IAuctionService _auctionService;

        public AuctionController(IAuctionService auctionService)
        {
            _auctionService = auctionService;
        }

        // Auction management endpoints
        [HttpPost]
        [Authorize(Roles = "Seller,Admin")]
        public async Task<ActionResult<AuctionDto>> CreateAuction([FromBody] AuctionCreateDto createDto)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var auction = await _auctionService.CreateAuctionAsync(userId, createDto);

                if (auction == null)
                {
                    return BadRequest(new { message = "Failed to create auction. Product may already have an active auction or validation failed." });
                }

                return Ok(auction);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<AuctionDto>>> GetAuctions(
            [FromQuery] string? status = null,
            [FromQuery] bool? isApproved = null)
        {
            try
            {
                var auctions = await _auctionService.GetAuctionsAsync(status, isApproved);
                return Ok(auctions);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        [HttpGet("{auctionId}")]
        [AllowAnonymous]
        public async Task<ActionResult<AuctionDto>> GetAuction(int auctionId)
        {
            try
            {
                var auction = await _auctionService.GetAuctionByIdAsync(auctionId);

                if (auction == null)
                {
                    return NotFound(new { message = "Auction not found" });
                }

                return Ok(auction);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        [HttpGet("user/my-auctions")]
        public async Task<ActionResult<IEnumerable<AuctionDto>>> GetMyAuctions()
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var auctions = await _auctionService.GetUserAuctionsAsync(userId);
                return Ok(auctions);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        [HttpDelete("{auctionId}")]
        public async Task<ActionResult> DeleteAuction(int auctionId)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var result = await _auctionService.DeleteAuctionAsync(auctionId, userId);

                if (!result)
                {
                    return BadRequest(new { message = "Cannot delete auction. It may have bids or you don't have permission." });
                }

                return Ok(new { message = "Auction deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        // Bidding endpoints
        [HttpPost("{auctionId}/bids")]
        [Authorize(Roles = "Buyer,Admin")]
        public async Task<ActionResult<BidDto>> PlaceBid(int auctionId, [FromBody] BidCreateDto bidDto)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var bid = await _auctionService.PlaceBidAsync(auctionId, userId, bidDto);

                if (bid == null)
                {
                    return BadRequest(new { message = "Failed to place bid. Auction may be inactive, ended, or bid amount is too low." });
                }

                return Ok(bid);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        [HttpGet("{auctionId}/bids")]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<BidDto>>> GetAuctionBids(int auctionId)
        {
            try
            {
                var bids = await _auctionService.GetAuctionBidsAsync(auctionId);
                return Ok(bids);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        // Public auction listings
        [HttpGet("active")]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<AuctionDto>>> GetActiveAuctions()
        {
            try
            {
                var auctions = await _auctionService.GetActiveAuctionsAsync();
                return Ok(auctions);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        [HttpGet("ending-soon")]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<AuctionDto>>> GetEndingSoonAuctions()
        {
            try
            {
                var auctions = await _auctionService.GetEndingSoonAuctionsAsync();
                return Ok(auctions);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        [HttpGet("weekly")]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<AuctionDto>>> GetWeeklyAuctions()
        {
            try
            {
                var auctions = await _auctionService.GetWeeklyAuctionsAsync();
                return Ok(auctions);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        // Admin endpoints
        [HttpGet("admin/pending")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<AuctionDto>>> GetPendingAuctions()
        {
            try
            {
                var auctions = await _auctionService.GetPendingAuctionsAsync();
                return Ok(auctions);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        [HttpPut("admin/{auctionId}/approve")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> ApproveAuction(int auctionId, [FromBody] AuctionApprovalDto approvalDto)
        {
            try
            {
                var result = await _auctionService.ApproveAuctionAsync(auctionId, approvalDto);

                if (!result)
                {
                    return NotFound(new { message = "Auction not found or not in pending status" });
                }

                return Ok(new { message = approvalDto.IsApproved ? "Auction approved successfully" : "Auction rejected successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        [HttpPost("admin/start-weekly")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> StartWeeklyAuctions()
        {
            try
            {
                var result = await _auctionService.StartWeeklyAuctionsAsync();

                if (!result)
                {
                    return BadRequest(new { message = "Failed to start weekly auctions" });
                }

                return Ok(new { message = "Weekly auctions started successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        [HttpPost("admin/end-expired")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> EndExpiredAuctions()
        {
            try
            {
                var result = await _auctionService.EndExpiredAuctionsAsync();

                if (!result)
                {
                    return BadRequest(new { message = "Failed to end expired auctions" });
                }

                return Ok(new { message = "Expired auctions ended successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        [HttpPost("admin/schedule-weekly/{productId}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> ScheduleWeeklyAuction(int productId, [FromBody] DateTime startTime)
        {
            try
            {
                var result = await _auctionService.ScheduleWeeklyAuctionAsync(productId, startTime);

                if (!result)
                {
                    return BadRequest(new { message = "Failed to schedule weekly auction. Product may already have an active auction." });
                }

                return Ok(new { message = "Weekly auction scheduled successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }
    }
}
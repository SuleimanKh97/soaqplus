using AutoMapper;
using LivestockMarketplace.Api.Models;
using LivestockMarketplace.Api.DTOs;

namespace LivestockMarketplace.Api.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // User mappings
            CreateMap<User, UserDto>()
                .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role.ToString()));

            // Product mappings
            CreateMap<ProductCreateDto, Product>();
            CreateMap<Product, ProductDto>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));

            // Category mappings
            CreateMap<Category, CategoryDto>();

            // Product image mappings
            CreateMap<ProductImage, ProductImageDto>();

            // Product video mappings
            CreateMap<ProductVideo, ProductVideoDto>();

            // Chat mappings
            CreateMap<Chat, ChatDto>()
                .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Type.ToString()));

            // Community mappings
            CreateMap<CommunityPost, CommunityPostDto>()
                .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Type.ToString()))
                .ForMember(dest => dest.CommentCount, opt => opt.MapFrom(src => src.Comments.Count))
                .ForMember(dest => dest.UserVote, opt => opt.Ignore()); // This will be set separately

            CreateMap<CommunityPostCreateDto, CommunityPost>()
                .ForMember(dest => dest.Type, opt => opt.MapFrom(src => (PostType)src.Type));

            CreateMap<CommunityComment, CommunityCommentDto>()
                .ForMember(dest => dest.UserVote, opt => opt.Ignore()); // This will be set separately

            CreateMap<CommunityCommentCreateDto, CommunityComment>();

            // Auction mappings
            CreateMap<AuctionCreateDto, Auction>();
            CreateMap<Auction, AuctionDto>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
                .ForMember(dest => dest.BidCount, opt => opt.MapFrom(src => src.Bids.Count))
                .ForMember(dest => dest.RecentBids, opt => opt.MapFrom(src => src.Bids.OrderByDescending(b => b.CreatedAt).Take(10)));

            // Bid mappings
            CreateMap<Bid, BidDto>();

            // Support mappings
            CreateMap<SupportTicketCreateDto, SupportTicket>()
                .ForMember(dest => dest.Type, opt => opt.MapFrom(src => (TicketType)src.Type))
                .ForMember(dest => dest.Priority, opt => opt.MapFrom(src => (TicketPriority)src.Priority));

            CreateMap<SupportTicket, SupportTicketDto>()
                .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Type.ToString()))
                .ForMember(dest => dest.Priority, opt => opt.MapFrom(src => src.Priority.ToString()))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));

            CreateMap<SupportMessage, SupportMessageDto>();
            CreateMap<SupportMessageCreateDto, SupportMessage>();

            // Notification mappings
            CreateMap<Notification, NotificationDto>()
                .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Type));
            CreateMap<CreateNotificationDto, Notification>()
                .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Type));
        }
    }
}
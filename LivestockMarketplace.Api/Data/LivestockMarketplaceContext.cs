using Microsoft.EntityFrameworkCore;
using LivestockMarketplace.Api.Models;

namespace LivestockMarketplace.Api.Data
{
    public class LivestockMarketplaceContext : DbContext
    {
        public LivestockMarketplaceContext(DbContextOptions<LivestockMarketplaceContext> options)
            : base(options)
        {
        }

        // DbSets
        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }
        public DbSet<ProductVideo> ProductVideos { get; set; }
        public DbSet<Chat> Chats { get; set; }
        public DbSet<CommunityPost> CommunityPosts { get; set; }
        public DbSet<CommunityComment> CommunityComments { get; set; }
        public DbSet<PostVote> PostVotes { get; set; }
        public DbSet<CommentVote> CommentVotes { get; set; }
        public DbSet<Auction> Auctions { get; set; }
        public DbSet<Bid> Bids { get; set; }
        public DbSet<SupportTicket> SupportTickets { get; set; }
        public DbSet<SupportMessage> SupportMessages { get; set; }
        public DbSet<Notification> Notifications { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User configurations
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(e => e.Email).IsUnique();
                entity.Property(e => e.Email).IsRequired();
            });

            // Chat configurations
            modelBuilder.Entity<Chat>(entity =>
            {
                entity.HasOne(c => c.Sender)
                    .WithMany(u => u.SentChats)
                    .HasForeignKey(c => c.SenderId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(c => c.Receiver)
                    .WithMany(u => u.ReceivedChats)
                    .HasForeignKey(c => c.ReceiverId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Product configurations
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasOne(p => p.Seller)
                    .WithMany(u => u.Products)
                    .HasForeignKey(p => p.SellerId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Community configurations
            modelBuilder.Entity<CommunityComment>(entity =>
            {
                entity.HasOne(c => c.ParentComment)
                    .WithMany(c => c.Replies)
                    .HasForeignKey(c => c.ParentCommentId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Voting configurations
            modelBuilder.Entity<PostVote>(entity =>
            {
                entity.HasIndex(e => new { e.PostId, e.UserId }).IsUnique();
            });

            modelBuilder.Entity<CommentVote>(entity =>
            {
                entity.HasIndex(e => new { e.CommentId, e.UserId }).IsUnique();
            });

            // Auction configurations
            modelBuilder.Entity<Auction>(entity =>
            {
                entity.HasOne(a => a.WinningBidder)
                    .WithMany()
                    .HasForeignKey(a => a.WinningBidderId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(a => a.Product)
                    .WithOne(p => p.Auction)
                    .HasForeignKey<Auction>(a => a.ProductId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Support configurations
            modelBuilder.Entity<SupportTicket>(entity =>
            {
                entity.HasOne(s => s.AssignedTo)
                    .WithMany()
                    .HasForeignKey(s => s.AssignedToId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // Seed initial data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed Categories
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Goats", Description = "Various goat breeds", CreatedAt = DateTime.UtcNow },
                new Category { Id = 2, Name = "Sheep", Description = "Various sheep breeds", CreatedAt = DateTime.UtcNow },
                new Category { Id = 3, Name = "Cattle", Description = "Cows and bulls", CreatedAt = DateTime.UtcNow },
                new Category { Id = 4, Name = "Poultry", Description = "Chickens, ducks, geese", CreatedAt = DateTime.UtcNow },
                new Category { Id = 5, Name = "Pigs", Description = "Various pig breeds", CreatedAt = DateTime.UtcNow }
            );

            // Seed Admin User
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    FirstName = "System",
                    LastName = "Administrator",
                    Email = "admin@livestockmarketplace.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"), // Change this in production
                    Role = UserRole.Admin,
                    IsActive = true,
                    IsEmailVerified = true,
                    CreatedAt = DateTime.UtcNow
                }
            );
        }
    }
}
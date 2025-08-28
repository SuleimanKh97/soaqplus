using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace LivestockMarketplace.Api.Data
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<LivestockMarketplaceContext>
    {
        public LivestockMarketplaceContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<LivestockMarketplaceContext>();
            
            // Use the PostgreSQL connection string
            var connectionString = "Host=dpg-d2o8qiripnbc73beske0-a.frankfurt-postgres.render.com;Database=halasoaq;Username=halasoaq_user;Password=QBzAoKJTrCzQ6pOa7VhNVwBgXwehcGJH;SSL Mode=Require;Trust Server Certificate=true";
            optionsBuilder.UseNpgsql(connectionString);

            return new LivestockMarketplaceContext(optionsBuilder.Options);
        }
    }
}
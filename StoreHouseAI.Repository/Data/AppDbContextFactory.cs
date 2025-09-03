using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace StoreHouseAI.Infrastructure.Data
{
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

            optionsBuilder.UseSqlServer(
                "Server=DESKTOP-TA0HG5S;Database=StoreHouseAI;Trusted_Connection=True;TrustServerCertificate=True;",
                sql => sql.MigrationsAssembly("StoreHouseAI.Infrastructure")
            );

            return new AppDbContext(optionsBuilder.Options);
        }
    }
}

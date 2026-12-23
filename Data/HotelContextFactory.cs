using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Hotel_1.Data
{
    public class HotelContextFactory : IDesignTimeDbContextFactory<HotelContext>
    {
        public static string ConnectionString =
            "Host=localhost;Port=5432;Database=HotelDB;Username=postgres;Password=postgres";

        public HotelContext CreateDbContext(string[] args)
        {
            var options = new DbContextOptionsBuilder<HotelContext>();
            options.UseNpgsql(ConnectionString);
            return new HotelContext(options.Options);
        }
    }
}
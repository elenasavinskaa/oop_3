using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Hotel_1.Repositories;
using Hotel_1.Data;
using Serilog;

namespace Hotel_1.Infrastructure
{
    public class Container
    {
        public static ServiceProvider Create()
        {
            var services = new ServiceCollection();

            services.AddDbContextFactory<HotelContext>(options =>
                options.UseNpgsql(HotelContextFactory.ConnectionString));

            services.AddLogging(logging =>
                logging.AddSerilog(Log.Logger, dispose: false));

            services.AddTransient<IRoomCategoryRepository, RoomCategoryRepository>();
            services.AddTransient<IRoomRepository, RoomRepository>();
            services.AddTransient<IGuestRepository, GuestRepository>();
            services.AddTransient<IStayRepository, StayRepository>();
            services.AddTransient<HotelTransaction>();

            return services.BuildServiceProvider();
        }
    }
}
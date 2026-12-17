using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.Extensions.DependencyInjection;
using Hotel_1.Repositories;

namespace Hotel_1.Infrastructure
{
    public class Container
    {
        public static ServiceProvider Create()
        {
            var services = new ServiceCollection();

            services.AddSingleton<IRoomCategoryRepository, RoomCategoryRepository>();
            services.AddSingleton<IRoomRepository, RoomRepository>();
            services.AddSingleton<IGuestRepository, GuestRepository>();
            services.AddSingleton<IStayRepository, StayRepository>();

            return services.BuildServiceProvider();
        }
    }
}

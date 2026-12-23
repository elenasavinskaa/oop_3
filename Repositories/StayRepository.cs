using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Hotel_1.Models;
using Hotel_1.Data;

namespace Hotel_1.Repositories
{
    public class StayRepository : IStayRepository
    {
        private readonly IDbContextFactory<HotelContext> factory;
        private readonly ILogger<StayRepository> logger;

        public StayRepository(
            IDbContextFactory<HotelContext> factory,
            ILogger<StayRepository> logger)
        {
            this.factory = factory;
            this.logger = logger;
        }

        public List<Stay> GetAll()
        {
            using var db = factory.CreateDbContext();

            var stays = db.Stays.ToList();

            logger.LogInformation(
                "Получен список проживаний. Количество: {Count}",
                stays.Count);

            return stays;
        }

        public bool Add(Stay item)
        {
            if (item == null)
                return false;

            try
            {
                using var db = factory.CreateDbContext();
                db.Stays.Add(item);
                db.SaveChanges();

                logger.LogInformation(
                    "Добавлено проживание с ID {Id}",
                    item.StayId);

                return true;
            }
            catch (DbUpdateException ex)
            {
                logger.LogError(
                    ex,
                    "Ошибка при добавлении проживания");

                return false;
            }
        }
    }
}
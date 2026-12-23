using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Hotel_1.Models;
using Hotel_1.Data;

namespace Hotel_1.Repositories
{
    public class GuestRepository : IGuestRepository
    {
        private readonly IDbContextFactory<HotelContext> factory;
        private readonly ILogger<GuestRepository> logger;

        public GuestRepository(
            IDbContextFactory<HotelContext> factory,
            ILogger<GuestRepository> logger)
        {
            this.factory = factory;
            this.logger = logger;
        }

        public List<Guest> GetAll()
        {
            using var db = factory.CreateDbContext();

            var guests = db.Guests.ToList();

            logger.LogInformation(
                "Получен список гостей. Количество: {Count}",
                guests.Count);

            return guests;
        }

        public bool Add(Guest item)
        {
            if (item == null)
                return false;

            try
            {
                using var db = factory.CreateDbContext();
                db.Guests.Add(item);
                db.SaveChanges();

                logger.LogInformation(
                    "Добавлен гость с ID {Id}",
                    item.GuestId);

                return true;
            }
            catch (DbUpdateException ex)
            {
                logger.LogError(
                    ex,
                    "Ошибка при добавлении гостя");

                return false;
            }
        }

        public bool Update(Guest item)
        {
            if (item == null)
                return false;

            try
            {
                using var db = factory.CreateDbContext();
                db.Guests.Update(item);
                db.SaveChanges();

                logger.LogInformation(
                    "Изменён гость с ID {Id}",
                    item.GuestId);

                return true;
            }
            catch (DbUpdateException ex)
            {
                logger.LogError(
                    ex,
                    "Ошибка при изменении гостя с ID {Id}",
                    item.GuestId);

                return false;
            }
        }

        public bool Delete(int id)
        {
            using var db = factory.CreateDbContext();

            var item = db.Guests.Find(id);

            if (item == null)
            {
                logger.LogWarning(
                    "Гость с ID {Id} не найден",
                    id);

                return false;
            }

            try
            {
                db.Guests.Remove(item);
                db.SaveChanges();

                logger.LogInformation(
                    "Удалён гость с ID {Id}",
                    id);

                return true;
            }
            catch (DbUpdateException ex)
            {
                logger.LogError(
                    ex,
                    "Ошибка при удалении гостя с ID {Id}",
                    id);

                return false;
            }
        }
    }
}
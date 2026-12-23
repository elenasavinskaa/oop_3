using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Hotel_1.Models;
using Hotel_1.Data;

namespace Hotel_1.Repositories
{
    public class RoomRepository : IRoomRepository
    {
        private readonly IDbContextFactory<HotelContext> factory;
        private readonly ILogger<RoomRepository> logger;

        public RoomRepository(
            IDbContextFactory<HotelContext> factory,
            ILogger<RoomRepository> logger)
        {
            this.factory = factory;
            this.logger = logger;
        }

        public List<Room> GetAll()
        {
            using var db = factory.CreateDbContext();

            var rooms = db.Rooms.ToList();

            logger.LogInformation(
                "Получен список номеров. Количество: {Count}",
                rooms.Count);

            return rooms;
        }

        public bool Add(Room item)
        {
            if (item == null)
                return false;

            try
            {
                using var db = factory.CreateDbContext();
                db.Rooms.Add(item);
                db.SaveChanges();

                logger.LogInformation(
                    "Добавлен номер с ID {Id}",
                    item.RoomId);

                return true;
            }
            catch (DbUpdateException ex)
            {
                logger.LogError(
                    ex,
                    "Ошибка при добавлении номера");

                return false;
            }
        }

        public bool Update(Room item)
        {
            if (item == null)
                return false;

            try
            {
                using var db = factory.CreateDbContext();
                db.Rooms.Update(item);
                db.SaveChanges();

                logger.LogInformation(
                    "Изменён номер с ID {Id}",
                    item.RoomId);

                return true;
            }
            catch (DbUpdateException ex)
            {
                logger.LogError(
                    ex,
                    "Ошибка при изменении номера с ID {Id}",
                    item.RoomId);

                return false;
            }
        }

        public bool Delete(int id)
        {
            using var db = factory.CreateDbContext();

            var item = db.Rooms.Find(id);

            if (item == null)
            {
                logger.LogWarning(
                    "Номер с ID {Id} не найден",
                    id);

                return false;
            }

            try
            {
                db.Rooms.Remove(item);
                db.SaveChanges();

                logger.LogInformation(
                    "Удалён номер с ID {Id}",
                    id);

                return true;
            }
            catch (DbUpdateException ex)
            {
                logger.LogError(
                    ex,
                    "Ошибка при удалении номера с ID {Id}",
                    id);

                return false;
            }
        }
    }
}
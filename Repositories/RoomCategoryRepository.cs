using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Hotel_1.Models;
using Hotel_1.Data;

namespace Hotel_1.Repositories
{
    public class RoomCategoryRepository : IRoomCategoryRepository
    {
        private readonly IDbContextFactory<HotelContext> factory;
        private readonly ILogger<RoomCategoryRepository> logger;

        public RoomCategoryRepository(
            IDbContextFactory<HotelContext> factory,
            ILogger<RoomCategoryRepository> logger)
        {
            this.factory = factory;
            this.logger = logger;
        }

        public List<RoomCategory> GetAll()
        {
            using var db = factory.CreateDbContext();

            var categories = db.RoomCategories.ToList();

            logger.LogInformation(
                "Получен список категорий номеров. Количество: {Count}",
                categories.Count);

            return categories;
        }

        public bool Add(RoomCategory item)
        {
            if (item == null)
                return false;

            try
            {
                using var db = factory.CreateDbContext();
                db.RoomCategories.Add(item);
                db.SaveChanges();

                logger.LogInformation(
                    "Добавлена категория номера с ID {Id}",
                    item.CategoryId);

                return true;
            }
            catch (DbUpdateException ex)
            {
                logger.LogError(
                    ex,
                    "Ошибка при добавлении категории номера");

                return false;
            }
        }

        public bool Update(RoomCategory item)
        {
            if (item == null)
                return false;

            try
            {
                using var db = factory.CreateDbContext();
                db.RoomCategories.Update(item);
                db.SaveChanges();

                logger.LogInformation(
                    "Изменена категория номера с ID {Id}",
                    item.CategoryId);

                return true;
            }
            catch (DbUpdateException ex)
            {
                logger.LogError(
                    ex,
                    "Ошибка при изменении категории номера с ID {Id}",
                    item.CategoryId);

                return false;
            }
        }

        public bool Delete(int id)
        {
            using var db = factory.CreateDbContext();

            var item = db.RoomCategories.Find(id);

            if (item == null)
            {
                logger.LogWarning(
                    "Категория номера с ID {Id} не найдена",
                    id);

                return false;
            }

            try
            {
                db.RoomCategories.Remove(item);
                db.SaveChanges();

                logger.LogInformation(
                    "Удалена категория номера с ID {Id}",
                    id);

                return true;
            }
            catch (DbUpdateException ex)
            {
                logger.LogError(
                    ex,
                    "Ошибка при удалении категории номера с ID {Id}",
                    id);

                return false;
            }
        }
    }
}
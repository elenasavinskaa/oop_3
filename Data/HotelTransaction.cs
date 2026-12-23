using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Hotel_1.Data
{
    public class HotelTransaction
    {
        private readonly IDbContextFactory<HotelContext> factory;
        private readonly ILogger<HotelTransaction> logger;

        public HotelTransaction(
            IDbContextFactory<HotelContext> factory,
            ILogger<HotelTransaction> logger)
        {
            this.factory = factory;
            this.logger = logger;
        }

        public bool Run(Action<HotelContext> action)
        {
            using var db = factory.CreateDbContext();
            using var transaction = db.Database.BeginTransaction();

            try
            {
                logger.LogInformation("Начало транзакции");

                action(db);

                db.SaveChanges();
                transaction.Commit();

                logger.LogInformation("Транзакция успешно выполнена");

                return true;
            }
            catch (Exception ex)
            {
                transaction.Rollback();

                logger.LogError(ex, "Ошибка транзакции. Изменения отменены");

                return false;
            }
        }
    }
}
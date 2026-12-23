using System;
using System.Windows.Forms;
using Hotel_1.Forms;
using Hotel_1.Infrastructure;
using Serilog;

namespace Hotel_1
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Information()
                .WriteTo.File(
                    "Logs/log-.txt",
                    rollingInterval: RollingInterval.Day)
                .CreateLogger();

            try
            {
                Log.Information("Приложение запущено");

                var provider = Container.Create();

                Application.Run(new MainForm(provider));

                Log.Information("Приложение закрыто");
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Ошибка приложения");

                MessageBox.Show(
                    "Произошла ошибка. Подробности записаны в журнал."
                );
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }
    }
}
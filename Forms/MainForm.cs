using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using Hotel_1.Repositories;

namespace Hotel_1.Forms
{
    public class MainForm : Form
    {
        private ServiceProvider provider;

        public MainForm(ServiceProvider provider)
        {
            this.provider = provider;

            Text = "Учёт в гостинице";
            Width = 900;
            Height = 600;
            StartPosition = FormStartPosition.CenterScreen;

            MenuStrip menu = new MenuStrip();

            ToolStripMenuItem справочники = new ToolStripMenuItem("Справочники");
            ToolStripMenuItem операции = new ToolStripMenuItem("Операции");
            ToolStripMenuItem отчёты = new ToolStripMenuItem("Отчёты");

            справочники.DropDownItems.Add("Категории номеров", null,
                (s, e) => OpenForm(new RoomCategoryForm(
                    provider.GetRequiredService<IRoomCategoryRepository>())));

            справочники.DropDownItems.Add("Номера", null,
                (s, e) => OpenForm(new RoomForm(
                    provider.GetRequiredService<IRoomRepository>())));

            справочники.DropDownItems.Add("Гости", null,
                (s, e) => OpenForm(new GuestForm(
                    provider.GetRequiredService<IGuestRepository>())));

            операции.DropDownItems.Add("Проживание", null,
                (s, e) => OpenForm(new StayForm(
                    provider.GetRequiredService<IStayRepository>(),
                    provider.GetRequiredService<IGuestRepository>(),
                    provider.GetRequiredService<IRoomRepository>())));

            menu.Items.Add(справочники);
            menu.Items.Add(операции);
            menu.Items.Add(отчёты);

            MainMenuStrip = menu;
            Controls.Add(menu);
        }

        private void OpenForm(Form form)
        {
            form.ShowDialog();
        }
    }
}
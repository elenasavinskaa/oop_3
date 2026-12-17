using System;
using System.Linq;
using System.Windows.Forms;
using Hotel_1.Repositories;
using Hotel_1.Models;
using Hotel_1.Enums;

namespace Hotel_1.Forms
{
    public class RoomForm : Form
    {
        private IRoomRepository repository;
        private DataGridView table;

        public RoomForm(IRoomRepository repository)
        {
            this.repository = repository;

            Text = "Номера";
            Width = 700;
            Height = 450;
            StartPosition = FormStartPosition.CenterScreen;

            table = new DataGridView();
            table.Dock = DockStyle.Top;
            table.Height = 330;
            table.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            table.ReadOnly = true;
            table.AllowUserToAddRows = false;
            table.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            table.MultiSelect = false;

            Controls.Add(table);

            UpdateTable();
            table.CellFormatting += Table_CellFormatting;

            Button add = new Button();
            add.Text = "Добавить";
            add.SetBounds(10, 350, 120, 35);
            add.Click += Add_Click;

            Button edit = new Button();
            edit.Text = "Изменить";
            edit.SetBounds(150, 350, 120, 35);
            edit.Click += Edit_Click;

            Button delete = new Button();
            delete.Text = "Удалить";
            delete.SetBounds(290, 350, 120, 35);
            delete.Click += Delete_Click;

            Controls.Add(add);
            Controls.Add(edit);
            Controls.Add(delete);
        }

        private void UpdateTable()
        {
            table.DataSource = null;
            table.DataSource = repository.GetAll();

            table.Columns["RoomId"].HeaderText = "Код номера";
            table.Columns["RoomNumber"].HeaderText = "Номер";
            table.Columns["CategoryId"].HeaderText = "Код категории";
            table.Columns["Floor"].HeaderText = "Этаж";
            table.Columns["Amenities"].HeaderText = "Удобства";
        }

        private void Add_Click(object sender, EventArgs e)
        {
            int newId = repository.GetAll().Count == 0
                ? 1
                : repository.GetAll().Max(x => x.RoomId) + 1;

            RoomEditForm form = new RoomEditForm(newId);

            if (form.ShowDialog() == DialogResult.OK)
            {
                repository.Add(form.Result);
                UpdateTable();
            }
        }

        private void Edit_Click(object sender, EventArgs e)
        {
            if (table.CurrentRow == null)
            {
                MessageBox.Show("Выберите номер");
                return;
            }

            Room item = (Room)table.CurrentRow.DataBoundItem;

            RoomEditForm form = new RoomEditForm(item.RoomId, item);

            if (form.ShowDialog() == DialogResult.OK)
            {
                repository.Update(form.Result);
                UpdateTable();
            }
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            if (table.CurrentRow == null)
            {
                MessageBox.Show("Выберите номер");
                return;
            }

            Room item = (Room)table.CurrentRow.DataBoundItem;

            DialogResult result = MessageBox.Show(
                "Удалить выбранный номер?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                repository.Delete(item.RoomId);
                UpdateTable();
            }
        }
        private void Table_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.Value == null)
                return;

            string value = e.Value.ToString();

            if (table.Columns[e.ColumnIndex].Name == "Floor")
            {
                switch (value)
                {
                    case "First":
                        e.Value = "Первый";
                        break;
                    case "Second":
                        e.Value = "Второй";
                        break;
                    case "Third":
                        e.Value = "Третий";
                        break;
                    case "Fourth":
                        e.Value = "Четвёртый";
                        break;
                    case "Fifth":
                        e.Value = "Пятый";
                        break;
                }

                e.FormattingApplied = true;
            }

            if (table.Columns[e.ColumnIndex].Name == "Amenities")
            {
                string result = "";

                RoomAmenities amenities = (RoomAmenities)e.Value;

                if (amenities.HasFlag(RoomAmenities.WiFi))
                    result += "Wi-Fi, ";

                if (amenities.HasFlag(RoomAmenities.TV))
                    result += "Телевизор, ";

                if (amenities.HasFlag(RoomAmenities.AirConditioning))
                    result += "Кондиционер, ";

                if (amenities.HasFlag(RoomAmenities.Refrigerator))
                    result += "Холодильник, ";

                if (result == "")
                    result = "Нет";

                else
                    result = result.TrimEnd(',', ' ');

                e.Value = result;
                e.FormattingApplied = true;
            }
        }
    }
}

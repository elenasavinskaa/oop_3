using System;
using System.Linq;
using System.Windows.Forms;
using Hotel_1.Repositories;
using Hotel_1.Models;

namespace Hotel_1.Forms
{
    public class RoomCategoryForm : Form
    {
        private IRoomCategoryRepository repository;
        private DataGridView table;

        public RoomCategoryForm(IRoomCategoryRepository repository)
        {
            this.repository = repository;

            Text = "Категории номеров";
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
            table.Columns["CategoryId"].HeaderText = "Код категории";
            table.Columns["Name"].HeaderText = "Название";
            table.Columns["Capacity"].HeaderText = "Вместимость";
            table.Columns["PricePerNight"].HeaderText = "Цена за ночь";
        }

        private void Add_Click(object sender, EventArgs e)
        {
            int newId = repository.GetAll().Count == 0
                ? 1
                : repository.GetAll().Max(x => x.CategoryId) + 1;

            CategoryEditForm form = new CategoryEditForm(newId);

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
                MessageBox.Show("Выберите категорию");
                return;
            }

            RoomCategory item =
                (RoomCategory)table.CurrentRow.DataBoundItem;

            CategoryEditForm form =
                new CategoryEditForm(item.CategoryId, item);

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
                MessageBox.Show("Выберите категорию");
                return;
            }

            RoomCategory item =
                (RoomCategory)table.CurrentRow.DataBoundItem;

            DialogResult result = MessageBox.Show(
                "Удалить выбранную категорию?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                repository.Delete(item.CategoryId);
                UpdateTable();
            }
        }
    }
}
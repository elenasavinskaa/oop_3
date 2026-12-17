using System;
using System.Windows.Forms;
using Hotel_1.Models;

namespace Hotel_1.Forms
{
    public class CategoryEditForm : Form
    {
        private TextBox nameBox;
        private TextBox capacityBox;
        private TextBox priceBox;

        private RoomCategory category;
        private int id;

        public RoomCategory Result { get; private set; }

        public CategoryEditForm(int id, RoomCategory item = null)
        {
            this.id = id;
            category = item;

            Text = item == null ? "Добавить категорию" : "Изменить категорию";
            Width = 350;
            Height = 300;
            StartPosition = FormStartPosition.CenterParent;

            Label nameLabel = new Label();
            nameLabel.Text = "Название:";
            nameLabel.SetBounds(20, 20, 120, 25);

            nameBox = new TextBox();
            nameBox.SetBounds(150, 20, 150, 25);

            Label capacityLabel = new Label();
            capacityLabel.Text = "Вместимость:";
            capacityLabel.SetBounds(20, 60, 120, 25);

            capacityBox = new TextBox();
            capacityBox.SetBounds(150, 60, 150, 25);

            Label priceLabel = new Label();
            priceLabel.Text = "Цена за ночь:";
            priceLabel.SetBounds(20, 100, 120, 25);

            priceBox = new TextBox();
            priceBox.SetBounds(150, 100, 150, 25);

            Button save = new Button();
            save.Text = "Сохранить";
            save.SetBounds(100, 160, 120, 35);
            save.Click += Save_Click;

            Controls.Add(nameLabel);
            Controls.Add(nameBox);
            Controls.Add(capacityLabel);
            Controls.Add(capacityBox);
            Controls.Add(priceLabel);
            Controls.Add(priceBox);
            Controls.Add(save);

            if (item != null)
            {
                nameBox.Text = item.Name;
                capacityBox.Text = item.Capacity.ToString();
                priceBox.Text = item.PricePerNight.ToString();
            }
        }

        private void Save_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(nameBox.Text) ||
                string.IsNullOrWhiteSpace(capacityBox.Text) ||
                string.IsNullOrWhiteSpace(priceBox.Text))
            {
                MessageBox.Show("Заполните все поля");
                return;
            }

            if (!int.TryParse(capacityBox.Text, out int capacity) ||
                !decimal.TryParse(priceBox.Text, out decimal price) ||
                capacity <= 0 || price < 0)
            {
                MessageBox.Show("Проверьте введённые данные");
                return;
            }

            try
            {
                int newId = category == null ? id : category.CategoryId;

                Result = RoomCategory.Create(newId, nameBox.Text, capacity, price);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
using System;
using System.Windows.Forms;
using Hotel_1.Models;

namespace Hotel_1.Forms
{
    public class GuestEditForm : Form
    {
        private TextBox nameBox;
        private TextBox passportBox;
        private TextBox phoneBox;

        private Guest guest;
        private int id;

        public Guest Result { get; private set; }

        public GuestEditForm(int id, Guest item = null)
        {
            this.id = id;
            guest = item;

            Text = item == null ? "Добавить гостя" : "Изменить гостя";
            Width = 370;
            Height = 300;
            StartPosition = FormStartPosition.CenterParent;

            Label nameLabel = new Label();
            nameLabel.Text = "ФИО:";
            nameLabel.SetBounds(20, 20, 120, 25);

            nameBox = new TextBox();
            nameBox.SetBounds(150, 20, 180, 25);

            Label passportLabel = new Label();
            passportLabel.Text = "Паспорт:";
            passportLabel.SetBounds(20, 60, 120, 25);

            passportBox = new TextBox();
            passportBox.SetBounds(150, 60, 180, 25);

            Label phoneLabel = new Label();
            phoneLabel.Text = "Телефон:";
            phoneLabel.SetBounds(20, 100, 120, 25);

            phoneBox = new TextBox();
            phoneBox.SetBounds(150, 100, 180, 25);

            Button save = new Button();
            save.Text = "Сохранить";
            save.SetBounds(110, 160, 120, 35);
            save.Click += Save_Click;

            Controls.Add(nameLabel);
            Controls.Add(nameBox);
            Controls.Add(passportLabel);
            Controls.Add(passportBox);
            Controls.Add(phoneLabel);
            Controls.Add(phoneBox);
            Controls.Add(save);

            if (item != null)
            {
                nameBox.Text = item.FullName;
                passportBox.Text = item.PassportNumber;
                phoneBox.Text = item.Phone;
            }
        }

        private void Save_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(nameBox.Text) ||
                string.IsNullOrWhiteSpace(passportBox.Text) ||
                string.IsNullOrWhiteSpace(phoneBox.Text))
            {
                MessageBox.Show("Заполните все поля");
                return;
            }

            try
            {
                int newId = guest == null ? id : guest.GuestId;

                Result = Guest.Create(
                    newId,
                    nameBox.Text,
                    passportBox.Text,
                    phoneBox.Text);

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
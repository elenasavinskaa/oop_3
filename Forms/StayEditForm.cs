using System;
using System.Windows.Forms;
using Hotel_1.Models;
using Hotel_1.Repositories;

namespace Hotel_1.Forms
{
    public class StayEditForm : Form
    {
        private ComboBox guestBox;
        private ComboBox roomBox;
        private DateTimePicker checkInBox;
        private DateTimePicker checkOutBox;
        private TextBox sumBox;

        private int id;

        public Stay Result { get; private set; }

        public StayEditForm(
            int id,
            IGuestRepository guestRepository,
            IRoomRepository roomRepository)
        {
            this.id = id;

            Text = "Добавить проживание";
            Width = 400;
            Height = 350;
            StartPosition = FormStartPosition.CenterScreen;

            Label guestLabel = new Label();
            guestLabel.Text = "Гость:";
            guestLabel.SetBounds(20, 20, 120, 25);

            guestBox = new ComboBox();
            guestBox.SetBounds(150, 20, 200, 25);
            guestBox.DropDownStyle = ComboBoxStyle.DropDownList;
            guestBox.DataSource = guestRepository.GetAll();
            guestBox.DisplayMember = "FullName";

            Label roomLabel = new Label();
            roomLabel.Text = "Номер комнаты:";
            roomLabel.SetBounds(20, 60, 120, 25);

            roomBox = new ComboBox();
            roomBox.SetBounds(150, 60, 200, 25);
            roomBox.DropDownStyle = ComboBoxStyle.DropDownList;
            roomBox.DataSource = roomRepository.GetAll();
            roomBox.DisplayMember = "RoomNumber";

            Label checkInLabel = new Label();
            checkInLabel.Text = "Дата заезда:";
            checkInLabel.SetBounds(20, 100, 120, 25);

            checkInBox = new DateTimePicker();
            checkInBox.SetBounds(150, 100, 200, 25);
            checkInBox.Format = DateTimePickerFormat.Short;

            Label checkOutLabel = new Label();
            checkOutLabel.Text = "Дата выезда:";
            checkOutLabel.SetBounds(20, 140, 120, 25);

            checkOutBox = new DateTimePicker();
            checkOutBox.SetBounds(150, 140, 200, 25);
            checkOutBox.Format = DateTimePickerFormat.Short;
            checkOutBox.Value = DateTime.Today.AddDays(1);

            Label sumLabel = new Label();
            sumLabel.Text = "Общая сумма:";
            sumLabel.SetBounds(20, 180, 120, 25);

            sumBox = new TextBox();
            sumBox.SetBounds(150, 180, 200, 25);

            Button save = new Button();
            save.Text = "Сохранить";
            save.SetBounds(130, 230, 120, 35);
            save.Click += Save_Click;

            Controls.Add(guestLabel);
            Controls.Add(guestBox);
            Controls.Add(roomLabel);
            Controls.Add(roomBox);
            Controls.Add(checkInLabel);
            Controls.Add(checkInBox);
            Controls.Add(checkOutLabel);
            Controls.Add(checkOutBox);
            Controls.Add(sumLabel);
            Controls.Add(sumBox);
            Controls.Add(save);
        }

        private void Save_Click(object sender, EventArgs e)
        {
            if (guestBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите гостя");
                return;
            }

            if (roomBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите номер комнаты");
                return;
            }

            if (!decimal.TryParse(sumBox.Text, out decimal sum))
            {
                MessageBox.Show("Введите правильную сумму");
                return;
            }

            if (sum < 0)
            {
                MessageBox.Show("Сумма не может быть отрицательной");
                return;
            }

            Guest guest = (Guest)guestBox.SelectedItem;
            Room room = (Room)roomBox.SelectedItem;

            try
            {
                Result = Stay.Create(
                    id,
                    guest.GuestId,
                    room.RoomId,
                    checkInBox.Value,
                    checkOutBox.Value,
                    sum);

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
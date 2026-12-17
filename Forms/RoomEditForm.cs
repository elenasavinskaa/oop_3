using System;
using System.Windows.Forms;
using Hotel_1.Models;
using Hotel_1.Enums;

namespace Hotel_1.Forms
{
    public class RoomEditForm : Form
    {
        private TextBox numberBox;
        private ComboBox floorBox;
        private CheckedListBox amenitiesBox;

        private Room room;
        private int id;

        public Room Result { get; private set; }

        public RoomEditForm(int id, Room item = null)
        {
            this.id = id;
            room = item;

            Text = item == null ? "Добавить номер" : "Изменить номер";
            Width = 380;
            Height = 430;
            StartPosition = FormStartPosition.CenterParent;

            Label numberLabel = new Label();
            numberLabel.Text = "Номер комнаты:";
            numberLabel.SetBounds(20, 20, 120, 25);

            numberBox = new TextBox();
            numberBox.SetBounds(150, 20, 180, 25);

            Label floorLabel = new Label();
            floorLabel.Text = "Этаж:";
            floorLabel.SetBounds(20, 100, 120, 25);

            floorBox = new ComboBox();
            floorBox.SetBounds(150, 100, 180, 25);
            floorBox.DropDownStyle = ComboBoxStyle.DropDownList;
            floorBox.Items.AddRange(new object[]
            {
                "Первый",
                "Второй",
                "Третий",
                "Четвёртый",
                "Пятый"
            });

            Label amenitiesLabel = new Label();

            amenitiesLabel.Text = "Удобства:";
            amenitiesLabel.SetBounds(20, 140, 120, 25);

            amenitiesBox = new CheckedListBox();
            amenitiesBox.SetBounds(150, 140, 180, 120);
            amenitiesBox.Items.Add("Wi-Fi");
            amenitiesBox.Items.Add("Телевизор");
            amenitiesBox.Items.Add("Кондиционер");
            amenitiesBox.Items.Add("Холодильник");

            Button save = new Button();
            save.Text = "Сохранить";
            save.SetBounds(120, 300, 120, 35);
            save.Click += Save_Click;

            Controls.Add(numberLabel);
            Controls.Add(numberBox);
            Controls.Add(floorLabel);
            Controls.Add(floorBox);
            Controls.Add(amenitiesLabel);
            Controls.Add(amenitiesBox);
            Controls.Add(save);

            if (item != null)
            {
                numberBox.Text = item.RoomNumber;
                floorBox.SelectedIndex = (int)item.Floor;

                amenitiesBox.SetItemChecked(0,
                    item.Amenities.HasFlag(RoomAmenities.WiFi));
                amenitiesBox.SetItemChecked(1,
                    item.Amenities.HasFlag(RoomAmenities.TV));
                amenitiesBox.SetItemChecked(2,
                    item.Amenities.HasFlag(RoomAmenities.AirConditioning));
                amenitiesBox.SetItemChecked(3,
                    item.Amenities.HasFlag(RoomAmenities.Refrigerator));
            }
        }

        private void Save_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(numberBox.Text))
            {
                MessageBox.Show("Заполните все поля");
                return;
            }

            if (floorBox.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите этаж");
                return;
            }

            int categoryId = room == null ? 1 : room.CategoryId;

            RoomAmenities amenities = RoomAmenities.None;

            if (amenitiesBox.GetItemChecked(0))
                amenities |= RoomAmenities.WiFi;

            if (amenitiesBox.GetItemChecked(1))
                amenities |= RoomAmenities.TV;

            if (amenitiesBox.GetItemChecked(2))
                amenities |= RoomAmenities.AirConditioning;

            if (amenitiesBox.GetItemChecked(3))
                amenities |= RoomAmenities.Refrigerator;

            try
            {
                int newId = room == null ? id : room.RoomId;
                Result = Room.Create(
                    newId,
                    numberBox.Text,
                    categoryId,
                    (RoomFloor)floorBox.SelectedIndex,
                    amenities);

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
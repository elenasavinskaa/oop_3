using System;
using System.Linq;
using System.Windows.Forms;
using Hotel_1.Repositories;
using Hotel_1.Models;

namespace Hotel_1.Forms
{
    public class StayForm : Form
    {
        private IStayRepository repository;
        private IGuestRepository guestRepository;
        private IRoomRepository roomRepository;
        private DataGridView table;

        public StayForm(
            IStayRepository repository,
            IGuestRepository guestRepository,
            IRoomRepository roomRepository)
        {
            this.repository = repository;
            this.guestRepository = guestRepository;
            this.roomRepository = roomRepository;

            Text = "Проживание";
            Width = 800;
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
            add.Text = "Добавить проживание";
            add.SetBounds(10, 350, 180, 35);
            add.Click += Add_Click;

            Controls.Add(add);
        }

        private void UpdateTable()
        {
            table.DataSource = null;
            table.DataSource = repository.GetAll();

            table.Columns["StayId"].HeaderText = "Код проживания";
            table.Columns["GuestId"].HeaderText = "Код гостя";
            table.Columns["RoomId"].HeaderText = "Код номера";
            table.Columns["CheckInDate"].HeaderText = "Дата заезда";
            table.Columns["CheckOutDate"].HeaderText = "Дата выезда";
            table.Columns["TotalSum"].HeaderText = "Общая сумма";
        }

        private void Add_Click(object sender, EventArgs e)
        {
            if (guestRepository.GetAll().Count == 0)
            {
                MessageBox.Show("Сначала добавьте хотя бы одного гостя");
                return;
            }

            if (roomRepository.GetAll().Count == 0)
            {
                MessageBox.Show("Сначала добавьте хотя бы один номер");
                return;
            }

            int newId = repository.GetAll().Count == 0
                ? 1
                : repository.GetAll().Max(x => x.StayId) + 1;

            StayEditForm form = new StayEditForm(
                newId,
                guestRepository,
                roomRepository);

            if (form.ShowDialog() == DialogResult.OK)
            {
                repository.Add(form.Result);
                UpdateTable();
            }
        }
    }
}
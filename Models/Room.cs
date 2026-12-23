using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Hotel_1.Enums;

namespace Hotel_1.Models
{
    public class Room
    {
        public int RoomId { get; private set; }
        public string RoomNumber { get; private set; } = string.Empty;
        public int CategoryId { get; private set; }
        public RoomFloor Floor { get; private set; }
        public RoomAmenities Amenities { get; private set; }

        private Room()
        {
        }

        private Room(int id, string number, int categoryId, RoomFloor floor, RoomAmenities amenities)
        {
            RoomId = id;
            RoomNumber = number;
            CategoryId = categoryId;
            Floor = floor;
            Amenities = amenities;
        }

        public static Room Create(int id, string number, int categoryId, RoomFloor floor, RoomAmenities amenities)
        {
            if (id <= 0)
                throw new System.ArgumentException("Неверный ID");

            if (string.IsNullOrWhiteSpace(number))
                throw new System.ArgumentException("Введите номер комнаты");

            if (categoryId <= 0)
                throw new System.ArgumentException("Неверная категория");

            if (!System.Enum.IsDefined(typeof(RoomFloor), floor))
                throw new System.ArgumentException("Неверный этаж");

            return new Room(id, number, categoryId, floor, amenities);
        }
    }
}

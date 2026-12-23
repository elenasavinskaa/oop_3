using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel_1.Models
{
    public class RoomCategory
    {
        public int CategoryId { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public int Capacity { get; private set; }
        public decimal PricePerNight { get; private set; }

        private RoomCategory()
        {
        }

        private RoomCategory(int id, string name, int capacity, decimal price)
        {
            CategoryId = id;
            Name = name;
            Capacity = capacity;
            PricePerNight = price;
        }

        public static RoomCategory Create(int id, string name, int capacity, decimal price)
        {
            if (id <= 0)
                throw new System.ArgumentException("Неверный ID");

            if (string.IsNullOrWhiteSpace(name))
                throw new System.ArgumentException("Введите название");

            if (capacity <= 0)
                throw new System.ArgumentException("Неверная вместимость");

            if (price < 0)
                throw new System.ArgumentException("Неверная стоимость");

            return new RoomCategory(id, name, capacity, price);
        }
    }
}

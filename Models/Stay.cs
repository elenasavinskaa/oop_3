using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel_1.Models
{
    public class Stay
    {
        public int StayId { get; private set; }
        public int GuestId { get; private set; }
        public int RoomId { get; private set; }
        public System.DateTime CheckInDate { get; private set; }
        public System.DateTime CheckOutDate { get; private set; }
        public decimal TotalSum { get; private set; }

        private Stay()
        {
        }

        private Stay(int id, int guestId, int roomId, System.DateTime checkIn, System.DateTime checkOut, decimal sum)
        {
            StayId = id;
            GuestId = guestId;
            RoomId = roomId;
            CheckInDate = checkIn;
            CheckOutDate = checkOut;
            TotalSum = sum;
        }

        public static Stay Create(int id, int guestId, int roomId, System.DateTime checkIn, System.DateTime checkOut, decimal sum)
        {
            if(id <= 0 || guestId <= 0 || roomId <= 0)
            throw new System.ArgumentException("Неверный ID");

            if (checkOut <= checkIn)
                throw new System.ArgumentException("Неверные даты");

            if (sum < 0)
                throw new System.ArgumentException("Неверная сумма");

            return new Stay(id, guestId, roomId, checkIn, checkOut, sum);
        }
    }
}

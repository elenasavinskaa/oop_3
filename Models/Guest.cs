using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel_1.Models
{
    public class Guest
    {
        public int GuestId { get; private set; }
        public string FullName { get; private set; } = string.Empty;
        public string PassportNumber { get; private set; } = string.Empty;
        public string Phone { get; private set; } = string.Empty;
        public string Email { get; private set; } = string.Empty;

        private Guest()
        {
        }

        private Guest(int id, string name, string passport, string phone)
        {
            GuestId = id;
            FullName = name;
            PassportNumber = passport;
            Phone = phone;
        }

        public static Guest Create(int id, string name, string passport, string phone)
        {
            if (id <= 0)
                throw new System.ArgumentException("Неверный ID");

            if (string.IsNullOrWhiteSpace(name))
                throw new System.ArgumentException("Введите ФИО");

            if (string.IsNullOrWhiteSpace(passport))
                throw new System.ArgumentException("Введите номер паспорта");

            if (string.IsNullOrWhiteSpace(phone))
                throw new System.ArgumentException("Введите телефон");

            return new Guest(id, name, passport, phone);
        }
    }
}

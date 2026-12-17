using System.Collections.Generic;
using Hotel_1.Models;

namespace Hotel_1.Repositories
{
    public class GuestRepository : IGuestRepository
    {
        private List<Guest> items = new List<Guest>();

        public List<Guest> GetAll()
        {
            return items;
        }

        public bool Add(Guest item)
        {
            if (item == null)
                return false;

            if (items.Exists(x => x.GuestId == item.GuestId))
                return false;

            items.Add(item);
            return true;
        }

        public bool Update(Guest item)
        {
            int index = items.FindIndex(x => x.GuestId == item.GuestId);

            if (index == -1)
                return false;

            items[index] = item;
            return true;
        }

        public bool Delete(int id)
        {
            Guest item = items.Find(x => x.GuestId == id);

            if (item == null)
                return false;

            items.Remove(item);
            return true;
        }
    }
}
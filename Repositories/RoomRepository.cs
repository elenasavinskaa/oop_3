using System.Collections.Generic;
using Hotel_1.Models;

namespace Hotel_1.Repositories
{
    public class RoomRepository : IRoomRepository
    {
        private List<Room> items = new List<Room>();

        public List<Room> GetAll()
        {
            return items;
        }

        public bool Add(Room item)
        {
            if (item == null)
                return false;

            if (items.Exists(x => x.RoomId == item.RoomId))
                return false;

            items.Add(item);
            return true;
        }

        public bool Update(Room item)
        {
            int index = items.FindIndex(x => x.RoomId == item.RoomId);

            if (index == -1)
                return false;

            items[index] = item;
            return true;
        }

        public bool Delete(int id)
        {
            Room item = items.Find(x => x.RoomId == id);

            if (item == null)
                return false;

            items.Remove(item);
            return true;
        }
    }
}
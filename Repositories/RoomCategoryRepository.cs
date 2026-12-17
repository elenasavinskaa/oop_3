using System.Collections.Generic;
using Hotel_1.Models;

namespace Hotel_1.Repositories
{
    public class RoomCategoryRepository : IRoomCategoryRepository
    {
        private List<RoomCategory> items = new List<RoomCategory>();

        public List<RoomCategory> GetAll()
        {
            return items;
        }

        public bool Add(RoomCategory item)
        {
            if (item == null)
                return false;

            if (items.Exists(x => x.CategoryId == item.CategoryId))
                return false;

            items.Add(item);
            return true;
        }

        public bool Update(RoomCategory item)
        {
            int index = items.FindIndex(x => x.CategoryId == item.CategoryId);

            if (index == -1)
                return false;

            items[index] = item;
            return true;
        }

        public bool Delete(int id)
        {
            RoomCategory item = items.Find(x => x.CategoryId == id);

            if (item == null)
                return false;

            items.Remove(item);
            return true;
        }
    }
}
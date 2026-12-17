using System.Collections.Generic;
using Hotel_1.Models;

namespace Hotel_1.Repositories
{
    public class StayRepository : IStayRepository
    {
        private List<Stay> items = new List<Stay>();

        public List<Stay> GetAll()
        {
            return items;
        }

        public bool Add(Stay item)
        {
            if (item == null)
                return false;

            if (items.Exists(x => x.StayId == item.StayId))
                return false;

            items.Add(item);
            return true;
        }
    }
}
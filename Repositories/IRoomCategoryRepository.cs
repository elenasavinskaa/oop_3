using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Hotel_1.Models;

namespace Hotel_1.Repositories
{
    public interface IRoomCategoryRepository
    {
        List<RoomCategory> GetAll();
        bool Add(RoomCategory item);
        bool Update(RoomCategory item);
        bool Delete(int id);
    }
}

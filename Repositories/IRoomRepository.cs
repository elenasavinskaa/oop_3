using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Hotel_1.Models;

namespace Hotel_1.Repositories
{
    public interface IRoomRepository
    {
        List<Room> GetAll();
        bool Add(Room item);
        bool Update(Room item);
        bool Delete(int id);
    }
}

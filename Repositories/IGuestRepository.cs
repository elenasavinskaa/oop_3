using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Hotel_1.Models;

namespace Hotel_1.Repositories
{
    public interface IGuestRepository
    {
        List<Guest> GetAll();
        bool Add(Guest item);
        bool Update(Guest item);
        bool Delete(int id);
    }
}

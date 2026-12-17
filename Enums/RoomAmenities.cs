using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel_1.Enums
{
    [Flags]
    public enum RoomAmenities
    {
        None = 0,
        WiFi = 1,
        TV = 2,
        AirConditioning = 4,
        Refrigerator = 8
    }
}
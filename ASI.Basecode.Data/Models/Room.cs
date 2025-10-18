using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASI.Basecode.Data.Models
{
    public class Room
    {
        public int Id { get; set; }
        public string RoomName { get; set; } = string.Empty;
        public string FloorNumber    { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public string Amenities { get; set; } = string.Empty;
        public string CoverPhoto { get; set; } = string.Empty;
        public bool Available { get; set; }
    }
}

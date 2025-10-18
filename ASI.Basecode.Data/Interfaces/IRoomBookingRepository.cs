using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ASI.Basecode.Data.Models;

namespace ASI.Basecode.Data.Interfaces
{
    public interface IRoomBookingRepository
    {
        Task<IEnumerable<RoomBooking>> GetAllBookingsAsync();
        Task<RoomBooking?> GetBookingByIdAsync(int id);
        Task AddBookingAsync(RoomBooking booking);
        Task<bool> IsRoomAvailableAsync(int roomId, DateTime startTime, DateTime endTime);
    }
}

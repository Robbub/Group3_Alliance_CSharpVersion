using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ASI.Basecode.Data.Interfaces;
using ASI.Basecode.Data.Models;

namespace ASI.Basecode.Services.Manager
{
    public class RoomBookingService
    {
        private readonly IRoomBookingRepository _repository;

        public RoomBookingService(IRoomBookingRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> BookRoomAsync(RoomBooking booking)
        {
            bool available = await _repository.IsRoomAvailableAsync(
                booking.RoomId, booking.StartTime, booking.EndTime);

            if (!available) return false;

            await _repository.AddBookingAsync(booking);
            return true;
        }

        public Task<IEnumerable<RoomBooking>> GetAllBookingsAsync()
        {
            return _repository.GetAllBookingsAsync();
        }
    }
}

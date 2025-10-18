using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ASI.Basecode.Data.Interfaces;
using ASI.Basecode.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace ASI.Basecode.Data.Repositories
{
    public class RoomBookingRepository : IRoomBookingRepository
    {
        private readonly AsiBasecodeDbContext _context;

        public RoomBookingRepository(AsiBasecodeDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<RoomBooking>> GetAllBookingsAsync()
        {
            return await _context.Set<RoomBooking>()
                .Include(b => b.Room)
                .Include(b => b.User)
                .ToListAsync();
        }
        public async Task<RoomBooking?> GetBookingByIdAsync(int id)
        {
            return await _context.Set<RoomBooking>()
                .Include(b => b.Room)
                .Include(b => b.User)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task AddBookingAsync(RoomBooking booking)
        {
            await _context.Set<RoomBooking>().AddAsync(booking);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> IsRoomAvailableAsync(int roomId, DateTime startTime, DateTime endTime)
        {
            return !await _context.Set<RoomBooking>()
                .AnyAsync(b => b.RoomId == roomId &&
                               b.StartTime < endTime &&
                               b.EndTime > startTime);
        }
    }
}

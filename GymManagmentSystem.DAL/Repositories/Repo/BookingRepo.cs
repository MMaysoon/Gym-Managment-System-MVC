using GymManagementSystem.DAL.Repositories.IRepo;
using GymManagmentSystem.DAL.DBContext;
using GymManagmentSystem.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.DAL.Repositories.Repo
{
    public class BookingRepo : GenericRepo<Booking>, IBookingRepo
    {
        private readonly GymDBContext _dbContext;

        public BookingRepo(GymDBContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public Task<List<Booking>> GetBySessionIdAsync(int sessionId, CancellationToken ct = default)
            => _dbContext.Bookings.AsNoTracking().Include(b => b.Member).Where(b => b.SessionId == sessionId).ToListAsync(ct);


    }
}


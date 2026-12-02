using GymManagementSystem.DAL.Repositories.IRepo;
using GymManagmentSystem.DAL.DBContext;
using GymManagmentSystem.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.DAL.Repositories.Repo
{
    public  class SessionRepo :GenericRepo<Session>, ISessionRepo
    {
        private readonly GymDBContext _dbContext;

        // base (GenericRepo) -> will take DbContecxt from here and work with it
        public SessionRepo(GymDBContext dbContext):base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Session>> GetAllSessionsWithTrainerAndCategoryAsync(Expression<Func<Session, bool>>? predicate = null)
        {
            IQueryable<Session> query = _dbContext.Sessions.AsNoTracking()
                .Include(s => s.Trainer)
                .Include(s => s.Category);
            if (predicate != null)
            {
                query = query.Where(predicate);
            }

            return await query.ToListAsync();
        }

        public Task<int> GetCountOfBookedSlotsAsync(int SessionId)
            => _dbContext.Bookings.AsNoTracking().CountAsync(b => b.SessionId == SessionId);


        public Task<Session?> GetSessionWithTrainerAndCategoryAsync(int SessionId)
       => _dbContext.Sessions.AsNoTracking()
            .Include(s => s.Trainer)
            .Include(s => s.Category)
            .FirstOrDefaultAsync(s => s.Id == SessionId);
    }
}


using GymManagmentSystem.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.DAL.Repositories.IRepo
{
    public interface ISessionRepo : IGenericRepo<Session>
    {
        Task<IEnumerable<Session>> GetAllSessionsWithTrainerAndCategoryAsync(Expression<Func<Session, bool>>? predicate = null);
        Task<Session?> GetSessionWithTrainerAndCategoryAsync(int SessionId);
        Task<int> GetCountOfBookedSlotsAsync(int SessionId);
 
    }
}

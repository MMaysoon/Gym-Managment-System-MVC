using GymManagementSystem.DAL.Repositories.Repo;
using GymManagmentSystem.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.DAL.Repositories.IRepo
{
    public interface IUnitOfWork
    {

        public IMembershipRepo MembershipRepository { get; }
        public ISessionRepo SessionRepository { get; }

        public IBookingRepo BookingRepository { get; }
        IGenericRepo<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity;
        Task<int> SaveChangesAsync(CancellationToken ct = default);
    }
}

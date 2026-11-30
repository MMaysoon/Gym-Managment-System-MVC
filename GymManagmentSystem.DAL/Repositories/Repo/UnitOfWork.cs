using GymManagementSystem.DAL.Repositories.IRepo;
using GymManagmentSystem.DAL.DBContext;
using GymManagmentSystem.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.DAL.Repositories.Repo
{
    public class UnitOfWork : IUnitOfWork
    {
        public IMembershipRepo MembershipRepository { get; }
        public ISessionRepo SessionRepository { get; }

        public IBookingRepo BookingRepository { get; }

        private readonly Dictionary<string, object> repositories = [];
        private readonly GymDBContext _dbContext;

        public UnitOfWork(IMembershipRepo membershipRepository, ISessionRepo sessionRepository, IBookingRepo bookingRepository,  GymDBContext dbContext)
        {
            MembershipRepository = membershipRepository;
            SessionRepository = sessionRepository;
            BookingRepository = bookingRepository;
            _dbContext = dbContext;
        }

        public IGenericRepo<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity
        {
            var typeName = typeof(TEntity).Name;
            if (repositories.TryGetValue(typeName, out object? value))
                return (IGenericRepo<TEntity>)value;
            var Repo = new GenericRepo<TEntity>(_dbContext);
            repositories[typeName] = Repo;
            return Repo;
        }




        public Task<int> SaveChangesAsync(CancellationToken ct = default)
              => _dbContext.SaveChangesAsync(ct);
    }
}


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
        private readonly GymDBContext _dbContext;
        private readonly ISessionRepo _sessionRepository;

        private readonly Dictionary<string, object> _repositories = new();

        public UnitOfWork(GymDBContext dbContext, ISessionRepo sessionRepository, Dictionary<string, object> repositories)
        {
            _dbContext = dbContext;
            _sessionRepository = sessionRepository;
            _repositories = repositories;
        }



        
        public ISessionRepo _SessionRepository => _sessionRepository;

        public IGenericRepo<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity, new()
        {
            var typeName = typeof(TEntity).Name;

            if (_repositories.TryGetValue(typeName, out var repo))
                return (IGenericRepo<TEntity>)repo;

            var newRepo = new GenericRepo<TEntity>(_dbContext);
            _repositories[typeName] = newRepo;

            return newRepo;
        }

        public Task<int> SaveChangesAsync()
            => _dbContext.SaveChangesAsync();
    }
}

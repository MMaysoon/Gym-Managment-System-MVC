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
        
        ISessionRepo _SessionRepository { get; }

        // Generic repository factory
        IGenericRepo<TEntity> GetRepository<TEntity>()
            where TEntity : BaseEntity, new();

        // Save changes
        Task<int> SaveChangesAsync();
    }
}

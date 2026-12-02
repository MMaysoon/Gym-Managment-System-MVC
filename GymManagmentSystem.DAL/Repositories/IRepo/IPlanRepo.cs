using GymManagmentSystem.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.DAL.Repositories.IRepo
{
    public interface IPlanRepo
    {
        Task<IEnumerable<Plan>> GetAllPlansAsync();
        Task<Plan?> GetPlanByIdAsync(int id);
        Task<int> AddAsync(Plan plan);
        Task<int> UpdateAsync(Plan plan);

        Task<int> DeleteAsync(Plan plan);

    }
}

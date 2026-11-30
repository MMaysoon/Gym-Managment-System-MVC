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
   public class PlanRepo:IPlanRepo
   {
        private readonly GymDBContext _context;

        public PlanRepo(GymDBContext context)
        {
            _context = context;
        }

        public async Task<int> AddAsync(Plan plan)
        {
            await _context.Plans.AddAsync(plan);
            return   await _context.SaveChangesAsync();
        }

        public async Task<int> DeleteAsync(Plan plan)
        {
            _context.Plans.Remove(plan);
            return await  _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Plan>> GetAllPlansAsync()
        {
            return await _context.Plans.ToListAsync();
        }

        public async Task<Plan?> GetPlanByIdAsync(int id)
        {
            return await _context.Plans.FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<int> UpdateAsync(Plan plan)
        {
               _context.Plans.Update(plan);
               return await _context.SaveChangesAsync();
        }
    }
}

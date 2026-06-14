using GymManagementSystem.DAL.Repositories.IRepo;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.PL.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepo _repo;

        public PlanController(IPlanRepo repo)
        {
            _repo = repo;
        }

        public async Task<IActionResult> Index()
        {
            var plans =await _repo.GetAllPlansAsync();
            return View(plans);
        }

        public async Task<IActionResult> Details(int id)
        {
            var plan = await _repo.GetPlanByIdAsync(id);
            if (plan == null)
            {
                return NotFound();
            }
            return View(plan);
        }
    }
}

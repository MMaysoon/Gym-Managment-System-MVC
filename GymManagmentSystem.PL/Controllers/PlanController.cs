using GymManagementSystem.BLL.ViewModels.PlanViewModels;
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
            var plans = await _repo.GetAllPlansAsync();

            var result = plans.Select(plan => new PlanViewModel
            {
                Id = plan.Id,
                PlanName = plan.Name,
                Price = plan.Price,
                DurationDays = plan.DurationInDays,
                Description = plan.Description,
                IsActive = plan.IsActive
            });

            return View(result);
        }

        public async Task<IActionResult> Details(int id)
        {
            var plan = await _repo.GetPlanByIdAsync(id);

            if (plan is null)
            {
                TempData["ErrorMessage"] = "Plan not found";
                return RedirectToAction(nameof(Index));
            }

            var result = new PlanDetailsViewModel
            {
                Id = plan.Id,
                PlanName = plan.Name,
                Price = plan.Price,
                DurationDays = plan.DurationInDays,
                Description = plan.Description,
                IsActive = plan.IsActive
            };

            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var plan = await _repo.GetPlanByIdAsync(id);

            if (plan is null)
            {
                TempData["ErrorMessage"] = "Plan not found";
                return RedirectToAction(nameof(Index));
            }

            var result = new UpdatePlanViewModel
            {
                Id = plan.Id,
                PlanName = plan.Name,
                Price = plan.Price,
                DurationDays = plan.DurationInDays,
                Description = plan.Description,
                IsActive = plan.IsActive
            };

            return View(result);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, UpdatePlanViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var plan = await _repo.GetPlanByIdAsync(id);

            if (plan is null)
            {
                TempData["ErrorMessage"] = "Plan not found";
                return RedirectToAction(nameof(Index));
            }

            plan.Price = model.Price;
            plan.DurationInDays = model.DurationDays;
            plan.Description = model.Description;

            await _repo.UpdateAsync(plan);

            TempData["SuccessMessage"] = "Plan updated successfully";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Activate(int id)
        {
            var plan = await _repo.GetPlanByIdAsync(id);

            if (plan is null)
            {
                TempData["ErrorMessage"] = "Plan not found";
                return RedirectToAction(nameof(Index));
            }

            plan.IsActive = !plan.IsActive;

            await _repo.UpdateAsync(plan);

            TempData["SuccessMessage"] = plan.IsActive
                ? "Plan activated successfully"
                : "Plan deactivated successfully";

            return RedirectToAction(nameof(Index));
        }
    }
}
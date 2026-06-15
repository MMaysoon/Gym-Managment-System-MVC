using GymManagementSystem.BLL.IServices;
using GymManagementSystem.BLL.ViewModels.SessionViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementSystem.PL.Controllers
{
    public class SessionController : Controller
    {
        private readonly ISessionService _sessionService;

        public SessionController(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }

        #region Index
        public async Task<IActionResult> Index()
            => View(await _sessionService.GetAllSessionsAsync());
        #endregion

        #region Details
        public async Task<IActionResult> Details(int id)
        {
            var session = await _sessionService.GetSessionByIdAsync(id);
            if (session == null) return NotFound();
            return View(session);
        }
        #endregion

        #region Create
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await PopulateDropdownAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateSessionViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdownAsync();
                return View(model);
            }

            var result = await _sessionService.CreateSessionAsync(model);

            if (result.Success)
            {
                TempData["SuccessMessage"] = "Session Created Successfully";
                return RedirectToAction(nameof(Index));
            }

            TempData["ErrorMessage"] = result.Error;
            await PopulateDropdownAsync();
            return View(model);
        }
        #endregion

        #region Edit
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var model = await _sessionService.GetSessionToUpdateAsync(id);
            if (model == null) return NotFound();

            await PopulateDropdownAsync();
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, UpdateSessionViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdownAsync();
                return View(model);
            }

            var result = await _sessionService.UpdateSessionAsync(id, model);

            if (result.Success)
            {
                TempData["SuccessMessage"] = "Session Updated Successfully";
                return RedirectToAction(nameof(Index));
            }

            TempData["ErrorMessage"] = result.Error;
            await PopulateDropdownAsync();
            return View(model);
        }
        #endregion

        #region Delete
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var session = await _sessionService.GetSessionByIdAsync(id);
            if (session == null) return NotFound();

            return View(session);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var result = await _sessionService.RemoveSessionAsync(id);

            if (result.Success)
            {
                TempData["SuccessMessage"] = "Session Deleted Successfully";
                return RedirectToAction(nameof(Index));
            }

            TempData["ErrorMessage"] = result.Error;
            return RedirectToAction(nameof(Index));
        }
        #endregion

        private async Task PopulateDropdownAsync()
        {
            var trainers = await _sessionService.GetTrainersForDropDownAsync();
            var categories = await _sessionService.GetCategoriesForDropDownAsync();

            ViewBag.Trainers = new SelectList(trainers, "Id", "Name");
            ViewBag.Categories = new SelectList(categories, "Id", "CategoryName");
        }
    }
}

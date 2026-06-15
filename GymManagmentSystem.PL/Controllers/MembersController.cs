using GymManagementSystem.BLL.IServices;
using GymManagementSystem.BLL.ViewModels.MemberViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.PL.Controllers
{
    public class MembersController : Controller
    {
        private readonly IMemberService _memberService;

        public MembersController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        #region Index
        public async Task<IActionResult> Index()
        {
            var members = await _memberService.GetALLMembersAsync();
            return View(members);
        }
        #endregion


        #region Create
        [HttpGet]
        public IActionResult Create() => View();
        [HttpPost]
        public async Task<IActionResult> CreateMember(CreateMemberViewModel model)
        {
            if (!ModelState.IsValid) return View(nameof(Create), model);
            var Result = await _memberService.CreateMemberAsync(model);
            if (Result)
            {
                TempData["SuccessMessage"] = "Member created successfully";


            }
            else
            {
                TempData["ErrorMessage"] = "Failed to create member";
            }
            return RedirectToAction(nameof(Index));





        }

        #endregion

        #region MemberDetails
        [HttpGet]
        public async Task<IActionResult> MemberDetails(int id)
        {
            var Member = await _memberService.GetMemberDetailsAsync(id);
            if (Member is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }
            return View(Member);

        }


        #endregion

        #region HealthRecordDetails
        [HttpGet]
        public async Task<IActionResult> HealthRecordDetails(int id)
        {
            var record = await _memberService.GetmemberHealthRecordAsync(id);
            if (record is null)
            {
                TempData["ErrorMessage"] = "Health record not found";
                return RedirectToAction(nameof(Index));
            }
            return View(record);

        }


        #endregion


        #region Edit
        [HttpGet]
        public async Task<IActionResult> EditMember(int id)
        {
            var Member = await _memberService.GetMemberToUpdateAsync(id);
            if (Member is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }
            return View(Member);



        }
        [HttpPost]
        public async Task<IActionResult> EditMember(int id, MemberToUpdateViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var Result = await _memberService.UpdateMemberDetailsAsync(id, model);
            if (Result)
            {
                TempData["SuccessMessage"] = "Member updated successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to update member";

            }
            return View(model);
        }
        #endregion


        #region Delete
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var Member = await _memberService.GetMemberDetailsAsync(id);
            if (Member is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }
            return View("DeleteMember", Member);
        }



        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var Result = await _memberService.RemoveMemberAsync(id);
            if (Result)
            {
                TempData["SuccessMessage"] = "Member deleted successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to delete member. Ensure there are no future bookings for";
            }
            return RedirectToAction(nameof(Index));
        }

        #endregion
    }
}

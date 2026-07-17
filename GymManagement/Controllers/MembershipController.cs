using GymManagement.BLL.Common;
using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels.MembershipViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;

namespace GymManagement.PL.Controllers
{
    [Authorize]
    public class MembershipController:Controller
    {
        private readonly IMembershipService _membershipService;
        public MembershipController(IMembershipService membershipService)
        {
            _membershipService = membershipService;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var result = await _membershipService.GetAllMembershipAsync(ct);

            var memberships = result.value;

            return View(memberships);
        }
        [HttpGet]
        public async Task<IActionResult> CreateAsync(CancellationToken ct)
        {
            await PopulateDropDownList(ct);
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync(CreateMembershipViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropDownList(ct);
                return View(model);
            }
            var result = await _membershipService.CreateMembershipAsync(model, ct);

            if(result.Success)
            {
                TempData["SuccessMessage"] = "Member Created Successfully";

                return RedirectToAction(nameof(Index));
            }

            TempData["ErrorMessage"] = result.error;
            await PopulateDropDownList(ct);
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Cancel(int Id, CancellationToken ct)
        {
            var result = await _membershipService.DeleteActiveMembershipAsync(Id, ct);

            if (result.Success)
            {
                TempData["SuccessMessage"] = "Memberhsip Cancelled";

            }
            else
            {
               TempData["ErrorMessage"] = result.error;
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateDropDownList(CancellationToken ct)
        {
            var plans = await _membershipService.GetPlansForDropDownListAsync(ct);
            ViewBag.Plans = new SelectList(plans.value,"Id", "Name");

            var members = await _membershipService.GetMembersForDropDownListAsync(ct);
            ViewBag.Members = new SelectList(members.value,"Id", "Name");
        }
    }
}

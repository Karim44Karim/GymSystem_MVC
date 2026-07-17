using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels.PlanViewModels;
using GymManagement.DAL.Data.Models;
using GymManagement.DAL.Repositories.Classes;
using GymManagement.DAL.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace GymManagement.Controllers
{
    [Authorize]
    
    public class PlansController : Controller
    {

        private readonly IPlanService _planService;

        public PlansController(IPlanService planService)
        {
            _planService = planService;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await _planService.GetAllPlansAsync(ct:ct);
            return View(plans);
        }

        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var planResult = await _planService.GetPlanByIdAsync(id, ct);
            if (!planResult.Success)
            {
                return RedirectToAction("Index"); 
            }
            return View(planResult.value);
        }
        [HttpGet]
        public async Task<IActionResult> EditPlan(int id, CancellationToken ct)
        {
            var planResult = await _planService.GetPlanByIdAsync(id, ct);
            if (!planResult.Success)
            {
                TempData["ErrrorMessage"] = "Plan Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(planResult.value);
        }

        [HttpPost]
        public async Task<IActionResult> EditPlan([FromRoute] int id, PlanToUpdateViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);
            var result = await _planService.UpdatePlansDetailsAsyn(id, model, ct);
            if (result.Success)
                TempData["SuccessMessage"] = "Plan Updated Successfully!";
            else
                TempData["ErrorMessage"] = "Failed to update Plan!";
            return RedirectToAction(nameof(Index));

        }

        //[HttpGet]
        //public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct)
        //{
        //    var plan = await _planService.GetPlanByIdAsync(id, ct);
        //    if (plan == null)
        //    {
        //        TempData["ErrrorMessage"] = "Plan Not Found";
        //        return RedirectToAction(nameof(Index));
        //    }

        //    return View(plan);
        //}

        [HttpPost]

        public async Task<IActionResult> ToggleStatus([FromRoute]int id, CancellationToken ct)
        {

            var result = await _planService.UpdatePlanStatusAsync(id, ct);
            if (result.Success)
                TempData["SuccessMessage"] = "Plan Updated Successfully!";
            else
                TempData["ErrorMessage"] = "Failed to update Plan!";
            return RedirectToAction(nameof(Index));
        }

    }

}

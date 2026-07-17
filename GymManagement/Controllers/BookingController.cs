using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels.BookingViewModel;
using GymManagement.BLL.ViewModels.MembershipViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.VisualBasic;
using System.Threading.Tasks;

namespace GymManagement.PL.Controllers
{
    public class BookingController : Controller
    {
        private readonly IBookingService _bookingService;

        public BookingController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var sessions = await _bookingService.GetAllSessionsAsync(ct);

            return View(sessions.value);
        }
        [HttpGet]
        public async Task<IActionResult> GetMembersForUpcomingSessions(int id, CancellationToken ct)
        {
            var members = await _bookingService.GetMembersForSessionAsync(id, ct);

            return View(members.value);
        }
        [HttpGet]
        public async Task<IActionResult> GetMembersForOngoingSessions(int id, CancellationToken ct)
        {
            var members = await _bookingService.GetMembersForSessionAsync(id, ct);

            return View(members.value);
        }

        [HttpGet]
        public async Task<IActionResult> Create(int id, CancellationToken ct)
        {
            var members = await GetMemberForDropDownList(id, ct);
            ViewBag.Members = new SelectList(members, "Id", "Name");
            return View();

        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateBookingViewModel model, CancellationToken ct)
        {
            var result = await _bookingService.CreateBookingAsync(model, ct);
            if (result.Success)
            {
                TempData["SuccessMessage"] = "Booking Created Successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to creaet booking";
            }
            return RedirectToAction(nameof(GetMembersForUpcomingSessions), new {id = model.SessionId});

        }


        [HttpPost]
        public async Task<IActionResult> Attended(int memberId, int sessionId, CancellationToken ct)
        {
            var result = await _bookingService.MarkAttendedAsync(sessionId, memberId, ct);
            if (result.Success)
            {
                TempData["SuccessMessage"] = "Member Marked as attended Successfully";
            }
            else
            {
                TempData["ErrorMessage"] = result.error;
            }
            return RedirectToAction(nameof(GetMembersForOngoingSessions), new { id = sessionId });
        }

        [HttpPost]
        public async Task<IActionResult> Cancel(int memberId, int sessionId, CancellationToken ct)
        {
            var result = await _bookingService.CancelBookingAsync(sessionId, memberId, ct);
            if (result.Success)
            {
                TempData["SuccessMessage"] = "Booking Cancelled Successfully";
            }
            else
            {
                TempData["ErrorMessage"] = result.error;
            }
            return RedirectToAction(nameof(GetMembersForUpcomingSessions), new { id = sessionId });
        }



        private async Task<IEnumerable<MemberSelectListViewModel>> GetMemberForDropDownList(int sessionId, CancellationToken ct)
        {
            var members = await _bookingService.GetMemberForDropDown(sessionId, ct);
            return members.value;
        }
    }
}

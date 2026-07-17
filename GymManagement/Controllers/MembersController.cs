using GymManagement.BLL.Common;
using GymManagement.BLL.Services.Interfaces;
using GymManagement.DAL.Data.Models;
using GymManagement.DAL.Repositories.Classes;
using GymManagement.DAL.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.EntityFrameworkCore.Storage.Json;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace GymManagement.PL.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class MembersController : Controller
    {
        //private readonly IGenericRepository<Member> _memberRepository;
        private readonly IMemberService _memberService;
        private readonly IAttachmentService _attachmentService;

        public MembersController(IMemberService memberService, IAttachmentService attachmentService)
        {
            _memberService = memberService;
            _attachmentService = attachmentService;
        }

        #region GetMemberPhoto
        [HttpGet]
        public async Task<IActionResult> GetMemberPhoto(int id, CancellationToken ct)
        {
            var memberResult = await _memberService.GetMemberDetailsByIdAsync(id, ct);
            //if(!memberResult.Success || memberResult.value is null)
            if(!memberResult.Success || string.IsNullOrWhiteSpace(memberResult.value?.Photo))
                    return NotFound();

            var result = _attachmentService.GetFile(memberResult.value.Photo, "MembersFolder");
            if(result ==null) return NotFound();
            return File(result.Value.stream, result.Value.contentType);

        }
        #endregion
        //public MembersController(IGenericRepository<Member> memberRepository)
        //{
        //    _memberRepository = memberRepository;
        //}


        // GET BaseURL/Members/Index
        //Index - list all members
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            //var members = await _memberRepository.GetAllAsync();
            var members = await _memberService.GetAllMembersAsync(ct);
            return View(members);
        }
        // GET BaseURL/Members/MemberDetails/{id}
        //MemberDetails - show details of a specific member
        public async Task<IActionResult> MemberDetails(int id, CancellationToken cancellationToken)
        {
            // Get member by id
            var memberResult = await _memberService.GetMemberDetailsByIdAsync(id, cancellationToken);
            // check Is Member Null => Retrun Index With Message
            if (!memberResult.Success)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            // Member is not null -> return view data
            return View(memberResult.value);
        }

        // GET BaseURL/Members/HealthRecordDetails/{id}
        //HealthRecordDetails - show details of a specific health record
        public async Task<IActionResult> HealthRecordDetailsAsync(int id, CancellationToken cancellation)
        {
            // Get Health Record by member id
            var result = await _memberService.GetMemberHealthRecordAsync(id, cancellation);
            // check Is health record null => return index with message
            if (result.value == null)
            {
                TempData["ErrorMessage"] = "Health Record Not Found";
                return RedirectToAction(nameof(Index));
            }
            // health record is not null -> return veiw data
            return View(result.value);
        }


        #region Create Member
        // GET BaseURL/Members/Create
        //Create - show form to create a new member

        [HttpGet]
        public IActionResult Create() => View();

        // POST BaseURL/Members/Create
        // Create Member - Submit Form
        [HttpPost]
        public async Task<IActionResult> CreateMember(CreateMemberViewModel memberVm, CancellationToken ct)
        {
            if(!ModelState.IsValid) return View(nameof(Create), memberVm);
            var result = await _memberService.CreateMemberAsync(memberVm, ct);
            string msg = result.Success ? "Member Added Successfully" : "An Error Occured During Creation";

            if (result.Success) TempData["SuccessMessage"] = "Member Added Successfully";
            else TempData["ErrorMessage"] = "An Error has Occured during Creation";

            return RedirectToAction(nameof(Index)); //temp
        }
        #endregion

        #region Edit Member
        // GET BaseURL/Members/Edit/{id}
        // Edit - show form to edit a member
        [HttpGet]
        public async Task<IActionResult> EditMember(int id, CancellationToken ct)
        {
            var memberResult = await _memberService.GetMemberToUpdate(id, ct);
            if (!memberResult.Success)
            {
                TempData["ErrorMessage"] = "Memeber Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(memberResult.value);
        }
        // PUT BaseURL/Members/Edit {Member}
        // Edit Member - Submit Form
        [HttpPost]
        public async Task<IActionResult> EditMember([FromRoute]int Id, MemberToUpdateViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await _memberService.UpdateMembersDetailsAsyn(Id, model, ct);
            if (result.Success)
                TempData["SuccessMessage"] = "Member Updated Successfully";
            else
                TempData["ErrorMessage"] = "Failed To Update Member";
            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region Delete Member
        // GET BaseURL/Members/Delete/{id}
        // Delete - show form to Delete a member
        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var member = await _memberService.GetMemberDetailsByIdAsync(id, ct);
            if (member.value == null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            else return View(member.value);
        }

        // Delete BaseURL/Members/DeleteConfirmed/{id}
        // DeleteConfirmed - Submit Form
        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed([FromRoute]int id, CancellationToken ct)
        {
            var result = await _memberService.RemoveMemberAsync(id, ct);
            if (result.Success)
                TempData["SuccessMessage"] = "Member Deleted Successfully";
            else
                TempData["ErrorMessage"] = "Failed To Delete Member";

            return RedirectToAction(nameof(Index));
        }
        #endregion

        [HttpGet]
        public async Task<IActionResult> Picture(int id)
        {
            var member = await _memberService.GetMemberDetailsByIdAsync(id);
            if (member.value is null || string.IsNullOrWhiteSpace(member.value?.Photo)) return NotFound();

            var result = _attachmentService.GetFile(member.value.Photo, "MemberPhoto");
            if (result is null) return NotFound();
            return File(result.Value.stream, result.Value.contentType);
        }
    }
}

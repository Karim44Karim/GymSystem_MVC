using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels.TrainerViewModels;
using GymManagement.DAL.Data.Models;
using GymManagement.DAL.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.EntityFrameworkCore.Storage.Json;
using System.Threading.Tasks;

namespace GymManagement.PL.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class TrainersController : Controller
    {
        //private readonly IGenericRepository<Member> _memberRepository;
        private readonly ItrainerService _trainerService;

        public TrainersController(ItrainerService trainerService)
        {
            _trainerService = trainerService;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var trainers = await _trainerService.GetAllTrainersAsync(ct);
            return View(trainers);
        }
        // GET BaseURL/Members/MemberDetails/{id}
        //MemberDetails - show details of a specific member
        public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
        {
            // Get member by id
            var trainer = await _trainerService.GetTrainerDetailsByIdAsync(id, cancellationToken);
            // check Is Member Null => Retrun Index With Message
            if (trainer.value == null)
            {
                TempData["ErrorMessage"] = "Trainer Not Found";
                return RedirectToAction(nameof(Index));
            }
            // Member is not null -> return view data
            return View(trainer.value);
        }


        #region Create Trainer
        // GET BaseURL/Trainer/Create
        //Create - show form to create a new trainer

        [HttpGet]
        public IActionResult Create() => View();

        // POST BaseURL/Trainers/Create
        // Create Member - Submit Form
        [HttpPost]
        public async Task<IActionResult> Create(CreateTrainerViewModel trainerViewModel, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(nameof(Create), trainerViewModel);
            var result = await _trainerService.CreateTrainerAsync(trainerViewModel, ct);
            string msg = result.Success ? "Trainer Added Successfully" : "An Error Occured During Creation";

            if (result.Success) TempData["SuccessMessage"] = "Trainer Added Successfully";
            else TempData["ErrorMessage"] = "An Error has Occured during Creation";

            return RedirectToAction(nameof(Index)); //temp

        }
        #endregion

        #region Edit Member
        //// GET BaseURL/Members/Edit/{id}
        //// Edit - show form to edit a member
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var trainer = await _trainerService.GetTrainerToUpdate(id, ct);
            if (trainer.value == null)
            {
                TempData["ErrorMessage"] = "Trainer Not Found";
                return RedirectToAction(nameof(Index));
            }

            return View(trainer.value);

        }
        //// PUT BaseURL/Members/Edit {Member}
        //// Edit Member - Submit Form
        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int Id, TrainerToUpdateViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await _trainerService.UpdateTrainersDetailsAsyn(Id, model, ct);
            if (result.Success)
                TempData["SuccessMessage"] = "Trainer Updated Successfully";
            else
                TempData["ErrorMessage"] = "Failed To Update Trainer";
            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region Delete Member
        // GET BaseURL/Members/Delete/{id}
        // Delete - show form to Delete a member
        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var trainer = await _trainerService.GetTrainerDetailsByIdAsync(id, ct);
            if (trainer.value == null)
            {
                TempData["ErrorMessage"] = "Trainer Not Found";
                return RedirectToAction(nameof(Index));
            }
            else return View();
        }

        // Delete BaseURL/Members/DeleteConfirmed/{id}
        // DeleteConfirmed - Submit Form
        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed([FromRoute] int id, CancellationToken ct)
        {
            var result = await _trainerService.RemoveTrainerAsync(id, ct);
            if (result.Success)
                TempData["SuccessMessage"] = "Trainer Deleted Successfully";
            else
                TempData["ErrorMessage"] = "Failed To Delete Trainer";

            return RedirectToAction(nameof(Index));
        }
        #endregion

    }
}

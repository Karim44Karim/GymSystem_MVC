using AutoMapper;
using GymManagement.BLL.Common;
using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels.PlanViewModels;
using GymManagement.DAL.Data.Models;
using GymManagement.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.BLL.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public PlanService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken ct = default)
        {
            return await _unitOfWork.GetRepository<Plan>().GetAllAsync(ct: ct);

        }

        public async Task<Result<PlanToUpdateViewModel?>> GetPlanByIdAsync(int id, CancellationToken ct = default)
        {
            var plan = await _unitOfWork.GetRepository<Plan>().GetByIdAsync(id, ct:ct);
            if (plan == null) return Result< PlanToUpdateViewModel?>.Notfound("Plan Not Found");
            
            var model = _mapper.Map<PlanToUpdateViewModel>(plan);

            return Result<PlanToUpdateViewModel?>.Ok(model);
        }

        public async Task<Result> UpdatePlansDetailsAsyn(int id, PlanToUpdateViewModel model, CancellationToken ct = default)
        {
            var plan = await _unitOfWork.GetRepository<Plan>().GetByIdAsync(id, ct);
            if (plan == null) return Result.Notfound("Plan Not Found");

            plan.Price = model.Price;
            plan.DurationDays = model.DurationDays;
            plan.UpdatedAt = DateTime.Now;

            _unitOfWork.GetRepository<Plan>().Update(plan);

            var result = await _unitOfWork.SaveChangesAsync(ct);

            return result > 0? Result.Ok():Result.Fail("Failed to Update Plan");
        }

        public async Task<Result> UpdatePlanStatusAsync(int id, CancellationToken ct = default)
        {
            var plan = await _unitOfWork.GetRepository<Plan>().GetByIdAsync(id, ct);
            if (plan == null) return Result.Notfound("Plan Not Found");

            if(plan.Memberships != null) return Result.Notfound("Memberships Not Found");

            plan.IsActive = !plan.IsActive;

            _unitOfWork.GetRepository<Plan>().Update(plan);

            var result = await _unitOfWork.SaveChangesAsync(ct);


            return result > 0 ? Result.Ok() : Result.Fail("Failed to Update Plan");
        }
    }
}

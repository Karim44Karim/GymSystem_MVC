using AutoMapper;
using GymManagement.BLL.Common;
using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels.MembershipViewModels;
using GymManagement.DAL.Data.Models;
using GymManagement.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.BLL.Services.Classes
{
    public class MembershipService : IMembershipService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public MembershipService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;

        }
        public async Task<Result<IEnumerable<MembershipViewModel>>> GetAllMembershipAsync(CancellationToken ct)
        {
            var memberships = await _unitOfWork.MembershipRepository.GetMembershipWithPlanAndMember(ct, m=>m.EndDate > DateTime.Now);
            var membershipsViewModel = _mapper.Map<IEnumerable<MembershipViewModel>>(memberships);

            return Result<IEnumerable<MembershipViewModel>>.Ok(membershipsViewModel);
        }

        public async Task<Result> CreateMembershipAsync(CreateMembershipViewModel model, CancellationToken ct)
        {
            var memberExists = await _unitOfWork.GetRepository<Member>().AnyAsync(m => m.Id == model.MemberId, ct);
            if (!memberExists) return Result.Notfound("Member Not Found");

            var planExists = await _unitOfWork.GetRepository<Plan>().AnyAsync(p=>p.Id ==model.PlanId, ct);
            if (!planExists) return Result.Notfound("Plan Not Found");

            // check if member has an active plan
            var hasActivePlan = await _unitOfWork.MembershipRepository.AnyAsync(m=>m.MemberId == model.MemberId && m.EndDate > DateTime.Now, ct);

            if (hasActivePlan) return Result.Validation("Member already has an active plan");

            // check if chosen plan is active
            var plan = await _unitOfWork.GetRepository<Plan>().GetByIdAsync(model.PlanId, ct);

            if (!plan.IsActive) return Result.Validation("Plan is inactive");

            //var membership = new Membership
            //{
            //    MemeberId = model.MemberId,
            //    PlanId = model.PlanId,
            //    CreatedAt = model.StartDate ?? DateTime.Now,
            //    EndDate = (model.StartDate?? DateTime.Now).AddDays(plan.DurationDays)
            //};

            var membership = _mapper.Map<Membership>(model);
            membership.CreatedAt = model.StartDate??DateTime.Now;
            membership.EndDate = (model.StartDate ?? DateTime.Now).AddDays(plan.DurationDays);

            _unitOfWork.MembershipRepository.Add(membership);

            var result = await _unitOfWork.SaveChangesAsync(ct);

            return result > 0 ? Result.Ok() : Result.Fail("Failed to Create Membership");
        }

        public async Task<Result<IEnumerable<MemberSelectListViewModel>>> GetMembersForDropDownListAsync(CancellationToken ct)
        {
            var members = await _unitOfWork.GetRepository<Member>().GetAllAsync(ct: ct);
            var memberSelectList = _mapper.Map<IEnumerable<MemberSelectListViewModel>>(members);

            return Result<IEnumerable<MemberSelectListViewModel>>.Ok(memberSelectList);
        }

        public async Task<Result<IEnumerable<PlanSelectListViewModel>>> GetPlansForDropDownListAsync(CancellationToken ct)
        {
            var plans = await _unitOfWork.GetRepository<Plan>().GetAllAsync(ct: ct);
            var planSelectList = _mapper.Map<IEnumerable<PlanSelectListViewModel>>(plans);

            return Result<IEnumerable<PlanSelectListViewModel>>.Ok(planSelectList);
        }

        public async Task<Result> DeleteActiveMembershipAsync(int memberId, CancellationToken ct)
        {
            var activeMembership = await _unitOfWork.MembershipRepository
                .FirstOrDefaultAsync(m=>m.MemberId == memberId && m.EndDate>DateTime.Now, true, ct);

            if (activeMembership is null) return Result.Notfound("No Active Membership found");

            _unitOfWork.MembershipRepository.Delete(activeMembership);
            
            var result = await _unitOfWork.SaveChangesAsync(ct);

            return result > 0? Result.Ok() : Result.Fail("Failed To Delete Membership");
        }


    }
}

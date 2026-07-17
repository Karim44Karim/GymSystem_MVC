using AutoMapper;
using GymManagement.BLL.Common;
using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels.MemberViewModels;
using GymManagement.BLL.ViewModels.MembershipViewModels;
using GymManagement.DAL.Data.Models;
using GymManagement.DAL.Data.Models.Enums;
using GymManagement.DAL.Repositories.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.BLL.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IUnitOfWork _unitOfWOrk;
        private readonly IMapper _mapper;
        private readonly IAttachmentService _attachmentService;

        public MemberService(IUnitOfWork unitOfWOrk, IMapper mapper, IAttachmentService attachmentService)
        {
            _unitOfWOrk = unitOfWOrk;
            _mapper = mapper;
            _attachmentService = attachmentService;
        }


        public async Task<Result> CreateMemberAsync(CreateMemberViewModel memberVM, CancellationToken ct = default)
        {
            // check email
            var emailExists = await _unitOfWOrk.GetRepository<Member>().AnyAsync(m => m.Email == memberVM.Email, ct);
            // check phone
            var phoneExists = await _unitOfWOrk.GetRepository<Member>().AnyAsync(m => m.Phone == memberVM.Phone, ct);

            // email or phone exist return 
            if (emailExists || phoneExists) return Result.Notfound("Email Or Phone not found");

            // upload photo
            var storedPhotoName = await _attachmentService.UploadAsync(memberVM.PhotoFile.OpenReadStream(), memberVM.PhotoFile.FileName, "MembersFolder", ct);
            if(string.IsNullOrWhiteSpace(storedPhotoName)) return Result.Notfound("Photo not found");


            // Else return true and add member
            var member = _mapper.Map<CreateMemberViewModel, Member>(memberVM);
            member.Photo = storedPhotoName;
            _unitOfWOrk.GetRepository<Member>().Add(member);
            var res = await _unitOfWOrk.SaveChangesAsync(ct);

            if (res > 0)
                return Result.Ok();
            else
            {
                // Delete the uploaded photo if member creation fails
                _attachmentService.Delete(storedPhotoName, "MembersFolder");
                return Result.Fail("Failed To Create Member");
            }
        }


        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _unitOfWOrk.GetRepository<Member>().GetAllAsync(ct: ct);

            if (!members.Any()) return [];

            return _mapper.Map<IEnumerable<Member>, IEnumerable<MemberViewModel>>(members);

        }

        public async Task<Result<MemberViewModel?>> GetMemberDetailsByIdAsync(int id, CancellationToken cancellation)
        {
            var member = await _unitOfWOrk.GetRepository<Member>().GetByIdAsync(id, cancellation);

            if (member == null) return Result<MemberViewModel?>.Notfound("Couldn't retrive member details");

            var model = _mapper.Map<Member, MemberViewModel>(member);

            var activeMembership = await _unitOfWOrk.GetRepository<Membership>().FirstOrDefaultAsync(x => x.MemberId == member.Id && x.EndDate > DateTime.Now);

            if (activeMembership != null)
            {
                var activePlan = await _unitOfWOrk.GetRepository<Plan>().GetByIdAsync(activeMembership.PlanId, cancellation);

                model.Plan = activePlan?.Name;
                model.MembershipStartDate = activeMembership.CreatedAt.ToString();
                model.MembershipEndDate = activeMembership.EndDate.ToString();
            };

            return Result<MemberViewModel?>.Ok(model);
        }

        public async Task<Result<HealthRecordViewModel?>> GetMemberHealthRecordAsync(int memberId, CancellationToken cancellationToken = default)
        {
            var record = await _unitOfWOrk.GetRepository<HealthRecord>().FirstOrDefaultAsync(h => h.MemberId == memberId, false, cancellationToken);
            if (record == null) return Result<HealthRecordViewModel?>.Fail("Failed to retrieve member data");
            else return Result<HealthRecordViewModel?>.Ok(_mapper.Map<HealthRecord, HealthRecordViewModel>(record));

        }

        public async Task<Result<MemberToUpdateViewModel>> GetMemberToUpdate(int memberId, CancellationToken ct = default)
        {
            var member = await _unitOfWOrk.GetRepository<Member>().GetByIdAsync(memberId, ct);
            if (member == null) return Result<MemberToUpdateViewModel>.Fail("Failed to retrieve member data");
            else
                return Result<MemberToUpdateViewModel>.Ok(_mapper.Map<Member, MemberToUpdateViewModel>(member));
        }

        public async Task<Result> RemoveMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await _unitOfWOrk.GetRepository<Member>().GetByIdAsync(id, ct);
            if (member == null) return Result.Notfound("Memebr not found`");
            var hasFutureBookings = await _unitOfWOrk.GetRepository<Booking>().AnyAsync(b=>b.MemberId==id && b.Session.StartDate>DateTime.Now, ct); // correction required here
            if(hasFutureBookings) return Result.Notfound("Booking not found");

            _unitOfWOrk.GetRepository<Member>().Delete(member);
            var result = await _unitOfWOrk.SaveChangesAsync(ct);
            return result > 0?Result.Ok():Result.Fail("Failed to remove memebr");
        }

        public async Task<Result> UpdateMembersDetailsAsyn(int id, MemberToUpdateViewModel model, CancellationToken ct = default)
        {
            var member = await _unitOfWOrk.GetRepository<Member>().GetByIdAsync(id, ct);
            if (member == null) return Result.Notfound("Member not found");

            var emailExists = await _unitOfWOrk.GetRepository<Member>().AnyAsync(m => m.Email == model.Email && m.Id != id);
            var phoneExists = await _unitOfWOrk.GetRepository<Member>().AnyAsync(m => m.Phone == model.Phone && m.Id != id);

            if (emailExists || phoneExists) return Result.Notfound("Email or Phone not Found");

            // upload fhpoto
            //var uploadedPhotoName = await _attachmentService.UploadAsync(model.PhotoFile.OpenReadStream(), model.PhotoFile.Name, "MemberPhoto");

            var memberVm = _mapper.Map(model, member);
            //memberVm.Photo = uploadedPhotoName;
            member.UpdatedAt = DateTime.Now;

            _unitOfWOrk.GetRepository<Member>().Update(member);
            var result = await _unitOfWOrk.SaveChangesAsync(ct);
            return result > 0? Result.Ok():Result.Fail("Failed to update member");
        }
    }
}

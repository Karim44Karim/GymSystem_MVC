using AutoMapper;
using GymManagement.BLL.Common;
using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels.BookingViewModel;
using GymManagement.BLL.ViewModels.MembershipViewModels;
using GymManagement.BLL.ViewModels.SessionViewModels;
using GymManagement.DAL.Data.Models;
using GymManagement.DAL.Repositories.Interfaces;
using Microsoft.AspNetCore.Builder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.BLL.Services.Classes
{
    public class BookingService : IBookingService
    {
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public BookingService(IMapper mapper, IUnitOfWork unitOfWork)
        {
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<IEnumerable<SessionViewModel>>> GetAllSessionsAsync(CancellationToken ct = default)
        {
            var sessions = await _unitOfWork.SessionRepository.GetAllSessionsWithTrainerAndCategory(s=>s.EndDate >= DateTime.Now, ct);
            var mappedSessions = _mapper.Map<IEnumerable<SessionViewModel>>(sessions);

            foreach (var session in mappedSessions)
            {
                session.AvailableSlots = session.Capacity - await _unitOfWork.SessionRepository.GetCountOfBookedSlotAsync(session.Id, ct);
            }

            return Result<IEnumerable<SessionViewModel>>.Ok(mappedSessions);
        }

        public async Task<Result<IEnumerable<MemberForSessionViewModel>>> GetMembersForSessionAsync(int sessionId, CancellationToken ct = default)
        {
            var members = await _unitOfWork.BookingRepository.GetBookingBySessionId(sessionId, ct);

            var session = await _unitOfWork.SessionRepository.GetByIdAsync(sessionId, ct);

            var memberBookingViewModel = members.Select(m => new MemberForSessionViewModel
            {
                MemberId = m.MemberId,
                MemberName = m.Member.Name,
                BookingDate = m.CreatedAt,
                SessionId = m.SessionId,

                IsAttended = session?.StartDate > DateTime.Now ? false : m.IsAttended,
            }).ToList();
            return Result<IEnumerable<MemberForSessionViewModel>>.Ok(memberBookingViewModel);
        }
        public async Task<Result<IEnumerable<MemberSelectListViewModel>>> GetMemberForDropDown(int sessionId, CancellationToken ct = default)
        {
            var booking = await _unitOfWork.BookingRepository.GetAllAsync(b => b.SessionId == sessionId, false, ct);
            var bookedMemberIds = booking.Select(b => b.MemberId);
            var memberAvailable = await _unitOfWork.GetRepository<Member>()
                .GetAllAsync(m=>!bookedMemberIds.Contains(m.Id), false, ct);
            var mappedMemberAvailable = _mapper.Map<IEnumerable<MemberSelectListViewModel>>(memberAvailable);

            return Result<IEnumerable<MemberSelectListViewModel>>.Ok(mappedMemberAvailable);
        }



        public async Task<Result> CreateBookingAsync(CreateBookingViewModel model, CancellationToken ct = default)
        {
            // 1. Session Exists
            var session = await _unitOfWork.SessionRepository.GetByIdAsync(model.SessionId, ct);
            if(session == null) return Result.Notfound("Session not found");

            // 2. Upcoming sessions only
            if (session.EndDate <= DateTime.Now) return Result.Validation("Session has already ended");
            if (session.StartDate <= DateTime.Now && session.EndDate >= DateTime.Now) return Result.Validation("Session has already started");

            // 3. Member must have an active membership
            var memberships = await _unitOfWork.MembershipRepository
                .GetAllAsync(
                m=> m.MemberId == model.MemberId &&
                m.EndDate > DateTime.Now
                ,false,ct);

            if (memberships is null) return Result.Validation("Member must have an active membership");
            if (memberships.Any(m => m.MemberId == model.MemberId && m.EndDate < session.StartDate)) return Result.Validation("Current Membership ends before the session starts. Please extend membership");

            // 4. Member cannot book the same session twice
            var isBooked = await _unitOfWork.BookingRepository.AnyAsync(s=>s.SessionId == model.SessionId && s.MemberId == model.MemberId, ct);
            if (isBooked) return Result.Validation("This session is already booked by member");

            // 5. Check Capacity
            var bookedSlots = await _unitOfWork.SessionRepository.GetCountOfBookedSlotAsync(model.SessionId, ct);
            if(bookedSlots >= session.Capacity) return Result.Validation("Session Capacity Is Full");

            var booking = _mapper.Map<Booking>(model);

            _unitOfWork.BookingRepository.Add(booking);

            var result = await _unitOfWork.SaveChangesAsync(ct);

            return result > 0 ? Result.Ok() : Result.Fail("Failed to Creaate Booking");
        }
        public async Task<Result> MarkAttendedAsync(int sessionId, int memberId, CancellationToken ct = default)
        {
            var booking = await _unitOfWork.BookingRepository.FirstOrDefaultAsync(b=>b.SessionId == sessionId && b.MemberId == memberId, true, ct);
            if (booking is null) return Result.Notfound("Booking not found");

            booking.UpdatedAt = DateTime.Now;
            booking.IsAttended = true;

            _unitOfWork.BookingRepository.Update(booking);

            var result = await _unitOfWork.SaveChangesAsync(ct);

            return result > 0 ? Result.Ok() : Result.Fail("Failed to Mark Attended");
        }
        public async Task<Result> CancelBookingAsync(int sessionId, int memberId, CancellationToken ct = default)
        {
            // 1. Session Exists
            var session = await _unitOfWork.SessionRepository.GetByIdAsync(sessionId, ct);
            if (session is null) return Result.Notfound("Session not found");

            // 2. Cancel on upcoming session only
            if(session.StartDate <=  DateTime.Now) return Result.Validation("Cannot cancel session");

            // 3. Booking exists
            var booking = await _unitOfWork.BookingRepository.FirstOrDefaultAsync(b => b.SessionId == sessionId && b.MemberId == memberId, true, ct);
            if (booking is null) return Result.Notfound("Booking Not Found");

            _unitOfWork.BookingRepository.Delete(booking);

            return await _unitOfWork.SaveChangesAsync(ct) > 0 ? Result.Ok() : Result.Fail("Failed to cancel booking");
        }

    }
}

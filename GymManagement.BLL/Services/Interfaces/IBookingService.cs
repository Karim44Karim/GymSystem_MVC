using GymManagement.BLL.Common;
using GymManagement.BLL.ViewModels.BookingViewModel;
using GymManagement.BLL.ViewModels.MembershipViewModels;
using GymManagement.BLL.ViewModels.SessionViewModels;
using GymManagement.DAL.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.BLL.Services.Interfaces
{
    public interface IBookingService
    {
        // index
        Task<Result<IEnumerable<SessionViewModel>>> GetAllSessionsAsync(CancellationToken ct = default);
        // View members for session (upcoming / ongoing)
        Task<Result<IEnumerable<MemberForSessionViewModel>>> GetMembersForSessionAsync(int sessionId, CancellationToken ct = default);
        // Get members for select list
        Task<Result<IEnumerable<MemberSelectListViewModel>>> GetMemberForDropDown(int sessoinID, CancellationToken ct = default);

        // Create booking
        Task<Result> CreateBookingAsync(CreateBookingViewModel model, CancellationToken ct = default);

        // Mark Attended
        Task<Result> MarkAttendedAsync(int sessionId, int memberId, CancellationToken ct = default);

        // Cancel booking
        Task<Result> CancelBookingAsync(int sessionId, int memberId, CancellationToken ct = default);
    }
}

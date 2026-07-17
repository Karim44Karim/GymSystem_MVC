using GymManagement.BLL.Common;
using GymManagement.BLL.ViewModels.MembershipViewModels;
using GymManagement.DAL.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.BLL.Services.Interfaces
{
    public interface IMembershipService
    {
        // Index
        Task<Result<IEnumerable<MembershipViewModel>>> GetAllMembershipAsync(CancellationToken ct);
        // Create
        Task<Result> CreateMembershipAsync(CreateMembershipViewModel model, CancellationToken ct);
        Task<Result<IEnumerable<PlanSelectListViewModel>>> GetPlansForDropDownListAsync(CancellationToken ct);
        Task<Result<IEnumerable<MemberSelectListViewModel>>> GetMembersForDropDownListAsync(CancellationToken ct);
        // Delete
        Task<Result> DeleteActiveMembershipAsync(int memberId, CancellationToken ct);

    }
}

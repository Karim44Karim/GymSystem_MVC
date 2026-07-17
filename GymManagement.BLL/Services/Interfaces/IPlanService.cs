using GymManagement.BLL.Common;
using GymManagement.BLL.ViewModels.PlanViewModels;
using GymManagement.DAL.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.BLL.Services.Interfaces
{
    public interface IPlanService
    {
        Task<Result> UpdatePlansDetailsAsyn(int id, PlanToUpdateViewModel model, CancellationToken ct=default);
        Task<Result> UpdatePlanStatusAsync(int id, CancellationToken ct = default);

        Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken ct=default);

        Task<Result<PlanToUpdateViewModel?>> GetPlanByIdAsync(int id, CancellationToken ct = default);

    }
}

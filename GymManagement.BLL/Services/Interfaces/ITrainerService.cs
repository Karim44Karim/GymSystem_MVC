using GymManagement.BLL.Common;
using GymManagement.BLL.ViewModels.TrainerViewModels;
using GymManagement.DAL.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.BLL.Services.Interfaces
{
    public interface ItrainerService
    {
        Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default);

        Task<Result> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default);
        Task <Result<TrainerViewModel?>> GetTrainerDetailsByIdAsync(int id, CancellationToken ct = default);

        Task<Result<TrainerToUpdateViewModel>> GetTrainerToUpdate(int TrainerId, CancellationToken ct = default);

        Task<Result> UpdateTrainersDetailsAsyn(int id, TrainerToUpdateViewModel model, CancellationToken ct=default);
        Task<Result> RemoveTrainerAsync(int id, CancellationToken ct = default);
    }
}

using AutoMapper;
using GymManagement.BLL.Common;
using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels.SessionViewModels;
using GymManagement.DAL.Data.Models;
using GymManagement.DAL.Data.Models.Enums;
using GymManagement.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.BLL.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public SessionService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Result> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct = default)
        {
            if (model.EndDate <= model.StartDate) return Result.Validation("EndDate Must Be After Start Date");
            if(model.StartDate<=DateTime.Now) return Result.Validation("Start Date Must Be In The Future");
            if(model.Capacity<1 || model.Capacity>25) return Result.Validation("Capacity Must Be Between 1 and 25");
            
            var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(model.TrainerId, ct);
            if(trainer is null) return Result.Notfound("Trainer Not Found");

            //var category = await _unitOfWork.GetRepository<Category>().GetByIdAsync(model.CategoryId, ct);
            //if(category is null) return Result.Notfound("Category Not Found");

            //var isValid = Enum.TryParse<Speciality>(model.CategoryId.ToString(), true, out var categorySpeciality);
            //if(!isValid || trainer.Speciality != categorySpeciality) return Result.Validation("Can Not Create This Session To This Trainer. Trainer Speciality Must Be Compatilble With Session Speciality");

            var categorySpeciality = (Speciality)model.CategoryId;

            if (trainer.Speciality != categorySpeciality) return Result.Validation("Can Not Create This Session To This Trainer. Trainer Speciality Must Be Compatilble With Session Speciality");

            var session = _mapper.Map<CreateSessionViewModel, Session>(model);

            _unitOfWork.GetRepository<Session>().Add(session);

            var result = await _unitOfWork.SaveChangesAsync(ct);

            return result > 0? Result.Ok():Result.Fail("Failed To Create Session");

        }

        public async Task<IEnumerable<SessionViewModel>?> GetAllSessionsAsync(CancellationToken ct = default)
        {
            var sessions = await _unitOfWork.SessionRepository.GetAllSessionsWithTrainerAndCategory(ct: ct);

            if (sessions == null || !sessions.Any()) return null;

            var mappedSessions = sessions.Select(s => new SessionViewModel()
            {
                Id = s.Id,
                Capacity = s.Capacity,
                CategoryName = s.Category.Name,
                TrainerName = s.Trainer.Name,
                Description = s.Description,
                EndDate = s.EndDate,
                StartDate = s.StartDate,
            });

            foreach (var session in mappedSessions)
            {
                session.AvailableSlots = session.Capacity - await _unitOfWork.SessionRepository.GetCountOfBookedSlotAsync(session.Id, ct);
                // N+1 problem
            }
            return mappedSessions;
        }

        public async Task<IEnumerable<CategorySelectViewModel>> GetCategoriesForDropDownAsync(CancellationToken ct = default)
        {
            var result = await _unitOfWork.GetRepository<Category>().GetAllAsync(ct:ct);
            return _mapper.Map<IEnumerable<CategorySelectViewModel>>(result);
        }

        public async Task<Result<SessionViewModel>> GetSessionByIdAsync(int sessionId, CancellationToken ct = default)
        {
            var session = await _unitOfWork.SessionRepository.GetSessionByIdWithTrainerAndCategoryAsync(sessionId, ct);
            if (session == null) return Result<SessionViewModel>.Notfound("Session Not Found");

            else
            {
                var mappedSession = _mapper.Map<SessionViewModel>(session);
                mappedSession.AvailableSlots = mappedSession.Capacity - await _unitOfWork.SessionRepository.GetCountOfBookedSlotAsync(sessionId, ct);
                return Result<SessionViewModel>.Ok(mappedSession);
            }
        }

        public async Task<Result<UpdateSessionViewModel>> GetSessionToUpdateAsync(int sessionId, CancellationToken ct = default)
        {
            var session = await _unitOfWork.GetRepository<Session>().GetByIdAsync(sessionId, ct);
            if(session is null) return Result<UpdateSessionViewModel>.Notfound("Session Not Found");

            if(session.StartDate <= DateTime.Now) return Result<UpdateSessionViewModel>.Validation("Can Not Update Session That Already Started");
            if(session.Bookings != null && session.Bookings.Any()) return Result<UpdateSessionViewModel>.Validation("Can Not Update Session That Already Has Bookings");
            var mappedSession = _mapper.Map<UpdateSessionViewModel>(session);
            return Result<UpdateSessionViewModel>.Ok(mappedSession);
        }
        public async Task<Result> UpdateSessionAsync(int id, UpdateSessionViewModel model, CancellationToken ct = default)
        {
            var sesssion = await _unitOfWork.SessionRepository.GetByIdAsync(id, ct);

            if(sesssion is null) return Result.Notfound("Session Not Found");
            if(sesssion.StartDate <= DateTime.Now) return Result.Validation("Can Not Update Session That Already Started");
            if(model.EndDate <= model.StartDate) return Result.Validation("EndDate Must Be After Start Date");
            
            var bookedCount = await _unitOfWork.SessionRepository.GetCountOfBookedSlotAsync(id, ct);
            if(bookedCount > 0) return Result.Validation("Can Not Update Session That Already Has Bookings");
            if(model.StartDate <= DateTime.Now) return Result.Validation("Start Date Must Be In The Future");

            var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(model.TrainerId, ct);
            if (trainer is null) return Result.Notfound("Trainer Not Found");

            var category = await _unitOfWork.GetRepository<Category>().GetByIdAsync(sesssion.CategoryId, ct);
            if (category is null) return Result.Notfound("Category Not Found");

            var isValid = Enum.TryParse<Speciality>(category?.Name, true, out var categorySpeciality);
            if (!isValid || trainer.Speciality != categorySpeciality) return Result.Validation("Can Not Create This Session To This Trainer");

            _mapper.Map(model, sesssion);
            sesssion.UpdatedAt = DateTime.Now;
            _unitOfWork.SessionRepository.Update(sesssion);

            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0 ? Result.Ok() : Result.Fail("Failed To Update Session");
        }

        public async Task<IEnumerable<TrainerSelectViewModel>> GetTrainersForDropDownAsync(CancellationToken ct = default)
        {
            var result = await _unitOfWork.GetRepository<Trainer>().GetAllAsync(ct: ct);
            return _mapper.Map<IEnumerable<TrainerSelectViewModel>>(result);
        }

        public async Task<Result> RemoveSessionAsync(int id, CancellationToken ct = default)
        {
            var sesssion = await _unitOfWork.SessionRepository.GetByIdAsync(id, ct);

            if (sesssion is null) return Result.Notfound("Session Not Found");
            if (sesssion.StartDate <= DateTime.Now) return Result.Validation("Can Not Delete Session That Already Started");

            var bookedCount = await _unitOfWork.SessionRepository.GetCountOfBookedSlotAsync(id, ct);
            if (bookedCount > 0) return Result.Validation("Can Not Delete Session That Already Has Bookings");

            _unitOfWork.SessionRepository.Delete(sesssion);

            var result = await _unitOfWork.SaveChangesAsync(ct);

            return result > 0 ? Result.Ok() : Result.Fail("Failed To Delete Session");

        }
    }
}

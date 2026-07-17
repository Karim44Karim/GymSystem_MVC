using GymManagement.BLL.Common;
using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels.TrainerViewModels;
using GymManagement.DAL.Data.Models;
using GymManagement.DAL.Data.Models.Enums;
using GymManagement.DAL.Repositories.Classes;
using GymManagement.DAL.Repositories.Interfaces;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.BLL.Services.Classes
{
    public class TrainerService : ItrainerService
    {
        private readonly IUnitOfWork _unitOfWork;

        public TrainerService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            var trainers = await _unitOfWork.GetRepository<Trainer>().GetAllAsync(ct:ct);
            if (!trainers.Any()) return [];

            var trainersViewModel = trainers.Select(t => new TrainerViewModel()
            {
                Id = t.Id,
                Name = t.Name,
                Email = t.Email,
                Phone = t.Phone,
                Specialties = t.Speciality.ToString(),
            });
            return trainersViewModel;

        }
        public async Task<Result> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            // check email
            var emailExists = await _unitOfWork.GetRepository<Trainer>().AnyAsync(t => t.Email == model.Email, ct);
            // check phone
            var phoneExists = await _unitOfWork.GetRepository<Trainer>().AnyAsync(t => t.Phone == model.Phone, ct);

            // email or phone exist return 
            if (emailExists || phoneExists) return Result.Notfound("Either Email Or phone or both are not found");

            // Else return true and add trainer
            var trainer = new Trainer()
            {
                Name = model.Name,
                Email = model.Email,
                Phone = model.Phone,
                DateOfBirth = model.DateOfBirth,
                Gender = model.Gender,
                Address = new Address()
                {
                    BuildingNumber = model.BuildingNumber,
                    Street = model.Street,
                    City = model.City,
                },
                Speciality = Enum.Parse<Speciality>(model.Specialities),
            };
            _unitOfWork.GetRepository<Trainer>().Add(trainer);

            var res = await _unitOfWork.SaveChangesAsync(ct);

            if (res>0)
                return Result.Ok();
            else
                return Result.Fail("Failed To Create Trainer");

        }

        public async Task<Result<TrainerViewModel>> GetTrainerDetailsByIdAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(id, ct);

            if (trainer == null) return Result<TrainerViewModel?>.Notfound("Trainer Not Found");

            var model = new TrainerViewModel()
            {
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.Phone,
                DateOfBirth = trainer.DateOfBirth.ToString(),
                Address = $"{trainer.Address.BuildingNumber} - {trainer.Address.Street} - {trainer.Address.City}",
                Specialties = trainer.Speciality.ToString(),
            }; 

            return Result<TrainerViewModel>.Ok(model);
        }

        public async Task<Result<TrainerToUpdateViewModel>> GetTrainerToUpdate(int TrainerId, CancellationToken ct = default)
        {
            var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(TrainerId, ct);
            if (trainer == null) return Result<TrainerToUpdateViewModel>.Notfound("Trainer Not Found");

            var model = new TrainerToUpdateViewModel()
            {
                Name = trainer.Name,
                Phone = trainer.Phone,
                Email = trainer.Email,
                BuildingNumber = trainer.Address.BuildingNumber,
                Street = trainer.Address.Street,
                City = trainer.Address.City,
                Sepciality = trainer.Speciality.ToString(),
            };

            return Result< TrainerToUpdateViewModel>.Ok(model);
        }

        public async Task<Result> UpdateTrainersDetailsAsyn(int id, TrainerToUpdateViewModel model, CancellationToken ct = default)
        {
            var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(id, ct);

            if (trainer == null) return Result.Notfound("Trainer Not Found");

            var phoneExists = await _unitOfWork.GetRepository<Trainer>().AnyAsync(t=>t.Phone == model.Phone && t.Id!=id);
            var emailExists = await _unitOfWork.GetRepository<Trainer>().AnyAsync(t => t.Email == model.Email && t.Id !=id);

            if (phoneExists || emailExists) return Result.Notfound("Phone Not Found Or Email Not Found");

            trainer.Email = model.Email;
            trainer.Phone = model.Phone;
            trainer.Address.BuildingNumber = model.BuildingNumber;
            trainer.Address.Street = model.Street;
            trainer.Address.City = model.City;
            trainer.Speciality = Enum.Parse<Speciality>(model.Sepciality);
            trainer.UpdatedAt = DateTime.Now;

            _unitOfWork.GetRepository<Trainer>().Update(trainer);

            var result = await _unitOfWork.SaveChangesAsync(ct);

            return result > 0? Result.Ok():Result.Fail("Failed To Update Trainer");
        }
        
        public async Task<Result> RemoveTrainerAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(id, ct);
            if(trainer  == null) return Result.Notfound("Trainer Not Found");

            var hasFuterSession = await _unitOfWork.GetRepository<Session>().AnyAsync(s=>s.TrainerId == id && s.StartDate > DateTime.Now, ct);

            if (hasFuterSession) return Result.Notfound("Future Sessions Not Found");

            _unitOfWork.GetRepository<Trainer>().Delete(trainer);

            var result = await _unitOfWork.SaveChangesAsync(ct);

            return result > 0 ? Result.Ok() : Result.Fail("Failed To Remove Trainer");

        }

    }
}

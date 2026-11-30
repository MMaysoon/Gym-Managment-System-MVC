using AutoMapper;
using GymManagementSystem.BLL.Common;
using GymManagementSystem.BLL.IServices;
using GymManagementSystem.BLL.ViewModels.TrainerViewModels;
using GymManagementSystem.DAL.Repositories.IRepo;
using GymManagmentSystem.DAL.Models;


namespace GymManagementBLL.Services.Classes
{
	public class TrainerService : ITrainerService
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMapper _mapper;

		public TrainerService(IUnitOfWork unitOfWork, IMapper mapper)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
		}

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            var trainers = await _unitOfWork.GetRepository<Trainer>().GetAllAsync(ct: ct);
            return _mapper.Map<IEnumerable<TrainerViewModel>>(trainers);
        }
        public async Task<TrainerViewModel?> GetTrainerDetailsAsync(int trainerId, CancellationToken ct = default)
        {
            var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(trainerId);
            return trainer is null ? null : _mapper.Map<TrainerViewModel>(trainer);
        }
        public async Task<Result> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            var repo = _unitOfWork.GetRepository<Trainer>();

            if (await repo.AnyAsync(t => t.Email == model.Email))
                return Result.Fail("A trainer with this email already exists.");
            if (await repo.AnyAsync(t => t.Phone == model.Phone))
                return Result.Fail("A trainer with this phone number already exists.");

            var entity = _mapper.Map<Trainer>(model);
            repo.AddAsync(entity);

            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0 ? Result.OK() : Result.Fail("Failed To Create Trainer");
        }

        public async Task<TrainerToUpdateViewModel?> GetTrainerToUpdateAsync(int trainerId, CancellationToken ct = default)
        {
            var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(trainerId);
            return trainer is null ? null : _mapper.Map<TrainerToUpdateViewModel>(trainer);
        }
        public async Task<Result> RemoveTrainerAsync(int trainerId, CancellationToken ct = default)
        {
            var repo = _unitOfWork.GetRepository<Trainer>();
            var trainer = await repo.GetByIdAsync(trainerId);
            if (trainer is null) return Result.NotFound("Trainer not found.");

            var hasFutureSessions = await _unitOfWork.GetRepository<Session>()
                .AnyAsync(s => s.TrainerId == trainerId && s.StartDate > DateTime.Now);
            if (hasFutureSessions)
                return Result.Fail("Cannot delete a trainer with upcoming sessions.");

            repo.DeleteAsync(trainer);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.OK();
        }
  
        public async Task<Result> UpdateTrainerDetailsAsync(int trainerId, TrainerToUpdateViewModel model, CancellationToken ct = default)
        {
            var repo = _unitOfWork.GetRepository<Trainer>();
            var trainer = await repo.GetByIdAsync(trainerId);
            if (trainer is null) return Result.NotFound("Trainer not found.");

            // BUG FIX from original: original code checked against MemberEntity (wrong table).
            if (await repo.AnyAsync(t => t.Email == model.Email && t.Id != trainerId))
                return Result.Fail("Another trainer is already using this email.");
            if (await repo.AnyAsync(t => t.Phone == model.Phone && t.Id != trainerId))
                return Result.Fail("Another trainer is already using this phone number.");

            _mapper.Map(model, trainer);
			trainer.UpdatedAt = DateTime.Now;
            repo.UpdateAsync(trainer);

            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0 ? Result.OK() :  Result.Fail("Failed To Update Trainer");
        }

	}
}

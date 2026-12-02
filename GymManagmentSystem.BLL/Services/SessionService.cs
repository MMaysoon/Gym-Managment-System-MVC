
using AutoMapper;
using GymManagementSystem.BLL.Common;
using GymManagementSystem.BLL.IServices;
using GymManagementSystem.BLL.ViewModels.SessionViewModels;
using GymManagementSystem.DAL.Repositories.IRepo;
using GymManagmentSystem.DAL.Models;
using GymManagmentSystem.DAL.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.BLL.Services
{
    public class SessionService:ISessionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public SessionService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SessionViewModel>?> GetAllSessionsAsync()
        {
            var sessions = await _unitOfWork.SessionRepository.GetAllSessionsWithTrainerAndCategoryAsync();
            if (sessions?.Any() != true) return null;
            sessions = sessions.OrderByDescending(x => x.StartDate);
            var MappingSessions = _mapper.Map<IEnumerable<SessionViewModel>>(sessions);
            foreach (var session in MappingSessions)
            {
                session.AvailableSlots = session.Capacity - (await _unitOfWork.SessionRepository.GetCountOfBookedSlotsAsync(session.Id ));
            }
            return MappingSessions;
        }

        public async Task<SessionViewModel?> GetSessionByIdAsync(int SessionId)
        {
            var session = await _unitOfWork.SessionRepository.GetSessionWithTrainerAndCategoryAsync(SessionId);
            if (session == null) return null;
            var MappingSession = _mapper.Map<Session, SessionViewModel>(session);
            MappingSession.AvailableSlots = MappingSession.Capacity - (await _unitOfWork.SessionRepository.GetCountOfBookedSlotsAsync(session.Id));
            return MappingSession;

        }

        public async Task<UpdateSessionViewModel?> GetSessionToUpdateAsync(int SessionId)
        {
            var session = await _unitOfWork.GetRepository<Session>().GetByIdAsync(SessionId);
            if (session is null) return null;
            if (!await IsSessionAvabiableForUpdatingAsync(session)) return null;
            return _mapper.Map<UpdateSessionViewModel>(session);
        }
        #region Helper Methods
        private async Task<bool> IsSessionAvabiableForUpdatingAsync(Session session)
        {
            if (session.StartDate <= DateTime.Now) return false;
            var Booked = await _unitOfWork.SessionRepository.GetCountOfBookedSlotsAsync(session.Id);
            return Booked == 0;

        }
        #endregion
        public async Task<Result> CreateSessionAsync(CreateSessionViewModel model)
        {
            if (model.EndDate <= model.StartDate)
            {
                return Result.Validation("End Date Must Be after start date");
            }
            if (model.StartDate <= DateTime.Now)
                return Result.Validation("Start Date Must Be In The Future");

            var TrainerRepo = _unitOfWork.GetRepository<Trainer>();
            var Trainer = await TrainerRepo.GetByIdAsync(model.TrainerId);


            if (Trainer is null)
                return Result.NotFound("Invalid Trainer Id");
            var CategoryRepo = _unitOfWork.GetRepository<Category>();
            var Category = await CategoryRepo.GetByIdAsync(model.CategoryId);
            if (Category is null)
                return Result.NotFound("Category Not Found");
            if (!TrainerMatchesCategory(Trainer, Category.CategoryName))
                return Result.Validation("Trainer Speciality Does Not Match Session Category");

            var session = _mapper.Map<Session>(model);
            var AffectedRows = await _unitOfWork.GetRepository<Session>().AddAsync(session);

            return AffectedRows > 0 ? Result.OK() : Result.Fail("Failed To Create Session");
        }

        public async Task<Result> UpdateSessionAsync(int id, UpdateSessionViewModel model)
        {
            var sessionRepo = _unitOfWork.GetRepository<Session>();
            var Session = await sessionRepo.GetByIdAsync(id);
            if (Session is null) return Result.NotFound("Session Not Found");
            if (Session.StartDate <= DateTime.Now)
                return Result.Fail("Cannot Update Session That Has Already Started");

            var BookedCount = await _unitOfWork.SessionRepository.GetCountOfBookedSlotsAsync(id);
            if (BookedCount > 0) return Result.Fail("Can Not Update A Session That Has Bookings");

            if (model.EndDate <= model.StartDate)
                return Result.Validation("End Date Must Be After start Date");

            if (model.StartDate <= DateTime.Now)
                return Result.Validation("Start Date Must Be In The Future");

            var TrainerRepo = _unitOfWork.GetRepository<Trainer>();
            var Trainer = await TrainerRepo.GetByIdAsync(model.TrainerId);


            if (Trainer is null)
                return Result.NotFound("Invalid Trainer Id");
            var CategoryRepo = _unitOfWork.GetRepository<Category>();
            var Category = await CategoryRepo.GetByIdAsync(Session.CategoryId);
            if (Category is null)
                return Result.NotFound("Category Not Found");
            if (!TrainerMatchesCategory(Trainer, Category.CategoryName))
                return Result.Validation("Trainer Speciality Does Not Match Session Category");

            _mapper.Map(model, Session);
            Session.UpdatedAt = DateTime.Now;
            var AffectedRows = await sessionRepo.UpdateAsync(Session);

            return AffectedRows > 0 ? Result.OK() : Result.Fail("Failed To Create Session");


        }

        public async Task<Result> RemoveSessionAsync(int SessionId)
        {
            var sessionRepo = _unitOfWork.GetRepository<Session>();
            var Session = await sessionRepo.GetByIdAsync(SessionId);
            if (Session is null) return Result.NotFound("Session Not Found");

            if (Session.EndDate >= DateTime.Now)
                return Result.Fail("Can Not Delete A Session That Has Not Yest Ended");
            var BookedCount = await _unitOfWork.SessionRepository.GetCountOfBookedSlotsAsync(SessionId);

            if (BookedCount > 0) return Result.Fail("Can Not Delete A session That Has Booking");

            var AffectedRows = await sessionRepo.DeleteAsync(Session);

            return AffectedRows > 0 ? Result.OK() : Result.Fail("Failed To Create Session");

        }

        public async Task<IEnumerable<CategorySelectViewModel>> GetCategoriesForDropDownAsync()
        {
            var categories = await _unitOfWork.GetRepository<Category>().GetAllAsync();
            return categories
                .OrderBy(category => category.CategoryName)
                .Select(category => new CategorySelectViewModel
                {
                    Id = category.Id,
                    CategoryName = category.CategoryName
                })
                .ToList();
        }

        private static bool TrainerMatchesCategory(Trainer trainer, string categoryName)
        {
            var normalizedName = categoryName.Trim();
            if (Enum.TryParse<Specialist>(normalizedName, true, out var categorySpecialty))
                return trainer.speciality == categorySpecialty;

            return normalizedName.Equals("Cardio", StringComparison.OrdinalIgnoreCase)
                    || normalizedName.Equals("Strength", StringComparison.OrdinalIgnoreCase)
                ? trainer.speciality == Specialist.GeneralFitness
                : false;
        }

        public async Task<IEnumerable<TrainerSelectViewModel>> GetTrainersForDropDownAsync()
        {
            var trainers = await _unitOfWork.GetRepository<Trainer>().GetAllAsync();

            return _mapper.Map<IEnumerable<TrainerSelectViewModel>>(trainers);
        }
        public async Task<AnalyticsViewModel> GetAnalyticsAsync()
        {
            var membersRepo = _unitOfWork.GetRepository<Member>();
            var trainerRepo = _unitOfWork.GetRepository<Trainer>();
            var sessionRepo = _unitOfWork.GetRepository<Session>();

            var allMembers = await membersRepo.GetAllAsync();
            var allSessions = await sessionRepo.GetAllAsync();
            var allTrainers = await trainerRepo.GetAllAsync();

            var now = DateTime.Now;

            return new AnalyticsViewModel
            {
                TotalMembers = allMembers.Count(),
                ActiveMembers = allMembers.Count(x => x.IsActive),
                TotalTrainers = allTrainers.Count(),
                UpcomingSessions = allSessions.Count(x => x.StartDate > now),
                OngoingSessions = allSessions.Count(x => x.StartDate <= now && x.EndDate >= now),
                CompletedSessions = allSessions.Count(x => x.EndDate < now)
            };
        }
    }
}

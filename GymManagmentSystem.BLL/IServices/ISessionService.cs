using GymManagementSystem.BLL.Common;
using GymManagementSystem.BLL.ViewModels.SessionViewModels;


namespace GymManagementSystem.BLL.IServices
{
    public interface ISessionService
    {
        Task<IEnumerable<SessionViewModel>?> GetAllSessionsAsync();
        Task<SessionViewModel?> GetSessionByIdAsync(int SessionId);
        Task<UpdateSessionViewModel?> GetSessionToUpdateAsync(int SessionId);
        Task<Result> CreateSessionAsync(CreateSessionViewModel model);
        Task<Result> UpdateSessionAsync(int id, UpdateSessionViewModel model);
        Task<Result> RemoveSessionAsync(int SessionId);
        Task<IEnumerable<TrainerSelectViewModel>> GetTrainersForDropDownAsync();
        Task<IEnumerable<CategorySelectViewModel>> GetCategoriesForDropDownAsync();
        Task<AnalyticsViewModel> GetAnalyticsAsync();

    }
}

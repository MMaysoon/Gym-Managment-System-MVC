using GymManagementBLL.ViewModels.AnalyticsViewModels;

namespace GymManagementSystem.BLL.IServices
{
	public interface IAnalyticsService
	{
        Task<AnalyticsViewModel> GetAnalyticsDataAsync(CancellationToken ct = default);
    }
}

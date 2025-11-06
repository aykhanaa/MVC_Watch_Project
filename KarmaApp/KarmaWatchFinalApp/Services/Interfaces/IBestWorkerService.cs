using KarmaWatchFinalApp.ViewModels.BestWorker;

namespace KarmaWatchFinalApp.Services.Interfaces
{
    public interface IBestWorkerService
    {
        Task<BestWorkerVM> GetDataAsync();
        Task<BestWorkerVM> GetByIdAsync(int id);
        Task EditAsync(BestWorkerEditVM request);
    }
}

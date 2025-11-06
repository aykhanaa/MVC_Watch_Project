using KarmaWatchFinalApp.ViewModels.Reapir;

namespace KarmaWatchFinalApp.Services.Interfaces
{
    public interface IRepairService
    {
        Task<RepairVM> GetDataAsync();
        Task<RepairVM> GetByIdAsync(int id);
        Task EditAsync(RepairEditVM request);
    }
}

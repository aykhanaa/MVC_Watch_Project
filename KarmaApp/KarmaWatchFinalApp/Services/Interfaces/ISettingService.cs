using KarmaWatchFinalApp.Models;
using KarmaWatchFinalApp.ViewModels.Setting;

namespace KarmaWatchFinalApp.Services.Interfaces
{
    public interface ISettingService
    {
        Dictionary<string, string> GetSettings();
        Task<List<Setting>> GetAllAsync();

        Task<Setting> GetByIdAsync(int id);
        Task EditAsync(SettingEditVM setting);
    }
}

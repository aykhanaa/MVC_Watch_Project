using KarmaWatchFinalApp.ViewModels.Essence;
using KarmaWatchFinalApp.ViewModels.Team;

namespace KarmaWatchFinalApp.Services.Interfaces
{
    public interface ITeamService
    {
        Task<List<TeamVM>> GetAllAsync();
        Task<TeamVM> GetByIdAsync(int id);
        Task EditAsync(TeamEditVM request);
        Task CreateAsync(TeamCreateVM request);
        Task DeleteAsync(int id);
    }
}

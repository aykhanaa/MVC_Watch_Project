using KarmaWatchFinalApp.Models;
using KarmaWatchFinalApp.ViewModels.Slider;

namespace KarmaWatchFinalApp.Services.Interfaces
{
    public interface ISliderService
    {
        Task<List<SliderVM>> GetAllAsync();
        Task<SliderVM> GetByIdAsync(int id);
        Task CreateAsync(SliderCreateVM request);
        Task DeleteAsync(int id);
        Task EditAsync(SliderEditVM request);
    }
}

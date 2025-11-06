using KarmaWatchFinalApp.ViewModels.Collection;

namespace KarmaWatchFinalApp.Services.Interfaces
{
    public interface ICollectionService
    {
        Task<CollectionVM> GetDataAsync();
        Task<CollectionVM> GetByIdAsync(int id);
        Task EditAsync(CollectionEditVM request);
    }
}

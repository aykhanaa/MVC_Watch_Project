using KarmaWatchFinalApp.ViewModels.Contact;

namespace KarmaWatchFinalApp.Services.Interfaces
{
    public interface IContactService
    {
        Task CreateAsync(ContactMessageCreateVM contact);
        Task<List<ContactMessageVM>> GetAllMessagesAsync();
        Task DeleteAsync(int id);
        Task<ContactMessageVM> GetMessageByIdAsync(int id);
    }
}

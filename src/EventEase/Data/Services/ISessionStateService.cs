using Microsoft.JSInterop;

namespace EventEase.Data.Services
{
    public interface ISessionStateService
    {
        Guid? SelectedEventId { get; set; }
        string? CurrentUserName { get; set; }

        Task SaveAsync(IJSRuntime? jsRuntime);
        Task LoadAsync(IJSRuntime? jsRuntime);
    }
}

using System.Text.Json;
using Microsoft.JSInterop;

namespace EventEase.Data.Services
{
    /// <summary>
    /// Scoped session state persisted minimally to localStorage in WASM.
    /// Save/Load require an IJSRuntime instance available in browser runtime.
    /// </summary>
    public class SessionStateService : ISessionStateService
    {
        private const string STORAGE_KEY = "eventease.session";
        public Guid? SelectedEventId { get; set; }
        public string? CurrentUserName { get; set; }

        public Task LoadAsync(IJSRuntime? jsRuntime)
        {
            if (jsRuntime == null)
                return Task.CompletedTask;

            return LoadInternalAsync(jsRuntime);
        }

        public Task SaveAsync(IJSRuntime? jsRuntime)
        {
            if (jsRuntime == null)
                return Task.CompletedTask;

            return SaveInternalAsync(jsRuntime);
        }

        private async Task LoadInternalAsync(IJSRuntime js)
        {
            try
            {
                var json = await js.InvokeAsync<string?>("localStorage.getItem", STORAGE_KEY);
                if (!string.IsNullOrEmpty(json))
                {
                    var dto = JsonSerializer.Deserialize<SessionDto>(json);
                    SelectedEventId = dto?.SelectedEventId;
                    CurrentUserName = dto?.CurrentUserName;
                }
            }
            catch
            {
                // swallow - not critical
            }
        }

        private async Task SaveInternalAsync(IJSRuntime js)
        {
            try
            {
                var dto = new SessionDto { SelectedEventId = SelectedEventId, CurrentUserName = CurrentUserName };
                var json = JsonSerializer.Serialize(dto);
                await js.InvokeVoidAsync("localStorage.setItem", STORAGE_KEY, json);
            }
            catch
            {
                // swallow - not critical
            }
        }

        private class SessionDto
        {
            public Guid? SelectedEventId { get; set; }
            public string? CurrentUserName { get; set; }
        }
    }
}

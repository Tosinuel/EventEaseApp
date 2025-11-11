using EventEase.Data.Models;

namespace EventEase.Data.Services
{
    public interface IMockEventService
    {
        /// <summary>Get a page of events and the total count.</summary>
        Task<(IEnumerable<EventModel> Items, int TotalCount)> GetEventsAsync(int page, int pageSize, string? search = null);

        /// <summary>Get a single event by id.</summary>
        Task<EventModel?> GetEventByIdAsync(Guid id);

        /// <summary>Get all events - useful for performance tests.</summary>
        Task<IEnumerable<EventModel>> GetAllAsync();
    }
}

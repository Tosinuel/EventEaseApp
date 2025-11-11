using EventEase.Data.Models;

namespace EventEase.Data.Services
{
    /// <summary>
    /// In-memory deterministic mock event store for paging and performance tests.
    /// </summary>
    public class MockEventService : IMockEventService
    {
        private readonly List<EventModel> _events;

        /// <summary>
        /// Create a mock service with a deterministic list of events.
        /// </summary>
        public MockEventService(int seedCount = 200)
        {
            _events = TestHelpers.TestDataGenerator.GenerateEvents(seedCount).ToList();
        }

        public Task<EventModel?> GetEventByIdAsync(Guid id)
        {
            var e = _events.FirstOrDefault(x => x.Id == id);
            return Task.FromResult(e);
        }

        public Task<IEnumerable<EventModel>> GetAllAsync()
        {
            return Task.FromResult<IEnumerable<EventModel>>(_events);
        }

        public Task<(IEnumerable<EventModel> Items, int TotalCount)> GetEventsAsync(int page, int pageSize, string? search = null)
        {
            IEnumerable<EventModel> q = _events;
            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLowerInvariant();
                q = q.Where(e => (e.Title ?? string.Empty).ToLowerInvariant().Contains(s) || (e.Description ?? string.Empty).ToLowerInvariant().Contains(s));
            }

            var total = q.Count();
            var items = q.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            return Task.FromResult<(IEnumerable<EventModel>, int)>((items, total));
        }
    }
}

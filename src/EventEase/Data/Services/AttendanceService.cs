using System.Text.RegularExpressions;
using EventEase.Data.Models;

namespace EventEase.Data.Services
{
    /// <summary>
    /// Simple in-memory attendance service with server-side validation.
    /// </summary>
    public class AttendanceService : IAttendanceService
    {
        private readonly List<AttendanceRecord> _records = new();
        private readonly IMockEventService _events;
        private readonly object _lock = new();

        public AttendanceService(IMockEventService? events = null)
        {
            // support DI-less tests by allowing null; tests should pass mock in if needed.
            _events = events ?? new MockEventService(50);
        }

        public Task<IEnumerable<AttendanceRecord>> GetAttendanceForEventAsync(Guid eventId)
        {
            IEnumerable<AttendanceRecord> items;
            lock (_lock)
            {
                items = _records.Where(r => r.EventId == eventId).ToList();
            }
            return Task.FromResult(items);
        }

        public Task<int> GetAttendanceCountAsync(Guid eventId)
        {
            int c;
            lock (_lock)
            {
                c = _records.Count(r => r.EventId == eventId);
            }
            return Task.FromResult(c);
        }

        public async Task<(bool Success, List<string> Errors)> RegisterAsync(RegisterModel model)
        {
            var errors = new List<string>();
            // Basic server-side validation
            if (model.EventId == Guid.Empty)
                errors.Add("Invalid event id.");

            if (string.IsNullOrWhiteSpace(model.Name))
                errors.Add("Name is required.");

            if (string.IsNullOrWhiteSpace(model.Email) || !IsValidEmail(model.Email))
                errors.Add("A valid email is required.");

            var ev = await _events.GetEventByIdAsync(model.EventId);
            if (ev == null)
                errors.Add("Event not found.");

            if (errors.Any())
                return (false, errors);

            lock (_lock)
            {
                var existing = _records.FirstOrDefault(r => r.EventId == model.EventId && r.Email.Equals(model.Email, StringComparison.OrdinalIgnoreCase));
                if (existing != null)
                {
                    errors.Add("You have already registered for this event with that email.");
                    return (false, errors);
                }

                var count = _records.Count(r => r.EventId == model.EventId);
                if (count >= ev!.Capacity)
                {
                    errors.Add("Event is full.");
                    return (false, errors);
                }

                // Accept registration
                _records.Add(new AttendanceRecord
                {
                    EventId = model.EventId,
                    Name = model.Name,
                    Email = model.Email,
                    RegisteredAt = DateTime.UtcNow
                });
            }

            return (true, errors);
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                // Simple regex to validate
                return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
            }
            catch
            {
                return false;
            }
        }
    }
}

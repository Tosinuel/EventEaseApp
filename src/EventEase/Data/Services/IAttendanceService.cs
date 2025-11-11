using EventEase.Data.Models;

namespace EventEase.Data.Services
{
    public interface IAttendanceService
    {
        Task<(bool Success, List<string> Errors)> RegisterAsync(RegisterModel model);
        Task<int> GetAttendanceCountAsync(Guid eventId);
        Task<IEnumerable<AttendanceRecord>> GetAttendanceForEventAsync(Guid eventId);
    }
}

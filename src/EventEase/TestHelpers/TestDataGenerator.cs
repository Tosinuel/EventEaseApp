using EventEase.Data.Models;

namespace EventEase.TestHelpers
{
    public static class TestDataGenerator
    {
        public static IEnumerable<EventModel> GenerateEvents(int count = 200)
        {
            var list = new List<EventModel>(count);
            var baseDate = DateTime.UtcNow.Date.AddDays(1);
            for (int i = 1; i <= count; i++)
            {
                var id = deterministicGuid(i);
                list.Add(new EventModel
                {
                    Id = id,
                    Title = $"Sample Event {i}",
                    Date = baseDate.AddDays(i % 30).AddHours(9 + (i % 8)),
                    Location = $"Conference Room {((i % 10) + 1)}",
                    Description = $"This is a sample description for event {i}. It is intended for testing and demonstrates long descriptions that may be truncated in card views.",
                    Capacity = 20 + (i % 80),
                    Tags = new List<string> { "corporate", "networking" }
                });
            }
            return list;
        }

        private static Guid deterministicGuid(int seed)
        {
            // Simple deterministic GUID generator for stable tests
            var bytes = new byte[16];
            var buffer = BitConverter.GetBytes(seed);
            Array.Copy(buffer, 0, bytes, 0, Math.Min(buffer.Length, 16));
            return new Guid(bytes);
        }
    }
}

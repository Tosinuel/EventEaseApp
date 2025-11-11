using System.ComponentModel.DataAnnotations;

namespace EventEase.Data.Models
{
    /// <summary>
    /// Represents an event listing.
    /// </summary>
    public class EventModel
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string Location { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public List<string>? Tags { get; set; }
        public string? ImageUrl { get; set; }
    }
}

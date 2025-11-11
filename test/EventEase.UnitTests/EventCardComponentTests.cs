using System;
using Bunit;
using EventEase.Shared;
using EventEase.Data.Models;
using Xunit;

namespace EventEase.UnitTests
{
    public class EventCardComponentTests : IDisposable
    {
        private readonly Bunit.BunitContext _ctx = new();

        public void Dispose() => _ctx.Dispose();

        [Fact]
        public void Renders_With_Complete_Data()
        {
            var model = new EventModel { Id = Guid.NewGuid(), Title = "T1", Date = DateTime.UtcNow.AddDays(1), Location = "L1", Description = "Desc", Capacity = 10 };
            var cut = _ctx.Render<EventCard>(parameters => parameters.Add(p => p.Event, model));
            Assert.Contains("T1", cut.Markup);
        }

        [Fact]
        public void Renders_With_Null_Data_Gracefully()
        {
            var cut = _ctx.Render<EventCard>(parameters => parameters.Add<EventModel?>(p => p.Event, null));
            Assert.Contains("Event data unavailable", cut.Markup);
        }
    }
}

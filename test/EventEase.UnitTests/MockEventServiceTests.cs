using System;
using System.Threading.Tasks;
using System.Linq;
using EventEase.Data.Services;
using Xunit;

namespace EventEase.UnitTests
{
    public class MockEventServiceTests
    {
        [Fact]
        public async Task Paging_Returns_Expected_Count()
        {
            var svc = new MockEventService(50);
            var (items, total) = await svc.GetEventsAsync(1, 10);
            Assert.Equal(50, total);
            Assert.Equal(10, items.Count());
        }

        [Fact]
        public async Task GetEventById_Returns_Null_For_Unknown()
        {
            var svc = new MockEventService(10);
            var ev = await svc.GetEventByIdAsync(Guid.NewGuid());
            Assert.Null(ev);
        }
    }
}

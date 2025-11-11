using EventEase.Data.Models;
using Xunit;

namespace EventEase.UnitTests
{
    public class EventModelTests
    {
        [Fact]
        public void EventModel_Defaults_DoNotThrow()
        {
            var e = new EventModel();
            Assert.NotNull(e.Title);
            Assert.NotNull(e.Location);
            Assert.NotNull(e.Description);
        }
    }
}

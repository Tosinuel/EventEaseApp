using System;
using System.Threading.Tasks;
using System.Linq;
using EventEase.Data.Models;
using EventEase.Data.Services;
using Xunit;

namespace EventEase.UnitTests
{
    public class AttendanceServiceTests
    {
        [Fact]
        public async Task Register_Succeeds_For_Valid()
        {
            var events = new MockEventService(5);
            var svc = new AttendanceService(events);
            var first = (await events.GetAllAsync()).First();
            var model = new RegisterModel { EventId = first.Id, Name = "Test", Email = "test@example.com", AcceptTerms = true };
            var (ok, errors) = await svc.RegisterAsync(model);
            Assert.True(ok);
            Assert.Empty(errors);
        }

        [Fact]
        public async Task Register_Fails_On_Duplicate()
        {
            var events = new MockEventService(5);
            var svc = new AttendanceService(events);
            var first = (await events.GetAllAsync()).First();
            var model = new RegisterModel { EventId = first.Id, Name = "Test", Email = "dup@example.com", AcceptTerms = true };
            var r1 = await svc.RegisterAsync(model);
            var r2 = await svc.RegisterAsync(model);
            Assert.True(r1.Success);
            Assert.False(r2.Success);
            Assert.Contains(r2.Errors, e => e.Contains("already registered"));
        }
    }
}

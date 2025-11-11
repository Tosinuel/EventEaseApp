using EventEase.Data.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.Extensions.DependencyInjection;
using EventEase;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Register services
builder.Services.AddSingleton<IMockEventService>(sp => new MockEventService(seedCount: 200));
builder.Services.AddSingleton<IAttendanceService, AttendanceService>();
builder.Services.AddScoped<ISessionStateService, SessionStateService>();
builder.Services.AddHttpClient();

await builder.Build().RunAsync();

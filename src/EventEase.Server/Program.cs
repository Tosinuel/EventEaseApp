using EventEase.Data.Services;
var builder = WebApplication.CreateBuilder(args);

// Server-side services and pages for prerendering
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

// Register shared services for server-side usage (same implementations used by client)
builder.Services.AddSingleton<IMockEventService>(sp => new MockEventService(seedCount: 200));
builder.Services.AddSingleton<IAttendanceService, AttendanceService>();
builder.Services.AddScoped<ISessionStateService, SessionStateService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.MapRazorPages();
// Fallback to the host page which prerenders the WebAssembly app
app.MapFallbackToPage("/_Host");

app.Run();

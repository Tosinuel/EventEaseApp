# EventEase

EventEase is a Blazor Hybrid (Prerender + WebAssembly) sample application for corporate and social event management.

Overview
- Hybrid prerender + WASM: fast first paint + client interactivity.
- Browse events (virtualized or paged), view details, and register with validation.

Run locally
1. dotnet restore
2. dotnet build
3. dotnet run --project src/EventEase

Run tests
- Unit tests: dotnet test ./test/EventEase.UnitTests
- Integration (scaffold): dotnet test ./test/EventEase.IntegrationTests

Change mock dataset size
- Edit the seedCount passed to MockEventService in `Program.cs` or use a configuration override when registering the service.

Deployment
- dotnet publish -c Release -o publish
- Consider AOT for WASM to improve startup (test size impact).

Production checklist
- Ensure HTTPS, remove any debug-only endpoints, enable logging/monitoring, run performance tests with large datasets.

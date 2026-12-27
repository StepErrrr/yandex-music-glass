# Contributing

Build with the pinned .NET 10 SDK on Windows. Run `dotnet run --project tests -c Release`. Include a regression test for behavior changes. For visual changes use `dotnet run --project tests -c Release -- shots` on an interactive desktop. The optional live harness starts playback on a paused recognized session and tries to pause it again. Only use it with permission. Never include personal media, tokens, local paths or logs in a pull request.

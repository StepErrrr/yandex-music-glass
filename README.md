![Yandex Music Glass](assets/banner.svg)

[По-русски](README.ru.md) · [Download beta 1](https://github.com/StepErrrr/yandex-music-glass/releases/tag/v0.1.0-beta.1) · [Test report](docs/QA.md)

A floating music controller for Windows 11 x64. Hover over the island for transport controls, expand to follow a local lyric file, or switch to a click-through capsule for games. The translucent material uses layered gradients and artwork colors. No desktop capture or native backdrop blur.

![Compact island](assets/mode0.png)

![Standard controls](assets/mode1.png)
![Expanded lyrics panel](assets/mode2.png)

Real WPF renders with no track selected. The artwork, title and audio graph depend on your media session.

## Install

1. Download the [per-user installer](https://github.com/StepErrrr/yandex-music-glass/releases/download/v0.1.0-beta.1/YandexMusicGlass-Setup-x64.exe) or unzip the [portable build](https://github.com/StepErrrr/yandex-music-glass/releases/download/v0.1.0-beta.1/YandexMusicGlass-Portable-x64.zip) into a writable folder. The .NET runtime is included.
2. Compare `Get-FileHash .\YandexMusicGlass-Setup-x64.exe` with SHA256SUMS.txt on the release page. The beta is unsigned. Windows may warn about an unknown publisher. Keep SmartScreen enabled.
3. Run setup or open YandexMusicGlass.exe from the extracted folder. Start playback, hover over the widget and click the chevron. Drag the title to reposition. Right-click for the tray menu. Exit before upgrading. Settings and imported files remain in `%LOCALAPPDATA%\YandexMusicGlass` after uninstall.

## Sources

| Source | Selection | Evidence |
|---|---|---|
| Modified Windows client | Automatic for recognized identity | Metadata, art, play and pause tested |
| Official Windows client | Known identity or manual | Requires verification |
| Chrome, Edge, Yandex Browser, Firefox | Manual in expanded view or Settings → Music | Requires a Windows session. Yandex web playback unverified |

Windows may combine tabs or change the active tab. Verify the track before sending commands. A manual selection is session-specific. Reselect after restart. No browser extension is included or required for GSMTC. No account access. Unsupported transport buttons are disabled. Windows does not expose Likes or online lyrics here.

## Controls and privacy

- Ctrl+Alt with P, Left or Right controls playback. D switches layouts, T toggles lyrics, G toggles gaming mode. Ctrl+Alt+Shift+M hides or shows the widget. Change shortcuts in Settings.
- Import UTF-8 LRC or TXT up to 512 KiB for the current track. Untimed text scrolls manually.
- The volume button changes **system output**. The visualizer analyzes **all audio on the default output** in memory during visible compact or expanded playback. Choose spectrum, wave, equalizer, glow or off. Gaming mode stops capture and enables click-through. Restore mouse input via the tray.
- GitHub update checks are optional. Downloads and installation remain manual. Startup is opt-in. No telemetry or audio uploads.

## FAQ and troubleshooting

**No track?** Start playback, check Windows media controls, then select the session manually. A browser may publish only one tab. **No graph?** Check the default device, playback state and performance preferences. **Widget missing?** Use the tray, disable hide on pause and check shortcut conflicts. **Games?** Try windowed or borderless mode. No game injection. Exclusive fullscreen and specific games are unverified.

## Build and contribute

Windows 11 x64, .NET SDK 10.0.405, PowerShell 7. Run `dotnet restore src --locked-mode`, `dotnet build src -c Release` and `dotnet run --project tests -c Release`. To package, run `./scripts/package.ps1 -Compiler 'C:\path\to\ISCC.exe'` with Inno Setup 6 (tested with 6.7.3) in a clean checkout.

[Contributing](CONTRIBUTING.md) · [Private security reports](SECURITY.md) · [MIT](LICENSE) · [Third-party notices](THIRD-PARTY.md)

Yandex Music Glass is an independent, unofficial project and is not affiliated with Yandex or Apple. All trademarks belong to their respective owners.

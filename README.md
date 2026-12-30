![Yandex Music Glass](assets/banner.svg)

[По-русски](README.ru.md) · [Download beta 3](https://github.com/StepErrrr/yandex-music-glass/releases/tag/v0.1.0-beta.3) · [Test report](docs/QA.md)

A floating music controller for Windows 11 x64. Hover over the island for transport controls, expand to follow a local lyric file, or switch to a click-through capsule for games. The translucent material uses layered gradients and artwork colors. No desktop capture or native backdrop blur.

![Expansion and collapse from live WPF frames](assets/motion.gif)

The 274 × 52 DIP island opens after 125 ms and retracts 900 ms after leaving. Pin to keep a layout open. Opacity defaults to 56%. Existing saved preferences take precedence. Edit opacity, tint, reflections and ambient light separately. Windows layered transparency preserves the capsule geometry and click-through. This version does not blur desktop pixels.

![Compact island](assets/mode0.png)

![Standard controls](assets/mode1.png)
![Expanded lyrics panel](assets/mode2.png)

![WASAPI spectrum](assets/spectrum.gif)

The animation above records the spectrum control during real loopback playback. No audio or media metadata is included. [Previous layout](assets/beta1.png) · [Light background](assets/surface0.png) · [Dark background](assets/surface1.png) · [Color background](assets/surface2.png) · [Settings](assets/preferences.png)

The widget screenshots are WPF renders with no track selected. The artwork, title and audio graph depend on your media session.

## Synchronized lyrics · beta 3

Enable **Settings → Music → Look up automatically · LRCLIB** or use the expanded panel to opt in. Each selected track sends title, artist, available album and duration to [LRCLIB](https://lrclib.net/docs), including manual browser selections. Verify the source first. Results stay in memory until the track changes. No credentials or Yandex account access. See [terms](https://lrclib.net/terms). Only use content you are authorized to display.

Local UTF-8 LRC/TXT files take priority. Standard shows three lines. Enable the island line separately. Ctrl+Alt+T opens the full panel. Scroll to browse and wait four seconds to resume tracking. Pin the layout to keep it open. Positive timing values advance the display. Word highlights require enhanced LRC or Lyricsfile word markers. Plain text never receives invented timestamps. Missing metadata, incomplete provider coverage or conflicting versions can prevent matching.

## Install

1. Download the [per-user installer](https://github.com/StepErrrr/yandex-music-glass/releases/download/v0.1.0-beta.3/YandexMusicGlass-Setup-x64.exe) or unzip the [portable build](https://github.com/StepErrrr/yandex-music-glass/releases/download/v0.1.0-beta.3/YandexMusicGlass-Portable-x64.zip) into a writable folder. The .NET runtime is included.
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
- The volume button changes **system output**. The visualizer analyzes **all audio on the default output** in memory during visible playback in all three layouts. Choose spectrum, wave, equalizer, glow or off. Gaming mode stops capture and enables click-through. Restore mouse input via the tray.
- GitHub update checks are optional. Downloads and installation remain manual. Startup is opt-in. No telemetry or audio uploads.

## FAQ and troubleshooting

**No track?** Start playback, check Windows media controls, then select the session manually. A browser may publish only one tab. **No graph?** Check the default device, playback state and performance preferences. **Widget missing?** Use the tray, disable hide on pause and check shortcut conflicts. **Games?** Try windowed or borderless mode. No game injection. Exclusive fullscreen and specific games are unverified.

## Build and contribute

Windows 11 x64, .NET SDK 10.0.405, PowerShell 7. Run `dotnet restore src --locked-mode`, `dotnet build src -c Release` and `dotnet run --project tests -c Release`. To package, run `./scripts/package.ps1 -Compiler 'C:\path\to\ISCC.exe'` with Inno Setup 6 (tested with 6.7.3) in a clean checkout.

[Contributing](CONTRIBUTING.md) · [Private security reports](SECURITY.md) · [MIT](LICENSE) · [Third-party notices](THIRD-PARTY.md)

Yandex Music Glass is an independent, unofficial project and is not affiliated with Yandex or Apple. All trademarks belong to their respective owners.

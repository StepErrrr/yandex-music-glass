# Beta 3 verification

26 offline assertions. An isolated WPF run used local timing markers and passed offset, manual hold, four-second recenter and layout checks. A live modified desktop session returned 40 timed rows via LRCLIB. The playback run passed 34 checks including pause, seek, resume, three views and clearing a disconnected source. An earlier track change produced 33 timed rows. Another recording provided plain text only. No user metadata or lyrics are included in these artifacts.

Reproduce with dotnet run --project tests -c Release -- local. The optional lyrics transport harness sends track metadata to LRCLIB and temporarily controls playback. Run only on a consenting user's test machine. Hotkeys conflicted with the already running installed copy during these tests. Web playback prompted for login. Official unmodified desktop and browser playback, real word-synchronized recordings and interrupted networks still require manual coverage.

# Beta 2 verification

Windows 11 x64, Core i5-12400F and RTX 3070. Clean locked Release build with no warnings. NuGet reported no known vulnerabilities. The application executable launched and responded. All 481 ZIP files matched the publish folder. Installer compiled, installation was not repeated over an existing user installation.

- 17 deterministic checks and 34 total checks in the interactive motion run. Input traces invoke the widget's real pointer handler under WPF while excluding physical mouse interference. Verified short entry rejection, delayed opening, leave cancellation, collapse, reversal, menu hold, pin, temporary track expansion, reduced motion, disabled hover and pass-through. The final trace saw 48 distinct widths including endpoints, returned to the original anchor and left the foreground unchanged. This is not a sustained FPS measurement.
- Actual WPF output was rendered against controlled light, dark and colorful test surfaces. A base pixel changed from alpha 144 to 83 when opacity was reduced from 56 to 32. The GIF contains 35 frames from that UI. The smaller spectrum recording contains 32 frames of the application scope during actual WASAPI playback, without audio, title or cover.
- Settings persistence, seven settings pages, picker popup, live opacity, hotkey registration and mouse pass-through toggling passed. Detected the modified desktop session and artwork, exercised play/pause, observed a nonzero signal in standard mode and returned to pause.

| Condition | Sample | CPU | Working set |
|---|---:|---:|---:|
| Published portable process, idle | 10 s | 0.000% at measurement resolution | 130.3 MiB |
| Release test host, expanded idle | 6 s | 1.193% | 163.7 MiB |
| Release test host, expanded playback | 6 s | 1.758% | 170.4 MiB |
| Release test host, standard playback | 6 s | 1.996% | 169.6 MiB |
| Release test host, compact playback | 6 s | 1.408% | 176.2 MiB |

Short CPU samples use total machine capacity. Test host memory includes rendering and GIF encoding. The busiest process GPU engine in one playback test sample reported 2%. No game performance or long-run GPU claims. Manual checks from beta 1 still apply, especially official clients, actual cursor use on multiple monitors, live track transitions, game behavior and upgrades.

## Historical beta 1 verification

Windows 11 Pro x64 build 26300, Core i5-12400F, GeForce RTX 3070. .NET SDK 10.0.405. No application signing certificate used.

| Check | Observation |
|---|---|
| Core | 15 assertions passed, covering option recovery, bounds, LRC offsets and seeking, colors, capabilities, source filtering, release URLs and spectrum/silence. |
| UI | WPF host displayed all three layouts, opened seven settings sections and toggled WS_EX_TRANSPARENT on and off. Real empty-state renders are under assets. One transient layout assertion during development, subsequent run passed with sub-DIP tolerance. |
| Shortcuts | Registration succeeded after changing the default show/hide shortcut to Ctrl+Alt+Shift+M. |
| Media | A modified desktop client exposed title, art, toggle, previous, next and seek. Play and pause were exercised. An unrelated Chrome session was present during discovery. |
| Audio | Default-device loopback started during playback. Synthetic 440 Hz unit input triggered expected FFT bands. No audio stored. |
| Installer | Silent installation to a test directory, second-instance rejection, same-version reinstall, file hash comparison and silent uninstall passed. No residual executable or uninstall registry entry. |
| Dependencies | NuGet audit reported no known vulnerable packages at check time. |

CPU is process CPU time divided by wall time and logical processor count. Memory is process working set. Short samples are indicative only.

| Condition | Sample | CPU | Working set |
|---|---:|---:|---:|
| Installed self-contained application, compact idle | 12 s | 0.000% at measurement resolution | 128.6 MiB |
| Release test host, expanded baseline | 6 s | 1.040% | 159.9 MiB |
| Release test host, expanded playback with loopback | 6 s | 0.369% | 163.9 MiB |
| Release test host, standard playback | 6 s | 0.043% | 163.4 MiB |

The test host includes test code and initialization. These are separate short intervals, unsuitable for deriving the incremental cost of each feature. The 100 MB goal was missed.

## Manual verification pending

Official unmodified client, actual Yandex web sessions in each browser, source reconnection, previous/next and seek effects, volume changes, device switch and silence in real playback, timed LRC with real music, hotkey dispatch, tray commands, autostart, cross-version upgrade, animation quality, mixed-DPI displays, monitor removal, sleep/resume, sustained load, games (including Roblox and Minecraft), and release checks against a newer version. No claims for exclusive fullscreen. No Like API was available.

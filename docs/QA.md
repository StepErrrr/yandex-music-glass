# Beta 1 verification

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


# YANDEX MUSIC GLASS
## Autonomous Development, Optimization and GitHub Release

### 1. ROLE AND MISSION

Act as a senior Windows software engineer, UI/UX designer, graphics engineer, integration specialist, QA engineer and release manager.

Build a complete, production-quality Windows 11 desktop application named **Yandex Music Glass**.

Create a beautiful, lightweight music overlay for Yandex Music combining:

- Apple-inspired Liquid Glass aesthetics.
- Dynamic Island interaction.
- Windows 11 Fluent Design.
- Real-time audio visualization.
- Synchronized lyrics.
- Native desktop performance.
- Gaming-friendly overlay behavior.
- Seamless music controls.

The attached screenshots are the primary visual references. Preserve their visual identity while improving aesthetics, usability, animations and functionality.

This is a real software development task, not a mockup, tutorial, website or proof of concept.

Work autonomously inside the project directory. Create files, implement functionality, execute commands, build, test, debug, optimize, package and prepare the public GitHub release.

Do not stop after planning or generating initial code.

Communicate with the user in Russian. Write source code, technical identifiers and primary developer documentation in English.

The application must support Russian and English interfaces.

### 2. TOKEN EFFICIENCY — MANDATORY

Minimize token consumption, context growth, unnecessary tool calls and repeated work without compromising essential quality.

Follow these rules throughout development:

- Save this specification as PROJECT_SPEC.md.
- Create a concise AGENTS.md containing persistent project rules.
- Maintain a compact PROGRESS.md with completed work, current tasks, blockers and next steps.
- Keep important architectural decisions in a short documentation file.
- Inspect only files relevant to the current task.
- Never repeatedly read the entire repository.
- Prefer targeted searches and small file reads.
- Do not print complete source files into the conversation.
- Modify project files directly.
- Avoid repeating requirements or previously completed analysis.
- Use concise tool output.
- Filter build logs to relevant errors and warnings.
- Avoid unnecessary web research.
- Consult authoritative documentation when technical uncertainty matters.
- Prefer simple, maintainable implementations.
- Avoid speculative features, unnecessary abstractions and excessive dependencies.
- Reuse working components.
- Do not rewrite functioning code without a concrete reason.
- Run targeted tests during development.
- Run comprehensive tests at release checkpoints.
- Batch independent operations when practical.
- Cache downloaded dependencies.
- Commit completed milestones.
- Record unresolved issues instead of repeatedly investigating identical failures.
- Use bounded debugging attempts before changing strategy.
- Preserve progress before context compaction or session termination.
- Resume from PROGRESS.md and relevant source files rather than restarting analysis.
- Keep user-facing progress reports brief.

Use deeper reasoning only for difficult integration, security, rendering or architectural problems.

Do not sacrifice correctness, security, visual quality or core functionality merely to reduce token usage.

### 3. DEVELOPMENT AUTONOMY

Make reasonable implementation decisions without asking unnecessary questions.

Ask the user only when:

- Authentication is required.
- Administrative privileges are necessary.
- A potentially destructive operation is required.
- A paid dependency or service would be necessary.
- Public disclosure of personal information is possible.
- A major requirement cannot be satisfied through supported mechanisms.

Never purchase anything.

Never disable antivirus, Windows security, SmartScreen or system protections.

Never modify unrelated user files.

Use free, reputable development tools and dependencies.

If an essential tool is missing, identify the safest installation method and request approval when required.

### 4. ENVIRONMENT DISCOVERY

Before implementation, inspect:

- Windows version and architecture.
- Installed .NET SDKs.
- Available compilers and build tools.
- Git and GitHub CLI.
- Available graphics capabilities.
- Installed Yandex Music desktop application.
- Available browsers.
- Windows media sessions.
- Audio devices.
- Existing project files.

Reuse installed tools whenever practical.

Verify the actual capabilities of Yandex Music integrations before selecting an architecture.

Do not assume undocumented APIs work.

### 5. TECHNOLOGY STACK

Preferred technologies:

- C#.
- Current stable .NET LTS.
- WPF or WinUI 3.
- Windows Composition and supported DWM APIs.
- GlobalSystemMediaTransportControlsSessionManager.
- WASAPI audio loopback.
- Win32 window management.
- RegisterHotKey.
- Inno Setup or another reliable free installer tool.
- Git and GitHub Actions.

Choose the simplest stack that provides the required appearance, functionality and performance.

Prefer native Windows development.

Avoid Electron unless there is a compelling, documented technical reason.

Avoid requiring users to install developer tools.

Use self-contained distribution where appropriate.

Pin dependency versions and review their licenses.

### 6. VISUAL DESIGN

The application must look premium, polished and modern.

Use the attached screenshots as visual references, not as static background images.

Implement genuine interactive UI elements.

Design principles:

- Translucent glass surfaces.
- Smooth rounded corners.
- Soft reflections.
- Subtle highlights.
- Thin illuminated borders.
- Elegant shadows.
- Album-art-driven accent colors.
- Clear typography.
- Balanced spacing.
- Minimal visual clutter.
- Smooth transitions.
- Consistent visual hierarchy.

Use Segoe UI Variable or another suitable system font.

Support light and dark environments.

Prioritize readability over excessive transparency.

Implement real backdrop blur where supported by the selected window architecture.

If native blur is unavailable, use a high-quality simulated glass material without continuously capturing the desktop.

Do not misrepresent simulated blur as genuine backdrop blur.

### 7. WINDOW MODES

Implement three coordinated modes.

**Compact Dynamic Island**

Approximate default size: 300 × 60 DIP.

Display:

- Album artwork.
- Track title.
- Playback state.
- Small audio visualizer.

Expand smoothly on hover or click.

Collapse automatically after a configurable delay.

Optionally expand briefly when the track changes.

**Standard Widget**

Approximate default size: 360 × 150 DIP.

Display:

- Album artwork.
- Track title.
- Artist.
- Like button.
- Playback progress.
- Elapsed and total duration.
- Previous track.
- Play/pause.
- Next track.
- Volume control.
- Optional visualizer.

**Expanded Widget**

Approximate default size: 400 × 300 DIP.

Include:

- Standard playback controls.
- Synchronized lyrics.
- Larger visualizer.
- Source selection.
- Additional controls where supported.

All dimensions are starting points, not rigid constraints.

Support responsive layouts, scaling and different DPI settings.

Allow users to pin any mode.

Transitions must not cause flickering, focus stealing or unexpected window movement.

### 8. LIQUID GLASS RENDERING

Implement a layered glass material with:

- Translucent background.
- Supported backdrop blur.
- Subtle edge illumination.
- Soft specular highlights.
- Dynamic gradient tint.
- Depth perception.
- Smooth corner geometry.
- Configurable opacity.
- Configurable blur intensity.
- Configurable highlight intensity.

Use GPU-accelerated rendering when available.

Keep the appearance elegant rather than excessively bright or saturated.

Ensure text remains readable over bright and dark backgrounds.

Provide a lightweight fallback rendering mode.

Avoid expensive rendering techniques that materially reduce gaming performance.

### 9. ANIMATIONS

Implement polished animations for:

- Widget appearance and disappearance.
- Dynamic Island expansion and collapse.
- Album artwork transitions.
- Track title transitions.
- Playback button states.
- Like button activation.
- Theme color transitions.
- Lyrics scrolling.
- Playback progress.
- Hover feedback.
- Glass highlights.
- Visualizer transitions.

Use appropriate easing curves and subtle spring-like motion.

Typical transition duration: 150–350 ms.

Target smooth 60 FPS on suitable hardware.

Provide reduced-motion and energy-saving modes.

Respect Windows accessibility preferences.

Stop unnecessary animations when the widget is hidden.

### 10. YANDEX MUSIC INTEGRATION

Support both:

1. Official Yandex Music Windows desktop application.
2. Yandex Music web player.

Prioritize:

- Google Chrome.
- Microsoft Edge.
- Yandex Browser.
- Firefox when compatible.

Start with Windows Global System Media Transport Controls.

Retrieve available:

- Track title.
- Artist.
- Album.
- Artwork.
- Duration.
- Playback position.
- Playback status.
- Source application.
- Supported playback actions.

Implement:

- Play.
- Pause.
- Next.
- Previous.
- Seek.
- Volume control through appropriate supported audio APIs.

Use event-driven updates where possible.

Interpolate playback progress locally between authoritative updates.

Correctly synchronize after seeking, pausing and track changes.

Do not assume every media session supports every command.

Maintain a capability model for each integration.

Disable unsupported controls or provide clear explanations.

### 11. SOURCE MANAGEMENT

Detect available music sessions.

Prioritize confirmed Yandex Music sources.

Allow manual source selection.

Handle multiple browsers, tabs and desktop applications.

Avoid accidentally controlling unrelated media sessions such as YouTube.

Do not assume a generic browser media session belongs to Yandex Music without sufficient evidence.

Recover automatically when the selected source closes or restarts.

Handle unavailable sessions without crashes.

### 12. BROWSER INTEGRATION

If system media controls are insufficient, implement a minimal browser extension using supported browser APIs.

Restrict permissions to necessary Yandex Music domains.

Use secure Native Messaging or another narrowly scoped local communication mechanism.

Validate all incoming messages.

Do not expose an unauthenticated control interface to the network.

Do not collect browsing history, passwords, cookies or authentication tokens.

Do not intercept private account information.

Do not bypass DRM, service restrictions or authentication.

Provide clear installation instructions for the browser extension.

If desktop application capabilities differ from browser capabilities, document the differences accurately.

### 13. LIKES

Implement a real synchronized Like button.

Requirements:

- Retrieve actual Like state when supported.
- Add a Like.
- Remove a Like.
- Animate successful state changes.
- Handle failed operations.
- Synchronize with Yandex Music.

Never fake successful synchronization.

If a source does not expose a supported Like mechanism, disable the control for that source and explain why.

Prefer legitimate user-authorized integrations.

### 14. SYNCHRONIZED LYRICS

Implement an expandable lyrics panel.

Features:

- Synchronized lyrics from authorized sources.
- LRC file support.
- Current-line highlighting.
- Smooth automatic scrolling.
- Faded previous and upcoming lines.
- Synchronization after seeking.
- Configurable font size.
- Configurable visibility.
- Local LRC import.

If only unsynchronized lyrics are available, display them honestly without fabricated timing.

If lyrics are unavailable, show an appropriate empty state.

Do not distribute copyrighted lyrics without permission.

Do not scrape restricted content or bypass access controls.

### 15. REAL-TIME AUDIO VISUALIZER

Implement a genuine audio-reactive visualizer using WASAPI Loopback or supported process-specific audio capture.

Prefer capturing the selected music application's audio when supported.

If only system-wide capture is available, disclose this limitation in settings.

Implement:

- FFT analysis.
- Frequency bands.
- Amplitude smoothing.
- Configurable sensitivity.
- Configurable intensity.
- Frame-rate limiting.
- Smooth fade during silence.
- Proper audio-device recovery.

Visualizer modes:

- Spectrum bars.
- Smooth waveform.
- Minimal equalizer.
- Audio-reactive glass illumination.
- Disabled.

Do not use random animation as a substitute for real audio analysis.

Never save captured audio to disk or transmit it over the network.

### 16. DYNAMIC ALBUM COLORS

Extract a suitable palette from album artwork.

Calculate:

- Dominant color.
- Secondary color.
- Accent color.
- Readable foreground color.

Apply the palette to:

- Glass tint.
- Border highlights.
- Progress indicator.
- Visualizer.
- Active controls.

Animate palette transitions smoothly.

Cache extracted colors.

Maintain sufficient text contrast.

Allow manual color themes and disabling automatic colors.

### 17. GAMING OVERLAY

Implement Always on Top behavior using supported Windows APIs.

Support:

- Desktop.
- Standard application windows.
- Browser windows.
- Windowed games.
- Borderless fullscreen games.

Pay particular attention to compatibility with Roblox and Minecraft when available for testing.

Do not inject DLLs.

Do not hook game rendering processes.

Do not modify game memory.

Do not bypass anti-cheat systems.

Do not install kernel drivers.

Do not promise compatibility with exclusive fullscreen games.

Provide a dedicated Gaming Mode with:

- Reduced rendering load.
- Optional disabled visualizer.
- Compact mode.
- Click-through.
- Global hotkeys.
- No focus stealing.
- Quick hide/show.

Music updates must not minimize or interrupt games.

Document actual compatibility and untested configurations.

### 18. GLOBAL HOTKEYS

Use supported Windows global hotkey registration.

Suggested defaults:

- Ctrl+Alt+P: Play/pause.
- Ctrl+Alt+Right: Next track.
- Ctrl+Alt+Left: Previous track.
- Ctrl+Alt+L: Toggle Like.
- Ctrl+Alt+M: Show/hide widget.
- Ctrl+Alt+D: Toggle Dynamic Island.
- Ctrl+Alt+T: Toggle lyrics.
- Ctrl+Alt+G: Toggle Gaming Mode.

Allow customization.

Detect registration conflicts.

Release registrations during shutdown.

Do not implement unnecessary keyboard hooks or collect arbitrary keyboard input.

Ensure users can exit click-through mode using a hotkey or tray menu.

### 19. POSITIONING AND DISPLAY SUPPORT

Implement:

- Mouse dragging.
- Screen-edge snapping.
- Corner snapping.
- Position locking.
- Multiple monitors.
- Per-monitor DPI awareness.
- Display scaling.
- Position persistence.
- Recovery after monitor disconnection.
- Safe positioning inside visible screen bounds.

Preserve a stable anchor point during expansion and collapse.

Handle resolution changes and Windows sleep/resume.

### 20. SETTINGS

Create a polished settings window consistent with the widget design.

Support Russian and English localization.

**Appearance**

- Widget scale.
- Opacity.
- Corner radius.
- Blur intensity.
- Highlight intensity.
- Theme.
- Automatic album colors.
- Animation speed.
- Reduced motion.

**Behavior**

- Windows startup.
- Startup mode.
- Always on Top.
- Automatic expansion.
- Collapse delay.
- Hide when inactive.
- Remember position.
- Click-through.
- Position locking.

**Music**

- Source selection.
- Automatic source detection.
- Browser integration.
- Lyrics.
- Local LRC import.
- Volume behavior.

**Visualizer**

- Style.
- Sensitivity.
- Intensity.
- Color.
- Refresh rate.
- Enable/disable.

**Performance**

- Economy mode.
- Balanced mode.
- High-quality mode.
- Gaming Mode.

**Hotkeys**

- Custom combinations.
- Conflict detection.
- Restore defaults.

**About**

- Application version.
- GitHub repository.
- Update checking.
- Licenses.
- Diagnostics.
- Open log directory.
- Reset settings.

Persist settings in an appropriate per-user application data directory.

Use safe, atomic writes where practical.

Recover gracefully from invalid or corrupted settings.

### 21. SYSTEM TRAY AND AUTOSTART

Create a native Windows notification-area icon.

Tray menu:

- Show widget.
- Hide widget.
- Play/pause.
- Next track.
- Gaming Mode.
- Settings.
- Check for updates.
- Exit.

Support optional launch at Windows sign-in.

Autostart must be opt-in.

Do not require administrator privileges for ordinary operation.

Implement single-instance behavior.

Closing the widget may minimize it to the tray.

Exit must terminate the application and release all resources.

### 22. PERFORMANCE TARGETS

Optimize for low overhead and gaming compatibility.

Target measurements on the actual test computer:

- Idle CPU: preferably below 1%.
- Playback CPU: preferably below 2%.
- Visualizer CPU: preferably below 5%.
- RAM: preferably below 100 MB where practical.
- Smooth animations.
- Fast startup.
- No noticeable gaming performance degradation.

These are targets, not guaranteed results.

Record hardware, measurement conditions and actual results.

Use:

- Event-driven media updates.
- Efficient image caching.
- Limited background polling.
- Asynchronous I/O.
- Efficient audio analysis.
- Bounded caches.
- Frame-rate limiting.
- Resource disposal.
- Cancellation of obsolete tasks.

Stop unnecessary rendering and audio analysis when hidden.

Prevent memory leaks and excessive background activity.

Do not block the UI thread.

### 23. ARCHITECTURE

Keep the architecture simple, modular and maintainable.

Separate responsibilities for:

- UI and view models.
- Media session integration.
- Browser integration.
- Playback controls.
- Audio visualization.
- Lyrics.
- Theme generation.
- Settings.
- Window management.
- Hotkeys.
- Localization.
- Diagnostics.
- Updates.

Use abstractions only when they provide clear benefits.

Avoid unnecessary service layers, frameworks and speculative extensibility.

Use deterministic tests for core logic.

Use dependency injection only where useful.

### 24. SECURITY AND PRIVACY

Mandatory:

- No advertisements.
- No hidden telemetry.
- No cryptocurrency mining.
- No tracking.
- No unnecessary network requests.
- No collection of credentials.
- No hidden recording.
- No privileged background services unless essential and approved.
- No security bypasses.
- No unauthorized account access.

Validate external data, file paths and URLs.

Use HTTPS for necessary network communication.

Protect sensitive data through supported Windows mechanisms if storage is genuinely required.

Never write secrets to logs.

Use bounded log retention.

Review dependency vulnerabilities and licenses.

Use least-privilege permissions.

Do not include personal user data in public artifacts.

### 25. ERROR HANDLING

Handle gracefully:

- Yandex Music not running.
- No active media session.
- Missing artwork.
- Missing lyrics.
- Unsupported Like functionality.
- Unsupported seeking.
- Browser closure.
- Source restart.
- Network failure.
- Audio device disconnection.
- Audio device changes.
- Monitor disconnection.
- Sleep/resume.
- Hotkey conflicts.
- Invalid settings.
- Unsupported graphics effects.
- Failed update downloads.

Display clear localized messages.

Use reasonable timeouts and bounded retries.

Avoid endless retry loops.

### 26. TESTING AND QUALITY ASSURANCE

Implement automated tests for relevant logic, including:

- Settings serialization.
- Settings recovery.
- LRC parsing.
- Lyrics synchronization.
- Color extraction.
- Media source selection.
- Capability handling.
- Version comparison.
- Update metadata validation.
- Window-position calculations.
- Audio processing where practical.

Perform integration and manual smoke tests for:

- Clean build.
- Application launch.
- Desktop Yandex Music detection.
- Browser Yandex Music detection.
- Metadata and artwork.
- Playback controls.
- Seeking.
- Volume.
- Actual Like synchronization.
- Lyrics.
- Visualizer.
- All widget modes.
- Animations.
- Global hotkeys.
- Tray menu.
- Autostart.
- Gaming Mode.
- Click-through.
- Multiple monitors.
- DPI scaling.
- Settings persistence.
- CPU and RAM usage.
- Installation.
- Uninstallation.
- Upgrade behavior.

Never claim that unexecuted tests passed.

If a test requires user interaction or unavailable hardware, mark it as requiring manual verification.

Fix reproducible critical defects before declaring a stable release.

### 27. BRANDING

Create an original visual identity.

Application name: Yandex Music Glass.

Repository name: yandex-music-glass.

Design:

- Original application logo.
- Glass capsule with a musical waveform.
- Subtle iridescent gradient.
- Multi-resolution ICO.
- Tray icon.
- Installer icon.
- GitHub banner.
- Light and dark variants.

Use original vector assets where practical.

Do not copy official Apple or Yandex logos.

Do not imply official affiliation.

### 28. REPOSITORY STRUCTURE

Use a practical structure similar to:

    yandex-music-glass/
      src/
      tests/
      assets/
      docs/
      installer/
      scripts/
      .github/
        workflows/
        ISSUE_TEMPLATE/
      AGENTS.md
      PROJECT_SPEC.md
      PROGRESS.md
      README.md
      README.ru.md
      LICENSE
      CHANGELOG.md
      CONTRIBUTING.md
      SECURITY.md
      .gitignore

Adjust the structure when justified.

Do not create unnecessary empty files or directories.

Keep private development notes, local paths and sensitive environment information out of public commits.

### 29. INSTALLER AND PORTABLE BUILD

Produce:

- YandexMusicGlass-Setup-x64.exe
- YandexMusicGlass-Portable-x64.zip

Installer requirements:

- Per-user installation where practical.
- Russian and English languages.
- Optional desktop shortcut.
- Start Menu shortcut.
- Optional autostart.
- Upgrade support.
- Settings preservation.
- Clean uninstall.
- No bundled advertisements.
- No unnecessary privileges.

The application must run without Visual Studio or other developer tools.

Package required runtimes where appropriate.

Generate SHA-256 checksums.

Test installation and uninstallation.

If code signing is unavailable, document that Windows may display an unsigned-publisher warning.

Never disable or bypass SmartScreen.

### 30. GITHUB DOCUMENTATION

Create a professional bilingual GitHub README.

Include:

- Original project logo.
- Project description.
- Download link.
- Actual application screenshots.
- Actual demonstration GIFs where practical.
- Dynamic Island demonstration.
- Liquid Glass demonstration.
- Visualizer demonstration.
- Lyrics demonstration.
- Feature overview.
- Source compatibility matrix.
- System requirements.
- Installation instructions.
- Browser extension instructions.
- Build instructions.
- Known limitations.
- Troubleshooting.
- FAQ.
- Contribution instructions.
- License.
- Security reporting instructions.

Use only real screenshots and demonstrations.

Do not fabricate download counts, ratings, stars, benchmarks or user reviews.

Do not publish screenshots containing personal information.

Suggested repository description:

A lightweight Liquid Glass music overlay for Yandex Music on Windows 11, featuring Dynamic Island, synchronized lyrics, real-time audio visualization and gaming-friendly controls.

Suggested topics:

yandex-music, liquid-glass, dynamic-island, windows-11, music-widget, overlay, csharp, open-source.

### 31. LICENSING

Use the MIT license for original project code, provided all dependencies are compatible.

Review licenses for:

- Libraries.
- Fonts.
- Icons.
- Graphics.
- Browser extension dependencies.
- Audio components.

Include required third-party notices.

Add a clear disclaimer:

Yandex Music Glass is an independent, unofficial project and is not affiliated with Yandex or Apple. All trademarks belong to their respective owners.

Do not distribute copyrighted music, restricted lyrics or unauthorized third-party assets.

### 32. GITHUB ACTIONS

Configure Windows CI.

On pull requests and main-branch changes:

- Restore dependencies.
- Build.
- Run automated tests.
- Report relevant warnings.
- Check dependency vulnerabilities.

On version tags:

- Build Release configuration.
- Produce the installer.
- Produce the portable ZIP.
- Generate SHA-256 checksums.
- Prepare GitHub Release notes.
- Upload release artifacts.

Use minimal workflow permissions.

Pin trusted GitHub Actions dependencies appropriately.

Never commit authentication secrets.

Ensure CI builds are reproducible.

Avoid unnecessary workflow runs and expensive build matrices.

### 33. AUTOMATIC UPDATES

Implement optional update checking through the project's GitHub Releases.

Features:

- Startup update check.
- Configurable periodic check.
- Manual update check.
- Version comparison.
- Release notes.
- Update notification.
- Skip version.
- Disable automatic checks.
- Download progress.
- Integrity verification.

Only download updates from the configured trusted repository.

Use HTTPS.

Validate expected artifact names and SHA-256 checksums.

Verify digital signatures when available.

Treat checksums as integrity checks, not a replacement for trusted code signing.

Require user approval before installing updates.

Do not execute arbitrary remote files.

If a secure automatic installation mechanism is not practical, open the official release download page instead.

### 34. VERSIONING

Use Semantic Versioning.

Start with an appropriate development version.

Publish v1.0.0 only when core functionality and release checks justify stable status.

If some integrations remain unavailable or insufficiently tested, publish a clearly labeled beta or pre-release.

Maintain CHANGELOG.md.

Do not exaggerate release readiness.

### 35. DEVELOPMENT EXECUTION PLAN

Work through milestones in order.

**Milestone 1 — Feasibility**

- Inspect environment.
- Verify media session access.
- Investigate supported Like and lyrics capabilities.
- Select rendering architecture.
- Establish project structure.
- Record limitations.

**Milestone 2 — Functional Core**

- Implement music session detection.
- Metadata and artwork.
- Playback controls.
- Progress.
- Source selection.
- Basic native window.

**Milestone 3 — Premium Interface**

- Liquid Glass.
- Dynamic Island.
- Expanded mode.
- Dynamic colors.
- Animations.
- Responsive layout.

**Milestone 4 — Advanced Integration**

- Browser extension if necessary.
- Likes.
- Lyrics.
- Audio visualizer.
- Volume handling.

**Milestone 5 — Desktop Experience**

- Settings.
- Localization.
- Hotkeys.
- Tray.
- Autostart.
- Gaming Mode.
- Multiple monitors.
- Click-through.

**Milestone 6 — Optimization and QA**

- Targeted debugging.
- Performance measurements.
- Automated tests.
- Integration tests.
- Security review.
- Visual polish.

**Milestone 7 — Distribution**

- Installer.
- Portable build.
- Branding.
- Screenshots.
- Documentation.
- GitHub Actions.
- Update checking.

**Milestone 8 — Public Release**

- Final security audit.
- Release readiness review.
- GitHub publication.
- Release artifacts.
- Download verification.

After each milestone:

- Update PROGRESS.md.
- Run relevant tests.
- Fix significant defects.
- Create a meaningful Git commit.
- Continue to the next milestone without unnecessary confirmation.

### 36. AUTOMATIC GITHUB PUBLICATION

The user explicitly authorizes creating a new public GitHub repository for this project and publishing the application's original source code and release artifacts after successful security and release checks.

Repository name: yandex-music-glass.

Visibility: public.

Check GitHub authentication using GitHub CLI.

If authenticated, use the existing authorized account.

If authentication is unavailable, request the user to complete the standard browser-based GitHub login.

Never request the user's password or access token in the conversation.

Before publication:

- Review every tracked file.
- Inspect Git history for secrets.
- Exclude credentials and tokens.
- Exclude cookies.
- Exclude private keys.
- Exclude personal data.
- Exclude machine-specific configuration.
- Exclude private logs.
- Exclude unauthorized copyrighted assets.
- Verify dependency licenses.
- Verify clean build.
- Verify release artifact integrity.
- Verify documentation accuracy.

If any security or privacy concern remains, stop publication until resolved.

If a repository with the requested name already exists, do not overwrite or modify it without approval.

Create a new public repository when safe.

Push the source code.

Configure repository description and topics.

Publish the appropriate release version.

Upload:

- EXE installer.
- Portable ZIP.
- SHA-256 checksums.
- Release notes.

Verify that the repository and release artifacts are publicly accessible.

Do not request redundant publication confirmation if the operation remains within the explicitly authorized scope.

Do not publish unrelated files, modify unrelated repositories or disclose private information.

### 37. FINAL ACCEPTANCE CRITERIA

The project is complete when:

- The application builds successfully.
- The application launches successfully.
- Supported Yandex Music sources work.
- Playback controls operate correctly.
- Liquid Glass UI is implemented.
- Dynamic Island works.
- Standard and expanded modes work.
- Real audio visualization works.
- Settings persist.
- Global hotkeys work.
- Tray behavior works.
- Gaming-friendly overlay behavior is implemented.
- Supported Like and lyrics functionality works.
- Unsupported capabilities are clearly documented.
- Security checks are complete.
- Actual test results are recorded.
- Installer is generated.
- Portable build is generated.
- GitHub documentation is complete.
- CI is configured.
- The authorized public repository and release are published, provided authentication and safety checks succeed.

Do not mark incomplete features as finished.

Do not replace real integrations with fake data in production builds.

Do not claim compatibility that has not been verified.

### 38. FINAL USER REPORT

Provide a concise final report in Russian containing:

- Application version.
- Implemented features.
- Actual test results.
- Actual CPU and RAM measurements.
- Known limitations.
- Local installer path.
- Local portable build path.
- GitHub repository URL.
- GitHub Release URL.
- Direct installer download URL.
- Installation instructions.
- Any remaining manual verification steps.

Avoid lengthy explanations of implementation details unless requested.

### 39. EXECUTION DIRECTIVE

Begin immediately.

Inspect the environment and attached design references.

Create the project files and persistent development instructions.

Implement the application milestone by milestone.

Keep the design visually exceptional and the code simple.

Use real integrations, not simulations.

Prioritize a working product over architectural complexity.

Preserve context and minimize token consumption.

Build, test, optimize, package and publish the application within the authorized scope.

If blocked, resolve the issue using safe supported alternatives or report the exact limitation.

Do not stop at a plan.

Deliver the actual software.

BEGIN DEVELOPMENT.

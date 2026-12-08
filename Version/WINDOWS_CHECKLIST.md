# Alpha 1 Hotfix 1 — Repeat wandering

- [ ] Select Test (10 seconds), Entire screen, automatic return ON; close dashboard and minimize applications. Leave input untouched until at least three excursions complete, including 10-second home cooldowns. A trip itself can take additional time.
- [ ] Repeat with the stationary cursor over the robot's home position; stationary hover alone must not block trips. Move cursor during outbound/dwell/return and check direct return and one Back to work bubble.
- [ ] Tray > Wandering status (debug): verify normal returns and trip counts increment; inspect last block and cooldown. Opening menu counts as input; the diagnostic is a snapshot, not a passive live monitor.
- [ ] Try with foreground maximized, visible reminder, work timer or dashboard; each blocks motion with a readable reason. Close the blocker and verify retry resumes without restarting. Restore normal frequency after testing.

# V3.1 Alpha 1 — Additional manual checks

- [ ] Build on GitHub branch `alpha/nova-3.1` and download `nova-windows`; confirm no stable release is published, even with publish requested from main for a preview version.
- [ ] Back up existing local data, exit all NOVA instances, run preview from a separate writable folder. Existing tasks, settings, themes and update checks remain available.
- [ ] Right-click robot > Wandering settings. Default OFF; enable, choose 1 minute, Entire screen, speed 40, automatic return. Save, close dashboard, minimize foreground windows, avoid input for 60 seconds. Robot should move smoothly and stay within current monitor.
- [ ] During outbound movement, press a keyboard key (while another app has focus). Robot should promptly return to saved home with Back to work! bubble. Repeat with mouse movement, during exploration and normal return. Bubble clears shortly after arrival and no task reminder is acknowledged or consumed by it.
- [ ] Repeat with automatic return OFF: the robot waits at destination until input, then still rushes home. With automatic return ON it returns normally after the dwell if no input occurs.
- [ ] Test Screen edges / Bottom edge / Entire screen; maximize a foreground window and verify blocked routes defer. Try a monitor with negative coordinates, disconnect the current monitor, test on mixed DPI (existing limitation).
- [ ] While moving, trigger reminder, update badge, manual dashboard open, work timer, click-through, hide, lock, sleep, fullscreen and appearance changes. Each cancels or prevents wandering; no persisted home drift. Mini task widget reappears when appropriate.
- [ ] Drag robot to a new home and restart; manual home saved. Restart after unattended wandering; original home preserved. Test normal single-click dashboard toggle and right-click menu.
- [ ] Verify no repeated return bubbles on continuous input. Disable wandering and confirm no autonomous motion. Test both cached and live 3D.
- [ ] Measure CPU/working-set in stationary, outbound, dwell, rush and hidden states. No new background timer should be necessary; actual FPS/CPU/GPU not certified.

---

# NOVA 3.0.4 — Windows acceptance checklist

Run on the target Windows 10/11 PC, using disposable test data or a separate Windows user. Back up `%LOCALAPPDATA%\NOVA` first. Record Windows build, .NET Framework version, screen scaling/monitor layout, CPU, GPU and NOVA configuration. Mark each item Pass/Fail/Not tested with notes and reproduction steps. Never test corruption against your only copy.

| Area | Check | Expected result |
|---|---|---|
| Unified chrome | Open Add/Edit Task, Settings, More tools, feature manager, templates, activity log, attachments, board/column manager, task transfer, name prompt, appearance, Pet, desktop settings, smart reminders, briefing, Productivity tabs, Focus and nested timer settings | All NOVA forms have theme-matched 32-DIP captions, no pale native top strip; child ownership and focus preserved |
| Title bar interactions | Try each form in both themes; drag caption, resize each edge, maximize/restore, close; minimize main dashboard | Working controls, readable text; maximize/restore does not cover taskbar; modal forms close back to owner; robot unaffected |
| Themed messages | Trigger validation, delete/archive confirmations, restore confirmations, tray update prompt; try Enter, Escape and close; try explicit Yes and No | Theme matches current setting; No is default for Yes/No; Escape and close never approve; explicit Yes only performs action; OK closes alerts; long text scrolls |
| Native exceptions | Open file picker, backup path picker, and test duplicate launch | System-provided window remains native; startup/helper failures remain usable even when WPF theme cannot load |
| GitHub update | After successful build, publish v3.0.4 and update from v3.0.3 in a writable install folder | Correct version and digest, old EXE backup, local data retained; subsequent update dialogs use themed chrome |
| UI hotfix | Open dashboard and Productivity in both themes; drag caption, double-click caption, use maximize/restore and close; minimize dashboard | Theme-matched caption, no pale OS strip on these two windows; no clipped controls, taskbar remains accessible, resize works |
| Selected tabs | Switch all three Productivity tabs repeatedly with mouse and keyboard, for each accent and theme | Selected accent background with dark ink in dark mode / white ink in light mode; inactive tab and selected content text remain readable |
| Dropdowns | Workspace/category, Productivity range/filter and settings; click, arrow keys, Escape and outside click; scroll long list | No pale rectangle or white-on-white text; selection updates correctly and popup closes; long names accessible |
| Compact board | Open at approximately 1084×730, create at least 8 tasks in one lane; compare old and new layout; resize and scroll | More complete cards visible than RC1; no percentage bar; task title, due metadata, drag grip and action buttons visible; scrollbars theme-aware |
| Compact cards | Add long title, multiline notes, tags, subtasks and attachments; hover, edit, start, complete, reopen, move, archive and undo | Truncated text only in display; full saved text present; actions still work; no unwanted data loss |
| Robot toggle | Click robot twice, repeat, minimize dashboard then click, drag robot, open a modal dialog, click reminder and mini-widget task | First click opens/restores, second hides; drag does not toggle; modal stays safe; reminder/task links open only; click-through behavior unchanged |
| Build | Developer Command Prompt: BuildPortable.cmd | Clean Release build, console tests pass, canonical dist\NOVA-3.0.4 published; fresh BUILD-VERIFIED.txt and build/test logs; no successful-build marker after a failed rebuild |
| Startup | Launch, restart, second launch, exit via tray | One instance in current session, no blank window or orphan tray icon, saved tasks retained |
| Migration | Restore disposable V2.7 JSON | Boards, columns, titles, subtasks, recurrence, attachments, timestamps, settings, credits and neon theme preserved |
| Kanban | Add/edit/move/complete/reopen/pin/archive, filters and multiple boards | Correct columns and history; no unintended duplication; undo/redo and successor generation consistent |
| Modules | Toggle each module off and on | Controls and automatic behavior reflect selection; saved data remains |
| Reminders | Set 1-minute interval, individual deadlines, smart bands, snooze, pause, quiet hours, dashboard open | Correct suppression and resumption; no overlapping automatic bubbles; simultaneous personal alarms each appear after the previous bubble clears |
| Reminder duration | Set 1 sec, 15 sec and 0; dismiss and show mini widget | Finite bubbles expire, indefinite stays until dismissed/cleared; widget returns when eligible |
| Fullscreen | Enter/exit fullscreen with visible bubble, repeat during lock/sleep | Robot and bubbles hidden; no stale expiry blocking future eligible notices |
| Small monitor | Reduce available area, trigger task/briefing/focus notice | Panel fits or falls back to tray |
| Clock | On a disposable isolated test PC, turn wall clock backward while app is running | Regular/smart schedule rebased; due dates and delivered personal alerts unchanged |
| Work sessions | Start/pause/resume/complete, lock/sleep, exit | No time counted while paused; no invented time after long gap; persisted totals correct |
| Robot | All skins, accessories, personalities, real-time/cached, idle dimming, hover, drag, click-through | Correct visible renderer and safe fallback; hide stops animation |
| Monitors | Connect/disconnect, negative coordinates, different scaling, taskbar positions | Companion remains accessible; check any mixed-DPI offsets |
| UI | All 6 accents x light/dark; keyboard focus, dropdown, scroll, small windows, EN/VI | Readable text and usable controls; record any untranslated strings or native styling defects |
| Recovery | In disposable data, corrupt primary and ordinary backups; provide valid older daily backup | Newest valid daily chosen; invalid files preserved; save/restart restores correct tasks |
| Save failure | Disposable data folder made read-only; edit; restore write access | Error visible, changes retained in memory, retry saves after access returns |
| Export | Export/import JSON and CSV, Vietnamese text | Valid round-trip and Excel-readable CSV, no lost metadata |
| Performance | Compare V2.7 and V3.0 on same data and hardware using script below | Record actual measurements; no claim of reduction until measured |

## Performance sample

Run from the extracted source or portable directory while NOVA is running. PowerShell script execution must be permitted by your organization's policy; do not bypass IT restrictions.

```powershell
.\Tools\Measure-Nova.ps1 -Seconds 120 -Scenario 'V3.0-live-idle' -Output '.\V3-live-idle.csv'
```

Repeat for cached idle, dimmed live idle, hidden robot, open board (e.g. 500 tasks), and editing/moving tasks. Match settings and workload for V2.7 comparison. Sample CPU and memory only, not GPU or frame rate. CPU is normalized to all logical CPUs. Use Task Manager GPU engine/usage if available. Record average and max, and watch handle/private-memory trends during repeated open/close cycles. For a long-run soak, use a 3600-second sampling run and repeat as needed. Aim for low idle CPU and stable private memory, but no universal pass threshold is asserted without hardware measurements.

## Release gate

Do not call the package production-stable until the clean Windows build, console tests, essential UI flows, recovery tests and performance checks have passed on the target PC. Record any remaining blockers in this file.

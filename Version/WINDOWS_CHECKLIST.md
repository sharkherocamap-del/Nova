## V3.2.1 — Living Companion acceptance checklist

- [ ] BuildPortable.cmd / GitHub Windows build and console logic tests pass; version and artifact names are 3.2.1 / NOVA-3.2.1-Windows.zip. No older binary is substituted.
- [ ] Hover for two seconds: first bubble is exactly “You should go back to working. I need EBT 2.0”; another hover inside 60 seconds is silent (animation still works); later hovers vary without consecutive repetition.
- [ ] Double-click and immediately triple-click: tickle then annoyed reaction; rapid repeated tapping does not spam dialogue. Single click still toggles dashboard.
- [ ] Feed normal text, document ID, ambiguous input, Shift+Drop and first search consent. First feed shows egg-tart line; later feed sayings vary. Multiple rapid feeds still chew, swallow and dispatch exactly once per accepted drop even when chatter is throttled.
- [ ] Wandering starts with optional adventure bubble, resumes home on computer input with return message, and does not pause because of ambient dialogue. Confirm idle and work chatter do not overlap reminders, feeding, menus, or charging progress.
- [ ] Complete individual and final tasks: celebration and appropriate phrase, no duplicate celebration when moving between done columns; recurring successor prevents false all-done announcement.
- [ ] Test ordinary active computer use, 60-minute nudge, 5-minute idle reset, break timer, focus/quiet, fullscreen, hide, standby, and click-through.
- [ ] Fresh energy JSON / legacy percent-only JSON: random 45–90% startup, no same-day restart reroll, saved date, next local day reroll, clock rollback does not reroll. Back up state before manipulating test dates; restore after.
- [ ] Charge now above 20%, verify approximately +3.33% per charging minute; touch/feed/reminders pause charging and it resumes, battery holds while hidden or standby. Same-day close/reopen resumes unfinished latched recharge. At 100%, full-charge bubble if not blocked; dock hides with Charging only; battery starts draining instead of immediately topping up.
- [ ] At home just below 20%, auto-charge starts; away just above 10%, no forced return, at or below 10%, return to dock when eligible. Leave dock suspension works and no discharge goes below zero.
- [ ] Verify all four dock designs, both rendering modes, multiple monitor scales, EN/VI, text alignment and one visible notice. Confirm existing task/settings data is intact.
- [ ] Publish only after acceptance on the exact Windows artifact: v3.2.1, main, explicit publish workflow dispatch.

---

# V3.2 stable release gate

The Beta 5 Windows build and 3,138 console tests passed on GitHub. These boxes are for the exact final-version build and real Windows behavior; they are not automatically certified by CI.

- [ ] Back up `%LOCALAPPDATA%\NOVA` with NOVA closed. Keep the current V3.1.5 or Beta 5 executable for rollback. Use a separate writable installation folder.
- [ ] Build `3.2.0` on main; verify a green run, successful console tests and `NOVA-3.2.0-Windows.zip`. Run the exact final artifact.
- [ ] Existing tasks, recurring reminders, Focus/Pomodoro, Kanban, save/restart, import/export and existing encrypted document configuration work after upgrading. Test a disposable task before production use.
- [ ] Feed ordinary non-confidential text, a configured document number, ambiguous text and Shift+Drop. Check mouth, egg-tart bubble, swallow, one browser launch, choice/cancel, AP/EU/AM manual fallback and first-search consent. Repeat during idle, wandering, charging and return. Reminders or hiding cancel unfinished feeding without a late browser launch.
- [ ] All four docks, charging-only/Always/Hidden, charge completion, low-battery return, moving/locking dock, screen corners, 100/125/150% DPI and multi-monitor positioning. No orphan window or blocked input.
- [ ] All nine built-in presets and representative custom combinations; native/cached renderers, preview parity, drooping Santa hat, all face expressions and taller Capsule/Home clipping.
- [ ] Hide/show, click-through, fullscreen, standby, sleep/resume, startup and exit. No duplicate instance or stuck bubble. Measure idle/charging/active CPU, memory and handle counts with Tools/Measure-Nova.ps1; check for sustained growth.
- [ ] Before publication: confirm repository is intended for distribution, no private URLs/data committed, tag unused, final artifact approved, rollback files available. Do not claim manual testing if not done.
- [ ] Publish via manually dispatched main workflow with publish enabled. Verify both NOVA.exe and NOVA-3.2.0-Windows.zip, release tag v3.2.0, public Latest status and executable digest.
- [ ] Immediately verify auto-update from a disposable V3.1.5 installation and from Beta 5 (one at a time, backup data). Confirm download, restart, correct version, settings preservation and executable rollback. Live stable upgrade requires the release to exist; do not represent it as tested before publication.

---

# V3.2 Beta 5 acceptance checks (Windows pending)

- [ ] Build and run console tests; artifact NOVA-3.2.0-beta.5-Windows.zip.
- [ ] Capsule: confirm canopy, curved rear panel, glass strips, pillars and deep base appear distinct at desktop size. Compare lighting modes and secondary color.
- [ ] Home: verify roof depth, inset walls, floor, cushion and furniture; check decoration toggle, colors and opacity.
- [ ] Test Capsule and Home with both renderers, at 70%, 100%, 150% robot/dock scales and screen edges; check z-order, alignment, drag/drop and charging-only visibility.
- [ ] Reselect each of the six redesigned built-in presets; compare actual desktop appearance with preview in both renderers. Original, Galaxy, Sakura and saved custom presets should remain unchanged.
- [ ] Christmas: compare drooping hat in native and cached modes with all five shell shapes, yaw rotation, feeding, sleepy and reminder expressions; pom-pom must hang below the brim center without covering eyes; ensure no clipping.
- [ ] Regression: complete feed/search/document launch, charging and reminders; verify egg-tart text, existing task data and private document links.
- [ ] Monitor CPU/RAM and dock redrawing in both new housing styles.

---

# V3.2 Beta 4 acceptance checks (Windows pending)

- [ ] Build and execute console tests; artifact NOVA-3.2.0-beta.4-Windows.zip.
- [ ] Compare four dock styles at 70%, 100%, 150% size and at every screen edge; robot centered above landing surface; capsule and home roof clear of seasonal hats.
- [ ] Check both topmost modes, drag housing and feed directly through open chamber; no dock window steals mouse or keyboard focus.
- [ ] Compare shell, eyes, ear modules and seven materials in both native 3D and cached modes at desktop size; review all nine presets and seasonal accessories.
- [ ] Compare workshop and actual desktop face; preview-only housing, rotation and zoom must not save; Cancel must not change profile.
- [ ] Test 100%, 125%, 150% Windows scaling, multi-monitor move, resize and restart.
- [ ] Repeat Beta 3 drag/drop, egg-tart dialogue, AP/EU/AM fallback, search, charging notices, visibility and reminder interruption tests.
- [ ] Record CPU/RAM at idle and while browsing workshop previews; validate no unexpected browser launches.

# V3.2 Beta 3 acceptance checks (Windows pending)

- [ ] Build and execute console tests; artifact NOVA-3.2.0-beta.3-Windows.zip.
- [ ] Repeat drag/drop at least 20 times from browser and Notepad, in cached/native modes, while idle, charging, touch notice visible and returning home. Hold a drag stationary, move away, cancel with Esc, and re-enter. No head movement/window resize before accepted drop or leave; exactly one action on accepted drop.
- [ ] Verify exact egg-tart text throughout eating/chewing/swallowing, then one browser request, or ambiguous choice / first search consent. Test AP/EU/AM and Shift+Drop. No public search when document servers missing.
- [ ] Test ordinary touch, single/double clicks, feed cancellation and reminder priority. Startup greeting and briefing must not interrupt feeding; due task/focus reminders retain priority.
- [ ] Charging notice after 10 eligible seconds, four seconds visible, approximately every 120 seconds. Interrupt with feeding, reminder, menu, focus, hiding or leave dock; no stale charging notice. Check 100% charged.
- [ ] Verify short one-line/multiline notices and selection headers centered, no overlaps or clipping across monitor sides, scaling and small work areas. Task/reminder panels remain structured.
- [ ] Fresh housing settings default Charging only; dock disappears when not charging (except while interacting with dock or active external drag to preserve target stability). Existing saved Always/Hidden settings stay unchanged; choose Charging only manually if needed.
- [ ] Check Companion status (debug) after failed drop: accepted/completed/cancelled counts and last event; no input text, document number or URL in diagnostics.

---

# V3.2 Beta 2 additional Windows acceptance checks

- [ ] Build on alpha/nova-3.2; console BehaviorTests pass; artifact NOVA-3.2.0-beta.2-Windows.zip.
- [ ] Check dock/robot center at each corner, center screen, all dock sizes, workshop sizes, cached and native modes, Christmas scarf, 100/125/150% Windows scaling, secondary monitor including negative desktop coordinates.
- [ ] Move dock and robot; restart, resize robot and dock, disable/re-enable housing, change monitor. Dock and robot should share center when home; wandering should leave dock fixed.
- [ ] Feed during charge, return, wander and idle; verify full eating sequence, exactly one browser launch, visible feedback, then eligible return and charge.
- [ ] Feed EC-ABCDE or Shift+Drop normal text; leave choice open, verify no movement or charge, click Text/Document, cancel with Escape and outside click. First search consent still applies.
- [ ] Trigger reminder during eating/choice: reminder wins, unfinished feed cancelled, no late browser launch. Re-feed after dismissal.
- [ ] Test update badge, focus timer, hide, fullscreen, click-through, suspend/resume, dock drag and Charge now/Leave dock during interactions. No stuck movement, duplicate launch or orphan dock.
- [ ] Tray > Companion status (debug): when home center X matches dock center X; when wandering it need not match. No private text in diagnostic output.
- [ ] Check all existing task functions, settings migration, AP/EU/AM manual fallback, privacy, performance.

---

# V3.2 Beta acceptance — Windows 10 / VS 2022

**All boxes below are pending actual Windows testing.** Back up `%LOCALAPPDATA%\NOVA`, exit the installed version and extract the preview separately. Start with `alpha/nova-3.2`. Do not publish Beta as stable.

## Housing and battery
- [ ] Start with legacy tasks + encrypted document settings; verify original tasks, URLs and preferences load, dock appears below head without covering its face.
- [ ] Dock in each desktop corner; drag dock and robot, lock dock, resize robot and dock independently. Verify anchor persists across restart, 100/125/150% display scaling, negative monitor coordinates, disconnected preferred monitor, and taskbar/work-area changes.
- [ ] Standard/Cyberpunk/Capsule/Home, color and opacity, lighting, decorations, charging-only/always/hidden modes, live preview, cancel/save and import/export. Sync to workshop accent; disable and confirm legacy desktop geometry returns.
- [ ] With app closed in isolated test profile, set `companion-state.json` to `{"Percent":5}`. Start app, verify charge hold and auto return; set to 100 for a full charge test. No drain while hidden/locked/standby/closed; battery off freezes level. Confirm state survives restart. Battery is cosmetic.
- [ ] Charge now, Leave dock (one-minute wake/allow scheduler), double-click dock, low-energy return from wander, drag or feed during return, feeding/reminders while charging, Pomodoro and update notifications. No duplicate launches or stuck state. Click-through/hidden/fullscreen hides or makes dock noninteractive as appropriate. No orphan window after exit.

## Workshop
- [ ] Test each shell shape in native real-time 3D and cached vector fallback; rotate, resize and verify face, visor, ears, antenna and accessory positions.
- [ ] Test all materials/visors, eye/mouth styles, accessories, glow and energy ring/particles, quality and frame caps. Check every mood, especially eat/chew/swallow, confused, reminder, sleep, happy and work headset. Verify Christmas/Tet/Halloween/birthday override headwear. Compare old skin after disabling Workshop.
- [ ] Load each built-in preset; save, duplicate, rename, delete, export/import; invalid names, JSON, oversized inputs, colors, numbers fail safely. Cancel workshop leaves active appearance unchanged. Restart and verify settings and active appearance.
- [ ] Test multiple dashboard/appearance dialog opens, low graphics tier, cached fallback, changing renderers; no clipping, crash, leak or orphan windows. Native materials are simulated; cached custom geometry is vector approximation.

## Regression and performance
- [ ] Full Alpha 1 tests below, especially Shift+Drop, ambiguous choice, consent, manual AP/EU/AM and private settings.
- [ ] Task CRUD, Kanban, recurring reminders, Focus, stats, history, undo/redo, backups, hotkeys, desktop wandering, update checks. Verify virtual battery never blocks tasks/reminders/feeding.
- [ ] Run `Tools\Measure-Nova.ps1` on same PC and compare Alpha 1 vs Beta idle, charged, wandering and native/cached workshop. Record CPU and RAM; no measured guarantee yet. Review sustained 30–60 min run and window lifecycle.
- [ ] BuildPortable.cmd / GitHub Actions build and C# console tests pass. Verify Beta cannot publish via stable release workflow. Only release Final after manual checks.

---

# V3.2 Alpha 1 acceptance

- [ ] Back up existing local settings; run GitHub preview build and console tests. Verify no stable release is published.
- [ ] Existing configured document: `923-3030`, `EC-A00EL0000`, leading zeros and lower case. Eat animation then AP only, manual EU then AM; no HTTP probe.
- [ ] Ambiguous `EC-ABCDE`, `Wi-Fi`, `USB-C`: no browser before selecting Text or Document. Esc/outside click/new accepted drag cancels. No timeout. Shift + Drop asks for numeric document and plain text; toggling override works.
- [ ] Search normal English/Vietnamese text with spaces, &, # and +; first-use warning, cancel opens nothing, accept searches once. Restart retains consent; change provider resets it. Web search disabled opens nothing. Custom HTTPS validation.
- [ ] Fresh or disabled document settings: document choice opens no browser and explains configuration; normal text search remains independent. No public fallback. Forced invalid document (spaces, path) rejected.
- [ ] Test duplicate drops, drag away, idle animation disabled, both renderers, hide, standby, click-through, monitor change, reminder, task panel, tray next-server while choosing. No delayed browser launch after cancellation. Existing active wandering must finish before accepting a drop.
- [ ] Theme/different DPI, keyboard Escape, screen corners, settings save/cancel and restart. Verify search text not saved by NOVA; private URLs not exported. Browser history is outside NOVA's control.
- [ ] Regression: task management, reminders, recurrence, Focus, seasonal skins, updater, existing document configuration and migration. Do not publish this alpha as stable.

---

# V3.1.5 acceptance

- [ ] Existing V3.1.4 with legacy TXT: start V3.1.5, open Settings > Document Drop Settings, confirm imported URLs/order and enabled switch. Verify encrypted file exists; old TXT retained.
- [ ] Fresh installation with no local settings: URL fields empty, disabled, drag cannot launch browser. Use a separate test Windows account to avoid changing real task data.
- [ ] Test Show server URLs, paste/edit, save/cancel, invalid/duplicate URL, disabled with retained URLs, empty disabled settings, import TXT then cancel, import TXT then save. Verify immediate settings application and restart persistence.
- [ ] Test tray and Shift+right-click settings entry, light/dark colors, no URL in task export or backup. Verify deleting legacy TXT after migration does not affect lookups. Do not share actual URLs, cookies or protected file.
- [ ] Run normal document eating and manual fallback; save new settings clears old navigation. No network pre-check. Verify previous task/robot/update behavior. Test corrupt settings only in an isolated test profile.
- [ ] GitHub build/console tests (including Windows DPAPI round trip) and Windows UI acceptance before publication.

---

# V3.1.4 acceptance

- [ ] Drag valid text over the robot: mouth opens; drag away or cancel: closes, no launch.
- [ ] Drop text: observe eat, chew, closed-mouth smile, then one browser launch after approximately 1.2 seconds. Test cached and native 3D and with idle animations off.
- [ ] Confirmation bubble reads Opening document · AP; tray fallback opens EU then AM with matching labels and no automatic retry or wrap.
- [ ] Attempt a second drop or next-server action during the animation: no extra launch. Hide/enable click-through during animation: no delayed browser launch on return. A new valid drop starts again.
- [ ] Verify existing task reminders, focus, update and seasonal/wandering behavior. Confirm actual browser launch and document availability on authorized PC; no server pre-check is performed.
- [ ] Run GitHub build/console tests and manual UI tests before publishing.

---

# V3.1.3 acceptance

- [ ] Keep local templates in AP/EU/AM order. Drop known identifier; AP opens once and mouth animation remains.
- [ ] If AP fails, tray > Open next document server opens EU only; repeat for AM if needed. No browser launches on further retry.
- [ ] New drop resets to AP; reload clears the last session.
- [ ] Verify invalid text rejected, no HTTP preflight or misleading not-found message, existing features preserved.
- [ ] Confirm browser shows actual document; publish only after Windows build and acceptance tests pass.

---

# V3.1.2 — Document Drop acceptance

- [ ] Build and console tests pass on GitHub Actions; download the verified portable artifact.
- [ ] Without configuration, dragging text does not send any network requests or open a browser.
- [ ] Copy private `document-servers.txt` to `%LOCALAPPDATA%\NOVA`, use tray > Document drop setup / reload; status says three configured servers.
- [ ] Drag selected text from a browser/editor over the robot. Mouth opens smoothly, remains open while held; Escape/drag away closes it. Both native and cached 3D; animation disabled opens instantly.
- [ ] Drop a known valid document number (including leading zeros). Swallow/checking animation; only one browser link opens, and the correct document appears. Confirm AP/EU/AM fallback on actual network where practical.
- [ ] Use a known invalid number, network disconnected, timeout, redirects or HTML/login response: no browser launches, feedback appears, UI stays responsive. Test a second drop while busy; no duplicate browser.
- [ ] Drop a URL, file, multiline text or whitespace: no request/launch. Drag the robot itself: still repositions normally. Hide/lock/click-through/exit while searching: pending result does not launch.
- [ ] Reminder bubble, focus, wandering, seasonal and radial menu regression. Verify CPU/graphics responsiveness during lookup, then delete config and reload to disable.
- [ ] Before publishing, confirm private `document-servers.txt` is absent from `git status`/release archives; confirm company permission for this use. No corporate endpoints should be embedded in source or executable.

# V3.1.1 — acceptance checks

- GitHub build and console tests pass; artifact reports 3.1.1. Exit other instances, back up local data, extract portable ZIP separately.
- Right-click at all four corners, side edges and center; original robot stays visible in native/cached renderer, no fake hub or opaque background. All eight buttons fit and remain accessible; resize robot to minimum/maximum; test mixed DPI and secondary monitors. Escape, external click and robot click dismiss; Shift+right-click opens classic menu; Appearance > Full menu remains available. Check normal click/double-click/drag and wandering resume after dismiss.
- Focus in both light/dark themes and several accent colors. Confirm countdown/labels readable, no blank list, dropdown shows task names and no-linked-task option, height bounded even for many tasks; no linked task required for focus, required for manual task timer. Test presets, custom settings, pause/resume/stop, short/long break and skip break, task selection persistence, close/reopen during timer, daily and lifetime totals. Test restart preserves stats, daily counter resets on next day; check existing totals unchanged. Daily stats begin at upgrade.
- Automatic Christmas shows Dec 1–26, Classic on Nov 30 and Dec 27 (test via rules or controlled test clock, not by disrupting production PC). Verify manual Classic override and birthday priority, other seasons unchanged.
- Repeat V3.1 checks for weekday reminders, greetings, wandering and automatic updates. Compare performance; do not publish before manual acceptance.

# V3.1 acceptance checklist (before public release)

- Build and console tests pass on GitHub; verify artifact reports 3.1.0. Back up local data, exit other versions and extract complete portable ZIP separately. Keep v3.0.4 release live until acceptance.
- Verify old tasks, boards, templates, settings and one-shot alarms survive migration. Test add/edit/delete/undo, title bars, light/dark, calendar, focus, mini list, reminders, tray, startup and backup/restore.
- Verify four or more wandering trips in Test frequency; keyboard and mouse separately trigger return, Back to work bubble, startled/lean/trails/braking/arrival, exact home; drag new home; verify cached/native renderer, touch reactions, no stutter. Restore normal frequency afterwards.
- Seasonal preview: all four decorations, automatic, Classic, both renderer modes, intensity, particles, birthday date, original skin/accessory restored.
- Right click in center, edges and all corners, on different monitors/scales. Check button labels, animation, every action and submenu; More opens classic menu; Escape, outside click, standby and click-through close menu. Disable radial and verify classic menu. No wandering/touch while menu open; reminders resume afterward. Today is the current board.
- Daily startup greeting: set nickname, preview, restart on a date with no prior greeting; verify local time greeting, summary, only once per day, disabled setting, no duplicate after update/restart, defer quiet hours/focus/fullscreen/lock and due alarms. Existing daily briefing remains if no summary delivered. Test seasonal messages and English/Vietnamese.
- Individual reminder: set start date/time and MWF or TT without due date. On eligible weekday verify display, acknowledgement, restart without duplicate, next selected date. Verify off-day/missed-day skip and late same-day after quiet hours, completion stops reminders, independent deadline change retains alarm, and Once still works. Test two tasks due together (only displayed alarm consumed). General smart alerts are independent and may appear on other days. Test recurrence on matching due date, late completion, Friday→Monday and Thursday→Tuesday, no duplicate successor, undo/redo, recurrence and alarm together.
- Compare idle, wandering, native/cached seasonal rendering and menu CPU/RAM using Tools/Measure-Nova.ps1. Actual GPU/FPS not certified. Verify automatic update from 3.0.4 to 3.1.0 only after publishing, task retention and fallback backup.

---

# V3.1 Alpha 3 — Seasonal appearance acceptance

- [ ] Build Alpha 3 on development branch; verify artifact version, backup data and run from separate folder. Do not publish stable.
- [ ] Right-click robot or tray > Seasonal appearance; preview Classic, Christmas, Tết, Halloween, Birthday in Auto, Real-time 3D and Cached 3D. Test both intensities and 60/100/160% head sizes; check top hat clipping, visor readability, head tracking and focus headphones.
- [ ] Save each manual choice; restart and verify persistence. Cancel a different selection and verify no changes. Preview other modes without saving; preview must not change active decoration.
- [ ] Set birthday month/day to today's date, choose Automatic, verify Birthday. Disable birthday, verify today's actual seasonal mode. Test Feb 29 selection and invalid day clamping when changing month; no birth year needed. Do not change system clock on production test data.
- [ ] Test optional particle effects during happy reaction with animation enabled, then disable particles and check static decoration remains. Try Minimal, lock/sleep, fullscreen, click-through and hidden robot. Verify no new competing notifications.
- [ ] Select Classic; verify original skin and accessory return. Seasonal accessories must not modify earned cosmetics. Test English/Vietnamese UI, dark/light themes.
- [ ] Repeat all Alpha 2 gesture/rush checks and Alpha 1 repeated-wandering tests below, since Alpha 2 runtime test was postponed. Verify tasks, reminders, focus, saved home and updater.

# V3.1 Alpha 2 — Interactive personality acceptance

- [ ] Build `alpha/nova-3.1`, download the Alpha 2 artifact, do not publish. Back up local data; run separate preview folder.
- [ ] Set wandering Test (10 seconds), speed 60–100, Entire screen, auto-return ON. Minimize other windows; observe at least three uninterrupted outings. Normal return still has normal motion; repeated schedule unchanged.
- [ ] Interrupt outbound, dwell and normal return with mouse or keyboard. Verify one Back to work! bubble, startled face, forward lean, trail, braking, bounce/relief, exact saved home, bubble expiry. Try left/right/up/down destinations, corners, multiple monitors and short returns (very short trips can skip intermediate visual stages).
- [ ] Test in Cached 3D and Real-time 3D; compare appearance, rendering smoothness and CPU/GPU. Change size to 60% and 160%. Ensure trail/lean don't obscure task/update controls or clip unexpectedly.
- [ ] Single click opens and closes dashboard once after Windows double-click interval. Double click only plays expression; triple/rapid taps do not open/close dashboard. Test separated clicks, click-drag, interrupted capture, right-click menu and hidden/click-through states. Set long/short system double-click interval if available.
- [ ] Hover two seconds for pet reaction, stay still for 10 seconds: no endless repeat from same eligible hover. Leave/re-enter to rearm. Confirm hover over home does not block wandering. Double/touch does not earn pet points.
- [ ] Disable Interactive touch or animation, choose Minimal: old immediate single-click behavior; re-enable to restore gesture handling. Verify setting persists through restart. Test Vietnamese phrases.
- [ ] During rush/touch, trigger task reminder, update, work/focus, fullscreen, lock, hide and dashboard; no competing reaction bubble, no stale pending click on show, no home drift. Mini list restores when applicable.
- [ ] Restore normal frequency after test; verify tasks, saved settings and updater still work.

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

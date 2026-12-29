## NOVA V3.4.1 — Wizard Incantations

- During Wizard Season, NOVA casts a randomly selected spell every three minutes with a synchronized wand animation and four-second speech bubble. The first cast is also delayed three minutes; no consecutive repeat.
- A cast waits for an idle, unobstructed moment, observes the shared dialogue cooldown and Off setting, and never catches up with a burst of spells. Feeding, charging, reminders, focus, menus, gestures and celebrations retain priority.
- Existing Accio summoning and comic miscast animation effects are paired with appropriate spell names. Added timing and dialogue regression tests.

## NOVA V3.4.0 — Wizard Season

- Automatic classical wizard decoration from December 29 until the existing Tết lead-in, repeated annually through the known calendar; manual Wizard mode for preview.
- Shape-fitted felt hat, burgundy band with brass buckle, native mesh and cached shaded artwork; wooden floating wand with intermittent flick/sweep, sparks, egg-tart and miscast effects.
- Interruptible shared-dispatcher spell schedule, preserves feeding/reminder/dock/wandering priorities, randomized sayings and existing cooldowns; original egg-tart/EBT lines preserved.
- Studio expression preview for wand wave; geometry/date/timing/priority regression tests. No new presets, dependencies or changes to user data.

## NOVA V3.3.3 — Compact Category Board

- Fixed global To-do and Completed Today headings; shared category rows with equal-width columns and subtle dividers.
- Reduced nested borders, card padding and repetitive empty-state copy. Preserved category quick-add, search and same-category completion.
- Added tests for board projection, column totals, category order, archive exclusions and day rollover.

## NOVA V3.3.2 — Category Workspace & Quiet Popup

- Category-first workspace with independent bordered pending/completed-today panels inside each category.
- Upcoming tasks dismissal, configurable persistent 1–1440 minute cooldown (default 30).
- Category archive/restore with original names, content, templates and historic completion totals; excludes archived pending tasks from active scheduling, popup and focus timer.
- Archive-aware search, backup, undo/redo, and regression tests.

## NOVA V3.3.1 — Modular Workspace Fix

- Separated pending and completed-today sections into independently categorized panels, with no empty completed category groups.
- Weekly analytics and chart now group by actual category, include custom types, and adapt to rename/delete operations. All completed records in the selected week are counted, including archived completions, with deleted-category data retained under Uncategorized.
- Added direct completion checkboxes to the Upcoming tasks companion panel, sharing the dashboard action, resolution prompt, undo and persistence. Task titles still open their editor.
- Added category analytics and shared completion regression tests.

## NOVA V3.3.0 — Simplified Workspace

- Replaced the multi-board Kanban homepage with category-aligned pending/today columns, weekly Overview, and searchable History.
- Added default Learning, Reading, Issues and Notes categories, custom category management, typed fields, and persistent knowledge/links. Existing state migrates without deleting history or user boards. Notes are saved directly; issue completion records a solution. Completed records remain searchable after local midnight or Monday rollover.
- English interface, reduced navigation and contextual robot/tray menus. Five-section Settings Center and shared NOVA Studio preview for robot, dock, classic cosmetics and seasonal options.
- Dialogue frequency setting, keeping randomized V3.2.1 sayings, daily battery model, feeding, charging and wandering. Retained optional tools, CSV export, backup and encrypted document settings.
- Added regression tests covering migration, history boundaries, category operations, reading links, recurrence, backup and dialogue frequency.

## NOVA V3.2.1 — Living Companion (3.2.1)

- Added 43 English/Vietnamese personality-driven sayings across 13 events; signature line first, random non-repeating alternatives thereafter. Hover now asks for EBT 2.0, feed dialogue includes new egg-tart lines, and repeated tapping uses cheeky responses.
- Added rate-limited ambient bubbles for idle, starting a wander, low battery, returning to dock, full charge, genuine task completion and completing all tasks, and long computer sessions. Touch, feeding, and rush-return notices use their existing ownership and layout; ambient dialogue never owns movement, charging, or an external drop.
- Battery begins at 45–90% once per local day, stored alongside the date and an optional same-day charging latch. Legacy percent-only state migrates on first active use. Charging fills 0–100% in 30 minutes of actual charge time; idle, away, tracked work, wandering, feeding, touch and task completion drain energy at different rates. Auto-charge at home at <=20%; forced return at <=10%; no frequent near-full top-ups. Manual Charge now and Leave dock kept. No changes to stored tasks, saved dock styles or feeding endpoints.
- Existing reminder priority, focus/quiet suppression, feed animation/launch, and charging-only default preserved. New console regression cases registered for Windows CI. Windows compilation and interactive verification pending.

---

## NOVA V3.2 — Companion Evolution (3.2.0)

- Stable-version preparation based on Beta 5; includes Alpha 1–4 and Beta 1–5 changes. No new runtime behavior or dependencies introduced by this promotion.
- Universal feeding, four charging stations, virtual battery, unified companion behavior, workshop customization, centered speech bubbles and charging notices, refined Capsule/Home, six revised presets and drooping Santa hat.
- Existing saved settings and task data preserved by design; new installations use charging-only dock visibility.
- Beta 5 GitHub Windows build succeeded (3,138 console tests passed; eight existing CS0649 deserialization-field warnings). Final-version Windows build, manual UI acceptance and release/update verification must still be completed. This entry does not certify publication.

---

## V3.2 Beta 5 — Habitat & preset refinement (3.2.0-beta.5)

- Capsule and Home use layered perspective artwork, curved chamber surfaces, bevels, lighting, recessed walls, and dimensional furnishings. Existing landing geometry and separate dock window retained. These are stylized 2.5D scenes, not full 3D rooms.
- Redesigned Cyberpunk, Golden, Arctic, Inferno, Emerald and Stealth built-in recipes; Original, Galaxy and Sakura unchanged. Existing saved appearances and custom presets are not overwritten; reselect a built-in preset to apply its new recipe.
- Christmas hat now has a curved hanging tip and lowered pom-pom in native 3D and cached rendering; shape-aware hat placement. Other seasonal designs and feeding/charging logic unchanged.
- Windows build and visual verification pending.

## V3.2 Beta 4 — Visual Overhaul (3.2.0-beta.4)

- Independent dock artwork: low ceramic ring, angular industrial station, tall open-front laboratory chamber, warm open-front miniature habitat. Different landing offsets and shared combined bounds; dock stays behind the robot when shown or moved. Open-front chambers intentionally avoid a glass overlay over the drop target.
- Stronger native 3D and cached vector shell silhouettes, segmented/pixel/slit/round/anime eye designs, side modules, material texture and lighting treatments, and nine structurally differentiated built-in presets. Glass/chrome are simulated. Existing saved appearance profiles and original non-workshop skins remain compatible.
- Larger combined live preview in Workshop and Housing Settings, clickable static comparison thumbnails, zoom, expression and housing-style preview; preview-only choices do not alter saved housing. Rotation is native-3D only.
- Existing feeding, battery scheduling, reminder priorities, private document settings and charging-only default preserved. No new runtime dependencies or background timers.
- Windows compilation and actual rendering/input tests pending. See Version/WINDOWS_CHECKLIST.md.

---

## V3.2 Beta 3 — Feeding and bubble polish (3.2.0-beta.3)

- Defer greetings/briefings during feeding, suppress trailing mouse reactions, center selection text and expose privacy-safe feed diagnostics.
- Stabilize external drag/drop HWND geometry; route at window level and commit accepted drop before animation/layout changes.
- Add egg tart feeding dialogue; preserve existing 1.2-second animation, selection and browser behavior.
- Center and measure speech bubbles, add exclusive notice placement and rate-limited charging status. Default dock visibility to Charging only for new settings, preserving existing configurations.
- Add charging-notice schedule and default-visibility regression cases. Windows runtime and compilation pending.

## V3.2 Beta 2 — Companion stabilization (3.2.0-beta.2)

- Fix independent dock clamping, use one shared robot/dock footprint for home position, snapping, movement and scale changes.
- Central behavior priority; feed/choice/launch/feedback interrupt cosmetic movement and charging; reminders cancel unfinished feeding. No deferred launch after interruption.
- Dock drag owns movement; stop wandering at current position for feeding. Resume return only after foreground action ends, and preserve manual AP/EU/AM fallback.
- Add companion state/geometry diagnostics and console tests; include Beta 1 missing-source and workshop-name build repairs. No data format changes.
- Windows compilation, console tests and manual UI verification pending.

## V3.2 Beta 1 — Companion Evolution (3.2.0-beta.1)

- Build Fix 2: rename the WorkshopDialog section lambda parameter to sectionTitle to resolve CS0136. Feeding repair remains included in cumulative source; Windows rebuild pending.
- Integrate Alpha 1–4 into one preview. Harden corrupt local cosmetic data handling, limit dock redraw updates, prevent fully charged idle oscillation, maintain home position on appearance changes, preserve document interaction priority, and clean up dock on hide/exit. Includes C# housing and appearance logic tests and a combined Windows acceptance checklist. No Windows compilation or runtime certification in this environment. No new runtime dependencies or timers. Beta is not a stable release.

---

## V3.2 Alpha 4 — Advanced Housing & Integration (3.2.0-alpha.4)

- Expose Standard, Cyberpunk, Capsule and Home stylized dock designs, color/lighting/decorations, workshop-accent sync, housing preview and safe JSON import/export. Add shared home anchoring, charging pose and wake behavior, stop nonessential wandering during low-energy return, pause charging during reminders, feeding and direct interaction. Cosmetic housing is a compact desktop dock, not a full 3D room; normal app behavior remains independent of energy. Windows checks pending.

---

## V3.2 Alpha 3 — Advanced Robot Workshop (3.2.0-alpha.3)

- Add opt-in modular appearance, shared expression drawing, native mesh shapes and cached vector fallback, shell/material/visor/eyes/mouth/ears/antenna/accessory colors, effects, adjustable size and ambient frame cap. Add live preview, nine presets and validated local preset save/load/rename/duplicate/delete/import/export. Legacy settings and seasonal accessories remain available. Material effects are simulated, not physical transparency or ray-traced reflections. Windows rendering and compatibility tests pending.

---

## V3.2 Alpha 2 — Housing & Charging Core (3.2.0-alpha.2)

- Add a separate, draggable standard dock, visibility/size/opacity settings, a virtual battery, low-energy return and charging, sleep pose and wake-on-interaction. The dock follows the persisted home anchor, independent of wandering; battery is cosmetic only. Use existing timers; local settings separate from task and document data. Leave dock wakes NOVA and allows the existing wandering scheduler; no forced trip. Windows testing pending.

---

## V3.2 Alpha 1 — Universal Feeding Engine (3.2.0-alpha.1)

- Add alphanumeric document classification, ambiguous Text/Document choice and configurable Shift + Drop override. Preserve identifier case and zeros, existing 1.2-second animation and manual AP/EU/AM navigation. Reject unsafe/overlong input; no automatic public search fallback from document mode.
- Add Google, Bing, DuckDuckGo and validated custom HTTPS search templates with URL-encoded queries, first-use consent, independent search/recognition/feeding switches, English/Vietnamese settings and themed choice bubble. Consent resets on provider/template change or web-search disable. No feeding history or private server URL changes.
- Cancel pending choices on dismissal, new accepted drag, reminder, hide, click-through, standby or monitor topology change. Block duplicate drops during eating. Add separate local JSON preferences, console regression cases and preview version metadata. Existing rendering, task data, document DPAPI storage and updater workflow retained. Housing and Workshop deferred. Windows build/UI tests pending.

---

## V3.1.5 — Private Document Drop Settings (3.1.5)

- Add theme-matched settings window, enabled switch, three ordered template inputs, masked-by-default display and explicit TXT import. Available from Settings, tray and classic robot menu. Fresh installations have no embedded server URLs.
- Save configuration atomically with Windows DPAPI CurrentUser in a separate local settings store excluded from task backups and Git. Automatically migrate valid legacy TXT once, retain original for rollback; encrypted config takes precedence even if disabled/empty. Invalid/corrupt settings fail closed; explicit save repairs. Existing settings apply immediately, no restart; pending fallback cleared on save.
- Preserve direct browser navigation, manual AP/EU/AM fallback, document identifier validation and 1.2-second animation. Add settings regression cases; bump version and manifest. Windows build and DPAPI/UI tests pending.

---

## V3.1.4 — Document eating animation (3.1.4)

- Delay first browser launch until a 1.2-second eat, chew, swallow and smile sequence completes. Use the existing robot animation timer; no blocking sleep, additional timer or HTTP probe. Block duplicate drops and manual fallback during pending animation; cancel pending launch on hide/standby/click-through/exit.
- Shorten confirmation bubble to Opening document · AP/EU/AM (host suffix; generic hosts use numbered labels). Keep direct navigation, local template order and manual fallback. Add timeline and label tests; bump version/manifest.

---

## V3.1.3 — Direct document navigation (3.1.3)

- Replace preflight HTTP lookup with direct browser navigation, one URL per explicit action. Preserve drag, swallow, identifier validation and local server templates. Add manual next-server action in tray and classic menu. No automatic validation; browser handles its own authentication and networking. Version metadata bumped; obsolete HTTP probe tests replaced with launch-order and failure tests.

---

## V3.1.2 — Document Drop (3.1.2)

- Add opt-in local document server configuration, Unicode/ANSI text drop validation, animated open mouth and swallow, checking/success/failure feedback in both renderers, and asynchronous ordered lookup with 5-second per-candidate deadline. Open only first recognized HTTP 200 document response, otherwise no launch. Reject URLs/paths, HTML/JSON/XML errors, redirects and invalid IDs. No credentials, arbitrary URL launch or recording of dropped text in NOVA data. The private configuration is distributed separately and excluded from public source/patch.
- Preserve previous task/reminder, focus, seasonal, wandering, menu and updater behavior; pause wandering/touch during lookup, cancel on hide/lock/click-through/exit. Add standalone console regression group with fake HTTP responses, no live network needed. Version and manifest bumped. Windows build and actual corporate network/browser test required.

## V3.1.1 — Companion Menu + Focus UI Fix (3.1.1)

- Replace opaque quick-menu panel and fake NOVA More hub with floating buttons anchored to the visible original robot. Smaller buttons, actual head-size clearance, inward corner arcs, adaptive side and full-circle layouts, classic fallback and Shift+right-click access.
- Replace the oversized single-tab Focus screen with a compact theme-aware panel, visible countdown and status, bounded task dropdown, clear timer actions, duration presets and settings. Remember task selection and focus/break durations; add daily focus counters without replacing lifetime totals.
- Automatic Christmas begins Dec 1 instead of Dec 15; ends Dec 26 as before. Updated both languages, seasonal greeting and boundary assertions.
- Preserve V3.1 weekday reminders, wandering hotfix, touch, seasonal effects and existing release workflow. Prior CS0136 test correction incorporated; updated geometry and focus tests.
- Windows compile and manual verification remain required before release.

## V3.1 — Living Companion (3.1.0)
- Integrate Alpha 1 Hotfix 1, Alpha 2 and Alpha 3, with daily startup greeting and the radial quick-action menu. Persist opt-out, optional nickname, summary and last greeting date. English/Vietnamese and actual calendar holiday messages. Defer to active task/reminder/update/standby conditions; avoid duplicate briefing summary.
- Right-click animated radial shortcuts: Add task, Today (current board), Focus, Reminders, Settings, Appearance, Wandering and Hide. Corner fan, clamped full circle, small-screen/classic fallback, center More, keyboard/escape/outside dismissal, menu-aware wandering and touch. Existing tray remains accessible.
- Add Mon / Wed / Fri and Tue / Thu to task recurrence and independent personal reminder schedules. Independent reminders do not require a due date, run while task is unfinished and do not repeat on the same day after acknowledgement. Missed dates skipped (late same-day delivery allowed). Existing regular/smart reminders unaffected. Recurrence keeps due time, skips missed dates and uses matching weekday. JSON migration defaults existing reminders to Once. Existing daily/weekly/monthly recurrence unchanged.
- Stable version metadata, publish guarded by main + manual publish + successful build/tests. No new timers, dependencies or external service. Source-level checks and independent Python simulations completed; Windows compile/UI/performance/upgrade testing outstanding. Do not publish before acceptance.

## V3.1 Alpha 3 — Seasonal Companion (3.1.0-alpha.3)
- Added automatic and manual seasonal headwear: Christmas, Tết, Halloween and Birthday; Classic/off restores existing cosmetics. Subtle/Festive setting, optional birthday month/day, optional particles in happy reactions, English/Vietnamese settings and non-saving renderer preview.
- Vietnam Tết date table 2025–2045 (UTC+7 dates); inclusive ±7-day window, birthday overrides holidays, manual fallback outside table. Feb 29 birthday uses Feb 28 in non-leap years. No new timers, assets or dependencies.
- Native retained 3D decorations and matching cached vector decorations, both inside existing robot footprint; particle layer follows existing animation cadence. Regular pet accessories temporarily hidden by seasonal hats; no change to unlocks or skin. Focus headphones remain. Preserved wandering Hotfix 1 and Alpha 2 interaction logic. Beta will add greeting and radial menu.
- Windows compile and runtime tests still pending; see verification and checklist.

## V3.1 Alpha 2 — Interactive Personality (3.1.0-alpha.2)

- Preserve Alpha 1 Hotfix 1's repeated wandering, saved home, idle input detection, cooldown/test frequency and diagnostics. Emergency return accelerates and brakes on the direct path with a nonzero speed floor, retaining exact arrival and the Back to work! bubble. Add startled eyes/exclamation mark, direction-aware lean and trails, reverse lean near home, small relieved bounce and recovery. Overlay/transform shared by native and cached 3D; robot models and skins unchanged.
- Add Interactive touch preference (enabled by default, including legacy data). Use Windows double-click interval and physical click rectangle, monotonic timing and existing timer. Single click toggles dashboard once; double clicks play a random happy reaction without toggling; repeated nearby taps cause a playful annoyed expression; sustained hover triggers one pet reaction per eligible hover. Drag and context menu cancel pending click. Existing hover setting independent. Minimal or animation disabled uses immediate single click. Touch reactions are visual only, never award pet progress or consume reminders. Higher-priority states override them.
- Add Startled, Rush, Relieved and Annoyed to shared face drawing and preview. English/Vietnamese transient reaction bubbles; mini list suppressed only while transient bubbles are visible. No new timers or dependencies. New pure logic tests for gesture arbitration, hover dwell, pose stages, speed profile, exact arrival and legacy data. Windows build/runtime tests pending. Seasonal and radial menu work remain out of scope.

## V3.1 Alpha 1 — Hotfix 1 (3.1.0-alpha.1, manual preview rebuild)

- User reported first outing and normal return worked, then no more wandering. Remove the persistent hover gate; actual Windows input still enforces idle eligibility and interrupts outings. Guard animation callbacks against reentry while moving WPF windows. Explicit monotonic cooldown/retry scheduler; repeated blocked checks no longer push the probe deadline forward.
- Add opt-in Test (10 seconds) frequency: 5-second idle threshold, 10-second cooldown, 3-second route retries. Normal frequencies unchanged. Test choice is saved like other settings; switch back after testing.
- Tray > Wandering status (debug) reports last scheduler state, last block/event, trip/return/cancellation counts, remaining cooldown and idle time. Foreground avoidance and other priority gates retained. Exact cause on user PC not established until runtime diagnostics.
- Added five consecutive normal return/rearm tests and retry/idle threshold tests. No new timer or data schema; Windows build and repeat behavior pending. Alpha 2 remains reserved for return animations and touch reactions.

## V3.1 Alpha 1 — Wandering Engine (3.1.0-alpha.1)

- Opt-in idle desktop wandering, configurable idle minutes, movement speed, frequency, movement area and automatic return. Current monitor bounds and foreground-window footprint checks at route planning; no route means defer. Home anchor remains unchanged unless the user manually drags the robot.
- Windows last-input timestamp detects mouse/keyboard activity without recording input content. On resumed activity, rush directly home at 240–500 logical pixels/s, show “Back to work!” while returning and for 2.5 seconds after arrival. Higher-priority work, reminders, updates, hiding, fullscreen and manual interaction cancel the excursion. The transient bubble never consumes a task reminder.
- Existing animation timer reused (moving target ~30 updates/sec, exploration dwell 10/sec); hidden robot still stops its timer. Existing 3D and cached renderers retained. Wandering disabled by default for safe migration. New saved settings have backward-compatible defaults. No new dependencies.
- Preview-only CI builds for `alpha/**` branches; stable release publishing rejects version suffixes. Updater still accepts stable releases only, including the matching final version for an alpha build. Alpha binaries are manually installed by testers.
- Alpha 2 planned: startled face, head lean, accelerated running/flying pose, braking/bounce and relieved return expression, plus touch reactions. These dedicated animations are NOT implemented in Alpha 1.
- Windows build, console tests, actual desktop behavior and performance pending.

## V3.0.4 — Unified Window Chrome (source RC)

- Applies shared 32-DIP themed title bar to dashboard, Productivity, Focus, all dashboard-created forms, and nested timer settings. Uses accent title text, subtle divider, themed hover states and red close hover. Native caption dragging and resize hit testing retained. Modal forms omit minimize; resizable forms retain maximize/restore and close. Main dashboard keeps minimize as well.
- Adds themed application-owned OK and Yes/No dialogs (task validation, delete/archive, backup, settings, and update prompts). Yes/No defaults to No; Escape or close cannot approve a destructive action. Startup/recovery emergency messages, updater-helper failures, and OS file pickers retain native appearance. Robot remains frameless.
- Includes previously reported CS0136 lambda rename in LogicTests.cs. Sets project/manifest version to 3.0.4 and configures local GitHub update repository; GitHub Actions workflow remains byte-identical.
- No new task features, schema changes, timers or dependencies. Runtime window chrome and dialog tests pending on Windows.

## V3.0.3 — Automatic update test (user-directed version bump)

- Version-only update test requested in the GitHub setup workflow. No new feature changes supplied. Publication and installed-update result have not been independently checked in this environment.

## V3.0.2 — GitHub Updates (source RC)

- Added hourly and manual GitHub Releases checks, a clickable robot Update badge, explicit installation confirmation and SHA-256/assembly version validation.
- Added executable-only update handoff, save-before-exit, atomic replacement and previous executable backup.
- Added Windows CI builds on main pushes and explicit manual release publishing after successful build/tests.
- Project version drives build output directory and GitHub tag. Existing task data remains in the same local location.
- Known limitations: public GitHub repository required; no Authenticode signing, no automatic crash rollback after a successful process launch; EXE-only updates cannot migrate additional runtime files. Temporary helper and previous executable may remain. Windows compilation and live GitHub tests pending.

# NOVA — cumulative version history

Newest first. Older entries describe historical builds, not current features.


---

## V3.0.1 — Compact Neon UI (RC2)

- Replaces mismatched native captions on dashboard/Productivity with a theme-matched compact 30-DIP title strip, resize and window controls. Other dialogs retain OS title bars.
- Compiled WPF TabItem, TabControl, ComboBox, ComboBoxItem and ScrollBar templates set coherent foreground/background pairs; selected neon tabs/items use dark ink. Explicit button foreground binding.
- Dense Kanban: three count tiles, consolidated toolbar, smaller lane headings, trimmed title/metadata/notes, compact icon actions, no percentage progress bars. In-progress lane uses lavender in dark mode. Task metadata and full text available in editor/tooltips; count tiles respect active filters. Card cache invalidates for full note changes.
- Robot head click toggles dashboard visibility; dragging and existing open-only reminder/tray/task commands remain unchanged. Modal dialogs block toggling, minimized board is restored.
- No new runtime dependencies, timers, assets or data schema. Existing data and all eight skins retained; new upgrade snapshot before-v3.0.1.json. Windows visual and build checks pending. Added one console regression assertion. See verification/checklist for limitations.

---

## V3.0 — Final Companion (RC1)

- Feature freeze on V2.7: neon dark palette, light theme, existing Kanban modules and both 3D modes preserved.
- Restore from the newest validated daily backup if primary, `.bak` and `.previous` are unavailable or corrupt; preserve invalid files. Validate dated names for retention; use culture-invariant dates.
- Harden notification state after suppression, dismissal, fullscreen and session changes; wait for active bubbles before sending automatic replacements. Route notices to the tray if the panel cannot fit. Acknowledge task/briefing delivery attempts after presentation; consume only the displayed personal reminder; other simultaneous one-shot alarms remain pending.
- Rebase regular/smart scheduling on a backward clock change while running without changing explicit deadlines or delivered one-shot alerts.
- Report startup initialization errors, reset stale status after restore, add a clean staged Windows build/test/package script and local PowerShell performance sampler. Invalidate the old verification marker before building; retain the previous portable folder and build/test logs. Revalidate same-day backup after launch or restore.
- New console regression cases for clock rollback, date-name validation and daily-backup recovery. Windows checklist included. No new runtime dependencies, background timers or model assets. Windows build/tests and performance measurements are still pending; this is a release candidate.

---

## V2.7 — Neon Optimization (source release candidate)

- Dark-theme neon accents, deeper navy surfaces, vivid urgency and completion colors, contrast-aware button/selection text, neon Kanban outlines and desktop panel colors. Light palette and stored accent names unchanged.
- Reuse unchanged Kanban cards and skip unchanged lanes; group visible tasks once and resolve the active board outside the per-task filter. Ordinary edits reuse existing cards; layout changes still rebuild. Trigger date-based refresh on deadline, midnight or clock rollback.
- Bounded top-12 mini widget selection, preserving pinned/deadline/ID order and pending count. No new timers; unchanged reminder scheduler.
- Adaptive dimmed robot update cadence (live 4/8 Hz, suppressed 2 Hz), reuse cursor sample, avoid redundant live-scene parent invalidations. Same meshes, textures, fallback and behavior engine.
- Enforce JSON export recovery size limit and validate same-day backup before accepting it on scheduled run; archive invalid backups before replacement. Existing backup path and migration maintained.
- Added regression cases for contrast, cache keys, deadline refresh, bounded selection and cadence. Windows compilation, WPF rendering and actual resource consumption remain unverified. Native calendar controls and incomplete Vietnamese localization remain limitations.

---

## V2.6 — Visual Overhaul (source release candidate)

- Added shared rounded button, input and progress styles, cohesive light/dark window palettes, theme-aware tables and typography, and six persisted accent presets with an Ocean fallback for older data.
- Polished Kanban navigation, lane count pills, hover outlines, priority chips, checklist progress and animated selected-board completion summary (all retained tasks including archived, independent of filters).
- Replaced the text-based seven-day completion chart with graphical bars and KPI tiles; improved calendar summary cards and focus timer presentation. Preserved the existing statistics definitions and scheduling logic.
- Native Windows calendar/date and dropdown templates remain; not a complete custom-control overhaul. No new background timers, third-party dependencies, or changes to the robot renderer. Windows compile/runtime checks still required. See VERIFICATION.md.

---

## V2.5 — Task Workspace (source release candidate)

- Added independent, named Kanban boards with a persisted selection, up to 30 boards, and a protected default General board. Old JSON tasks migrate to General with status and metadata intact.
- Added per-board custom active-work columns (up to eight) with add, rename, reorder, remove, drag/drop and menu-based movement. Original three fixed stages remain. Wide boards scroll horizontally.
- Added board selector to task editor, transfer command, board-scoped search/category/Today/Archive, clear filters and board-scoped archive-all. Filters persist for the running app session; reminders and productivity tools remain global. Mini widget opens the relevant board and task.
- Preserved recurring successor board, default To do state, completion/pet behavior, time records, tags and attachments. Removed columns fall back to In progress; removing a non-default board moves tasks/templates to General. Workspace changes participate in undo/redo and activity log. CSV includes board and workflow-column names; JSON backup includes workspace schema.
- One-time `before-v2.5.json` snapshot attempted. No new dependencies, background timers or textures. 21 additional console assertion call sites; structural/XML checks and inherited resource equality verified, but Windows compilation, C# tests and runtime verification remain pending. See VERIFICATION.md.

---

## V2.4 — Desktop Polish (source release candidate)

- Expandable mini task widget with clickable task cards, pinned/overdue labels, compact 3-card view, configurable expanded 4–12-card view (default 6), scrolling and board shortcut. Expansion preference persists.
- Rounded reminder panels with open, snooze 10 minutes and dismiss actions, configurable display duration, better long-message handling and separate visual accents for overdue reminders.
- Idle dimming, adjustable base/idle opacity and timeout; return to full opacity on nearby cursor, hover, drag, reminder, celebration or active work countdown. Optional short fades for manual robot show/hide and reminder transitions; immediate hide for lock/sleep/fullscreen/module disable.
- Work-area-aware panel placement above/below/left/right, preferred-side option, shrink and scroll fallback, stable head anchor; no-fit case leaves only the robot accessible. System-DPI awareness unchanged.
- Fixed Ctrl+Alt+T registration mismatch; retained tray fallback and inactive Quick Add. Cancel active drag on lock or explicit hide/module disable.
- New settings migrated with defaults; existing task, reminder, focus, pet, rendering and data recovery behavior retained. One-time pre-upgrade snapshot `before-v2.4.json`. No new assets, background scheduler or third-party dependencies.
- 12 new console test call sites; separate Python placement checks passed (5 fixed + 20,000 randomized). Windows build, C# test execution, runtime UI, animation and CPU/RAM/GPU verification still pending. Existing partial Vietnamese localization and mixed-DPI limitations remain.

---

## V2.3 — Living Robot (source release candidate)

- Native WPF Viewport3D scene with reusable meshes, real head rotation, curved emissive visor, geometry-based cosmetics and focus headphones, reactive rim lighting and animated waving arm.
- Auto / Real-time 3D / Cached 3D selection, handled initialization/update failure fallback, one-click tray safe mode, and head-rotation preview. Cached thumbnails and all eight existing shell images retained.
- Optional nearby mouse tracking for head and eyes, damped pose movement, time-based floating animation, occasional double blink, Confused and Wave expressions (18 total). Existing mood precedence, quiet modes, reminder interaction, pet unlocks and appearance settings retained.
- Existing timer reused; ~12/20 live animation updates per second, 4/8 cached, 2 minimal/static. Hidden robot stops animation. No third-party runtime or new background service.
- New renderer and tracking preferences migrate from old JSON without changing the modular schema. One-time `before-v2.3.json` snapshot attempted. V2.2 task workflow and all selected modules retained; no active task dependencies, Quick Add or speech.
- Source-only release: Windows compilation, WPF display on layered windows, runtime rendering, CPU/RAM and console tests unverified. Auto uses Windows graphics tier, not a measured rendering performance test; use cached safe mode if needed. Existing localization and mixed-DPI limitations remain.

---

## V2.2 — Modular Companion (source release candidate)

- Merged V2.0 reminder, recurrence, history/calendar/insights, timer, pet, desktop and recovery engines with V2.1 three-lane rounded Kanban, basic task editor and pre-rendered robot.
- Default modules: core, smart reminders, advanced tasks, calendar, insights, focus, virtual pet and 3D companion. Switches retain module data and stop optional automatic behavior. Focus window no longer duplicates Kanban.
- Restored selected task priorities, categories, tags, subtasks, recurrence, snooze, smart cadence, custom phrases, daily briefing, history, statistics, focus/Pomodoro, time tracking, pet progression and cosmetics. Daily briefing remains opt-in. No active dependencies, Quick Add or speech.
- Added pinning, Today and Archive filters, search/category filter, templates, in-session 20-level undo/redo, rescheduling, attachment references, cross-midnight quiet hours, one-shot individual reminders, three-task mini list, theme switching, 14-day local daily-backup retention, companion naming and capped activity log.
- Added eight cached shell textures and four cosmetic overlays; retained 3D-rendered artwork. No real-time 3D engine; staged for V2.3.
- V2.2 data schema migration preserves tasks and legacy metadata; restores selected module defaults and re-enables smart scheduling, pet animation and work countdown for old schemas. One-time original file snapshot attempted. Back up before upgrade; avoid downgrades.
- Verification: source checks and ZIP/resource checks only; C# compilation, console tests, WPF drag/drop, system tray, native hotkeys, mixed DPI and resource benchmarking require Windows. Partial localization and native theme limitations remain. See verification report.


---

## V2.1 — Simply NOVA

- Kanban-only dashboard, three columns, rounded pastel cards and simplified task editor.
- Single configurable reminder interval, pause/resume, hide/show.
- Ray-traced 3D robot shell with animated expressions; no runtime 3D engine.
- Removed user-facing Quick Add, time tracking, pet progression, smart schedules, recurring task automation, dependency blocking, speech, daily briefing, analytics and other advanced controls. Legacy metadata retained.
- Backup and restore remain in Settings; previous data snapshot on upgrade.
- Source build remains a Windows validation candidate; 3D artwork is pre-rendered.
- All changelogs consolidated into Version/CHANGELOG.md.


---

## V2.0 — historical release notes

# NOVA V2.0 — Stability and Desktop Companion

Windows 10/11, C# 7.3, WPF, .NET Framework 4.8. Offline. No AI, external packages, browser engine, or background service. Optional speech uses installed Windows SAPI voices. This is a release candidate source package, not a verified binary.

## Quick start / upgrade
1. Exit the previous NOVA via its tray menu. Copy `%LOCALAPPDATA%\NOVA` to a safe backup location.
2. Extract this ZIP. Visual Studio 2022 needs the .NET desktop development workload and .NET Framework 4.8 targeting pack. No admin privileges or Developer Mode are required to run the app; installing prerequisites may require IT approval.
3. Open `Developer Command Prompt for VS 2022`, change into this directory and run `BuildPortable.cmd`. It builds Release, runs the included console tests, and stages `dist\NOVA-2.0\NOVA.exe` (and config, if generated) only after successful tests. An earlier staged folder is not removed on test failure; check the command result before distributing.
4. Alternatively open `NOVA.csproj` in Visual Studio and build Release. Output: `bin\Release\net48\NOVA.exe`. Run `Tests\RunTests.cmd` for logic tests.
5. On Windows with .NET Framework 4.8 installed, the staged folder can be copied to another PC. Task data still lives in that PC's `%LOCALAPPDATA%\NOVA\tasks.json`, not beside the executable. Use JSON backup/restore to transfer tasks. No executable is included in this ZIP.

## V2.0 changes
- Startup reads primary JSON, `.bak`, then legacy `.previous`, using the same shape, length and duplicate-ID validation as backup restore. The first valid file is loaded. Invalid primary data is preserved in a uniquely named `tasks.json.recovery-*` file before the next replacement. If all candidates are invalid, startup warns and starts empty; do not assume that empty state means your data was deleted. Restore a known-good backup. No invalid primary overwrites a good backup on the first recovery save.
- Same-directory unique temporary files, flushed before atomic replace. A valid primary becomes `.bak` on normal subsequent saves; recovery save does not rotate an invalid primary into `.bak`. A 32 MiB limit keeps saves readable by the recovery validator. Failure leaves changes in memory, shows a dashboard/tray warning, and retries in 30 seconds instead of displaying a popup every scheduler tick. Explicit exit forces a save attempt and asks before discarding unsaved state. Windows session-ending event attempts a final save. Power loss/crashes can still lose changes since the last successful save.
- Lock and sleep events hide the robot, stop speech and pause an active work session. Unlock/resume restores the robot subject to its previous visibility/fullscreen settings; work remains paused until manually resumed. A scheduler gap over 15 seconds also pauses an active session and discards the ambiguous gap (may also happen when the UI is heavily stalled). This is not an automatic user-idle detector. Actual power/session event behavior needs testing on Windows.
- Reminders stay due while the dashboard is visible rather than acknowledging unseen notifications. Existing focus, snooze, pause and fullscreen suppression remain. Briefing and ordinary reminder saves use non-modal background retries.
- Calm robot animation uses 4 FPS, Playful 8 FPS; disabled animation uses 2 Hz state checks. Existing hidden-window timer suspension retained. Cached drawing pens; bounded cache; no new background timer. Scheduler skips completed tasks and avoids smart scanning when smart reminders are off. Dashboard status updates only while visible. No measured CPU/RAM benchmark yet.
- EN / VI button in Mission Control switches main dashboard, common task editor labels, filters and reminder settings controls. Persists language locally. This is partial localization: advanced windows, tray, messages, dropdown values and validation text may remain English. Task titles/categories and saved enum values are never translated. Quick Add still supports English and Vietnamese scheduling.
- Native multi-monitor, system-DPI and fullscreen heuristics retained from V1.5. No claim of per-monitor DPI correctness or new fullscreen detection coverage.

## Retained functionality
All V1.8 features remain in the source: floating robot, eight skins, sixteen expressions, three personalities, four accessories, pet rewards, recurring tasks, subtasks, priority/category, smart reminders, snooze and focus, global shortcuts, click-through, history/statistics/calendar, JSON backup and restore, CSV export, Quick Add English/Vietnamese, Pomodoro/Kanban/dependencies/time tracking, custom messages, daily briefing and optional local speech. Refer to V1.1–V1.8 changelogs for details.

## Validation
See `VERIFICATION.md`. Run all logic tests and the Windows smoke checklist before relying on NOVA for real tasks. No Windows WPF runtime or C# compiler in authoring environment; build, runtime, voice, lock/sleep, multi-monitor and CPU/RAM results are unverified. Do not describe this package as a production-tested executable.


---

## V1.8 — historical release notes

# NOVA V1.8 — Personal Assistant

Native Windows 10/11 WPF app, C# 7.3, .NET Framework 4.8. Fully offline: no AI, browser engine, cloud service or third-party packages. Optional speech uses Windows installed System.Speech / SAPI voices. Existing V1.7 task data, reminders, robot, pet, Pomodoro, time tracking, dependencies, Kanban, history and backup are retained.

## Build and upgrade
1. Exit the old version using its tray menu. Back up `%LOCALAPPDATA%\NOVA`.
2. Extract the ZIP. Open `NOVA.csproj` in Visual Studio 2022 with .NET desktop development and .NET Framework 4.8 targeting pack. Build Release or run `Build.cmd` in the Developer Command Prompt.
3. Run `bin\Release\net48\NOVA.exe`. Older data migrates on load. Do not reopen upgraded data in older versions; they may discard new fields.

## New in V1.8
### Bilingual Quick Add
Recognizes supported Vietnamese scheduling suffixes with accents (case-insensitive), and existing English suffixes, including mixed-language input. Original task body remains unchanged apart from optional leading “nhắc tôi/mình” and recognized scheduling suffixes. Use the normal editor or Quick Add's literal-text button if those suffixes are part of a title. All parsing is followed by a review and task editor, not automatic saving.

Examples:
- `Kiểm tra DUT ngày mai lúc 3 giờ chiều, ưu tiên cao #Work`
- `Gọi nhà cung cấp sau 45 phút`
- `Kiểm tra thiết bị mỗi thứ hai lúc 09:00`
- `Nộp báo cáo ngày kia lúc 8 giờ 30 phút sáng`
- `Kiểm kê mỗi 2 tháng ngày 20/12/2026 lúc 14h30`
- `Kiểm tra thứ sáu tuần sau`

Supported: hôm nay, ngày mai, ngày kia; thứ hai–thứ bảy, thứ 2–7, chủ nhật, optional tuần sau; ngày DD/MM/YYYY or YYYY-MM-DD; lúc HH:mm, lúc 14h30, lúc 3 giờ chiều, lúc 8 giờ 30 phút sáng; sau N phút/giờ/ngày/tuần; mỗi/hàng/hằng ngày/tuần/tháng, mỗi N ngày/tuần/tháng, mỗi weekday; ưu tiên thấp/bình thường/cao/khẩn cấp. `12 giờ đêm` means midnight; `12 giờ trưa` means noon. Bare hour uses 24-hour time; date-only defaults to 17:00. Slash dates require four-digit year. Bare weekday means next occurrence after today, not today. A weekday recurrence can start today if time is still upcoming. Unrecognized suffixes may stay in the title; review preview. Not a general Vietnamese NLP engine, and not a fully translated UI. Unaccented Vietnamese and arbitrary prose are not guaranteed.

### Custom reminder phrases
Mission Control > Assistant, robot context menu or tray > Personal assistant. Separate phrases for regular, due-soon, overdue. Empty fields use original greetings. Optional `{pending}`, `{overdue}`, `{soon}`, `{next}` tokens are replaced once. Counts and next task appear beneath. Up to 180 characters per phrase; expanded phrase capped at 240, task titles shortened, and tray messages may be truncated. Robot speech bubble adjusts height (up to 300 logical pixels) with a full-text tooltip. Custom phrases may be Vietnamese or English.

### Daily briefing
Open on demand from Mission Control, tray or robot context menu. Shows pending, due today (including overdue today), overdue, completed today, next task; manual window lists due/overdue pending tasks. Automatic briefing is OFF by default; enable and choose a local 24h time (default 09:00). At most one per day, on the first eligible scheduler tick at or after the time; no catch-up for previous days. Defers during disabled reminders, focus, snooze, Pomodoro suppression, fullscreen and an open dashboard. It may replace a regular reminder, acknowledges existing pending reminders to avoid immediate duplication and uses a finite notification duration even if ordinary messages persist until clicked. Hidden robot receives tray notification. If no tasks, shows all clear. Manual viewing does not mark automatic briefing as delivered. Delivery date and settings stored in JSON. Clock changes/restore of old data can affect this behavior.

### Local speech
OFF by default. Uses installed, enabled SAPI voices only; no voice download or AI. Select available voice or automatic (prefers English). A Vietnamese-compatible SAPI voice is required for natural Vietnamese pronunciation; availability depends on the PC. Some Windows OneCore voices may not be exposed to System.Speech. Test/Stop voice in settings. Automatic speech reads task counts by default; optional task details reads custom phrase/title too. Speech runs asynchronously; no queue buildup; current utterance is canceled on new speech, dashboard opening, hide/show, suppression or exit. Synchronous speech initialization/queue failure disables further attempts for the session until settings/test reset; text reminders continue. Manual test can be played by deliberate user action regardless of reminder pause; closes/stops with settings. Pomodoro completion notifications keep the existing non-speech behavior. Voice initialization is lazy, with no new timer. An installed speech engine may have its own resource use; measure on Windows.

## Verification
Run `Tests\RunTests.cmd` from VS Developer Command Prompt. Tests cover bilingual parsing, mixed language conflicts, custom tokens, briefing deferral, per-day deduplication, summary, counts-only speech text, settings serialization and legacy migration. The actual speech engine and WPF UI need Windows runtime validation. No Windows compiler is available in the authoring environment; C# tests are included, not executed here. Existing fullscreen heuristics, mixed-DPI and timer limitations remain. See V1.1–V1.7 changelogs.

### Windows smoke test
- Quick Add examples above; verify correct title, deadline, recurrence, priority and category before saving. Try invalid dates/times and literal-text fallback.
- Set custom phrases; manually remind with a pending, soon and overdue task. Verify default greeting when clearing custom phrase.
- Enable briefing for current time, close dashboard. Verify one notification, suppression during focus/fullscreen, and no second briefing after relaunch on same day. Test a backup/restore and old JSON migration.
- Test speech on/off, voice list and unavailable voice, counts-only vs task details. Enable speech, trigger reminder then enter focus or fullscreen; verify speech stops. Confirm text alerts remain available if speech is unavailable.
- Re-test V1.7 features (work timer, Kanban, dependency and recurring tasks), robot click/drag, click-through and tray controls.


---

## V1.7 — historical release notes

# NOVA V1.7 — Advanced Productivity

Native Windows 10/11 WPF app, C# 7.3, .NET Framework 4.8. Fully offline; no AI, packages, web engine, service, or admin privileges required. V1.6 source preserved as the base; existing JSON data path and single-instance mutex unchanged.

## Build and upgrade
1. Exit NOVA using the tray. Back up `%LOCALAPPDATA%\NOVA`.
2. Extract the ZIP. Open `NOVA.csproj` in Visual Studio 2022 with .NET desktop development and the .NET Framework 4.8 targeting pack. Build Release, or run `Build.cmd` in Developer Command Prompt.
3. Run `bin\Release\net48\NOVA.exe`. Older tasks/settings migrate on load. Do not reopen upgraded data in older versions, which may discard new fields.

## V1.7 features
- **Work sessions / Kanban** in Mission Control, tray menu and robot context menu.
- Focus (25 min), short break (5 min), long break (15 min), recommended every 4 completed focus sessions. Durations and interval adjustable. Breaks manually started, not automatic. Only one session runs at a time.
- Focus can be linked to a task or standalone. Manual stopwatch requires a pending, unblocked task. Pause/resume/stop; closing the session window does not stop the timer.
- Optional reminder suppression during running focus; independent of the existing focus/snooze settings. Pausing or ending a Pomodoro does not clear the user's other suppression settings. Completion alerts respect paused reminders, focus/snooze, fullscreen and dashboard visibility. If the dashboard is visible, status/counts show completion instead of a robot pop-up.
- Optional small countdown/stopwatch on the robot, headphones during running focus, sleepy break expression. No new graphics assets. Head/bubble clicks still open Mission Control.
- Time tracking saves accrued seconds per task; focus minutes also accumulate in a global total, including partially completed focus sessions. Fully finished focus intervals count as completed sessions. Breaks and paused time are excluded. No per-session history log. Uses a monotonic Stopwatch clock rather than the wall clock, checked by the existing 1-second scheduler. Time continues while the app is running, including elapsed time during suspension as reported by the system clock; pause manually before leaving. Session itself is not restored after exit/restart/restore. Time is saved on normal stop, exit and at approximately 60-second checkpoints during work; a crash may lose time since the last successful save.
- Task editor includes prerequisite checkboxes. Pending prerequisites block starting the timer, moving to In progress, or completing the dependent task. Self/circular/missing dependencies rejected on save. If a prerequisite is deleted, dependents stay blocked until the missing link is removed. Reopening a prerequisite blocks pending dependents again, without altering completed history. Recurring successors start with zero tracked time, no dependencies, and To do status; select new occurrence prerequisites explicitly if needed.
- Kanban board: To do, In progress, Blocked, Done. Drag/drop or buttons. Blocked is computed, not directly assignable. Completed recurrence with successor retains the existing reopen protection. Completing a card uses the same completion path as the dashboard (including subtask prompt, recurrence and pet reward).
- JSON backup includes new settings and totals. CSV adds tracked seconds, focus sessions, in-progress flag and prerequisite IDs. Active runtime sessions are intentionally not serialized.
- Keeps original skins, virtual pet, Quick Add, reminders, desktop integration, history/calendar, and backup/restore features. See prior changelogs.

## Verification and limitations
Run `Tests\RunTests.cmd` on Windows in the VS Developer Command Prompt. New tests cover prerequisites, cycle prevention, blocked completion, clock, pause/resume, completion counting, break cadence, recurrence and migration. Tests are included but not executed in the Linux authoring environment. WPF compilation, real Windows drag/drop, countdown layout, system sleep behavior and resource usage are unverified. Existing fullscreen heuristics and mixed-DPI limitations remain. No new background timer; only the existing scheduler and robot animation timer. No actual CPU/RAM measurements claimed.

### Windows smoke test
- Start a 1-minute focus linked to a task. Hide/unhide robot, close timer dialog, verify countdown and task time; pause for 10 seconds, resume and verify those seconds were excluded.
- Complete a focus session; verify one session count and no break time added. Start a short break manually. Verify pause/focus/snooze/fullscreen overrides remain intact.
- Add A and B, set B dependent on A. B is blocked. Attempt A -> B cycle and verify rejected. Complete A, then drag B into In progress and Done. Verify pet reward and history. Delete a prerequisite and verify missing-link handling.
- Save/exit/relaunch; verify accumulated seconds and settings survive, timer stays stopped. Export CSV and restore a backup; verify data and cancellation of any active session.
- Test keyboard/tray/robot controls on Windows, especially multiple monitors and click-through.


---

## V1.6 — historical release notes

# NOVA V1.6 — Virtual Pet

Native Windows 10/11 C# WPF source project, .NET Framework 4.8, C# 7.3. Offline, no AI, NuGet packages, browser engine, or external asset downloads. No administrator rights required for normal operation.

## What's new
- Open **Virtual pet** in Mission Control, the robot context menu, or system tray.
- Happiness starts at 50/100. First completion of a task adds 8; an optional daily greeting adds 2. Happiness is capped at 100 and never decays. No penalties for overdue tasks, days away, or stopping reminders.
- Lifetime rewarded completions unlock cosmetics; existing six skins are always available. Reopening and re-completing an occurrence does not earn twice. A new recurring occurrence is independently eligible. Deleting a task does not reduce lifetime progress.
- Bow (free), Halo (5), Aurora skin (10), Crown (15), Star pin (25), Solar skin (30). These are local cosmetic achievements, not a currency or purchase system.
- Four extra idle expressions: scanning, blushing, bouncing, heart eyes. Calm and Playful use different frequencies; Minimal remains quiet. Turn off extra pet animations independently of the existing animation setting.
- Live cosmetic preview and happiness gauge. Save cosmetics to apply; greeting is an immediate action even if the dialog is subsequently canceled. Clicking the robot or a reminder still opens the task dashboard. No extra automatic messages, sounds or pop-ups from the pet system.
- Pause, focus, snooze, alerts and fullscreen suppression retain priority. Greeting only triggers a visible reaction when animation and pet behaviors are enabled and the robot is visible, not suppressed, and not Minimal.
- Progress and cosmetics are part of existing local JSON and JSON backup/restore. CSV remains a task-only export. Restoring an old snapshot restores its corresponding progression.

## Upgrade and run
1. Exit previous NOVA using the system tray.
2. Back up `%LOCALAPPDATA%\NOVA` (especially `tasks.json`).
3. Extract this ZIP. Open `NOVA.csproj` in Visual Studio 2022 with .NET desktop development and the .NET Framework 4.8 targeting pack installed.
4. Build Release (`Ctrl+Shift+B`) or run `Build.cmd` in Developer Command Prompt for VS 2022.
5. Run `bin\Release\net48\NOVA.exe`.

Existing completed tasks are credited once on migration (including legacy completions with unknown dates), with starting happiness 50 + 5 per historical completion, capped at 100. No invented completion dates. Existing tasks, reminders, desktop settings, and six skins are retained. Don't open upgraded data in older releases because unknown fields may be discarded. Backups retain pet progression and each occurrence's credit flag. Use a backup from before upgrading if rolling back.

## Performance design
The original one-second reminder scheduler and 125 ms visible animation timer are reused. No new timers, images, sound files, services, or models. Animations stop while hidden. Cosmetics use WPF vector drawing. Pet logic runs on task completion, greeting, settings/migration and existing idle selection only. Actual RAM/CPU and executable size are not measured here.

## Tests
Run `Tests\RunTests.cmd` on Windows using Developer Command Prompt. Includes previous reminder, recurrence, parser, productivity, backup, and desktop tests, plus V1.6 pet migration, cosmetic gating, happiness cap, no decay, one-per-day greeting, recurrence, credit duplication, persistence and emotion priorities.

Manual Windows checks:
- Upgrade from V1.5 with completed tasks. Verify earned cosmetics, existing skin and reminder settings.
- Complete and reopen a task; confirm no duplicate reward. Complete a new recurring occurrence.
- Save a cosmetic, restart and restore a backup. Verify skin, accessory, happiness and lifetime count.
- Click robot or bubble; drag robot, use tray, shortcuts, click-through, monitor and fullscreen behavior.
- Verify pet reactions never override reminder/focus expressions; disable pet animations and test Minimal.
- Verify no extra reminder while all tasks are completed. Test sound and no-animation settings.
- Check CPU/RAM in Task Manager during idle, hidden, and reminder display.

Source-only release: Windows WPF compilation, automated C# test execution, runtime UI and resource measurements are not verified in this Linux environment. Existing V1.5 fullscreen geometry and system-DPI limitations remain.

## Prior versions
See `V1.1_CHANGELOG.md` through `V1.5_CHANGELOG.md` for the preserved functionality and usage instructions.

Next planned V1.7: Pomodoro, time tracking, task dependencies and Kanban. No AI required.


---

## V1.5 — historical release notes

# NOVA V1.5 — Desktop Integration

Native Windows 10/11 WPF, C# 7.3, .NET Framework 4.8. Offline, no AI, no third-party packages, no additional background timers, no administrator privileges required for normal use.

## Build / upgrade
Exit NOVA using the tray icon. Back up `%LOCALAPPDATA%\NOVA`. Extract this ZIP into a new folder. Open NOVA.csproj in Visual Studio 2022 with the .NET desktop development workload and .NET Framework 4.8 targeting pack; select Release and build (Ctrl+Shift+B). Alternatively run Build.cmd from the VS 2022 Developer Command Prompt. Run `bin\Release\net48\NOVA.exe`. Re-save Windows startup settings if the executable path changed. Do not run older and newer versions concurrently; old versions may discard newer settings.

## Desktop settings
Open Mission Control > Desktop, right-click the robot > Desktop settings, or use the tray menu. New controls:
- Choose a connected display. Drag the robot between monitors; it remains inside the destination monitor's work area. Positions are normalized relative to each selected monitor's available travel. On unplug, fall back to the primary monitor without discarding the preferred monitor, and return when its Windows display name reappears. Dragging or selecting a different monitor replaces that preference. Display names may change after hardware/driver changes.
- Optional bottom-right reset. Edge snap is enabled by default, threshold 18 logical pixels (0–64). Snap only after drag, not while moving. The speech bubble remains inside the current monitor's work area and follows the existing anchor logic. An exceptionally small work area may not fit the largest robot or bubble.
- Fullscreen standby (enabled by default): check the foreground window about once per second. When it covers the robot's display, hide the overlay, stop its animation and defer scheduled and manual reminders without acknowledging them. The dashboard does not automatically open. On returning to a normal desktop, the robot appears unless manually hidden; due reminders become eligible again subject to pause/focus/snooze and the existing dashboard-open policy. An already displayed bubble is dismissed when entering standby; it is not replayed. If the robot is manually hidden, regular notifications use the system tray as before, unless fullscreen standby is active. The fullscreen detector is a Win32 geometry heuristic, not an exhaustive exclusive-mode or game detector. Normal captioned maximized windows are excluded; some unusual borderless/maximized windows or games may be misclassified. Disable this option if necessary.
- Click-through (disabled by default): both the robot and its bubble stop intercepting mouse input. They remain visible and animate normally. Use tray > Toggle click-through or Ctrl+Alt+T to restore mouse interaction. The tray remains available even when global hotkeys are disabled or unavailable. Manual hide is separate from click-through and fullscreen standby. No keyboard or mouse hooks are installed.
- Global shortcuts (enabled by default) use Windows RegisterHotKey, with no-repeat. Registration conflicts are listed in Desktop settings and do not block startup. Shortcuts can be disabled together, and saving settings retries unavailable registrations. Fixed combinations for this version:
  - Ctrl+Alt+N: open dashboard
  - Ctrl+Alt+Q: Quick Add
  - Ctrl+Alt+H: hide/show robot
  - Ctrl+Alt+T: toggle click-through
  Dashboard and Quick Add shortcuts avoid opening another task dialog while a modal dialog is open. Existing Ctrl+Shift+N inside Mission Control remains available. Shortcuts are registered even while robot is hidden; released on normal exit. Windows may reserve or intercept some shortcuts (e.g. another app or keyboard layout). Tray controls are the fallback.

## Compatibility and performance
V1.4 parser, V1.3 productivity/calendar/history/backup, V1.2 skins/personality, and V1.1 task/recurrence/smart reminder algorithms remain. New desktop preferences are stored in the same JSON file and included in backups. V1.4 X/Y on the primary monitor migrate to normalized coordinates. This version explicitly uses system DPI awareness for consistent coordinates across virtual desktop; mixed-DPI monitors may be bitmap scaled and appear softer, rather than using per-monitor DPI v2. No new background timers: monitor geometry and foreground detection share the existing 1-second Core timer. Hidden robot animations stop. Resource usage not measured.

## Verification / Windows smoke tests
Run `Tests\RunTests.cmd` from VS Developer Command Prompt. New assertions cover normalized coordinates, negative screen origins, snap thresholds, fullscreen coverage, reminder deferral, desktop defaults and JSON migration/roundtrip. The source package was statically checked, but C# compilation and tests were not executed in the Linux authoring environment. Actual Windows integration and performance require testing.

1. Build, run, and check legacy task data, Quick Add, recurring tasks, productivity and backup/restore. Test the default settings, change them, restart, confirm persistence.
2. Connect a secondary monitor left/right/above the primary, including a negative origin. Select it from Desktop; drag across displays and snap to each edge. Verify reminder bubbles remain visible and robot remains stable. Unplug/reconnect and verify fallback and return, resize resolution, change taskbar position, test 100%/125%/150% and mixed scaling.
3. With a pending due task, open F11 browser fullscreen on the robot's monitor. Confirm the robot disappears within the polling interval, no tray pop-up or sound occurs, then leave fullscreen and confirm overdue reminders remain eligible. Repeat fullscreen on the other monitor and normal maximized windows. Check manual hide, pause, snooze, focus, and disable fullscreen standby. Test exclusive fullscreen separately.
4. Enable click-through; click a document beneath the robot and bubble, verify clicks reach the document. Recover via tray and Ctrl+Alt+T; confirm clicking and dragging work again. Test while hidden, across restarts, and with shortcuts disabled.
5. Test all four global shortcuts with Notepad active, robot hidden and visible, and another modal dialog open. Test registration conflicts and re-registration after exit. Check that reminder display does not steal focus. Monitor Task Manager for CPU/RAM with robot visible, hidden, and during fullscreen.

## Previous releases
See V1.1_CHANGELOG.md, V1.2_CHANGELOG.md, V1.3_CHANGELOG.md and V1.4_CHANGELOG.md. Next planned: V1.6 Virtual Pet.


---

## V1.4 — historical release notes

# NOVA V1.4 — Quick Intelligence

Native Windows 10/11 C# WPF application for .NET Framework 4.8 and Visual Studio 2022. Fully offline, no AI, no third-party packages, no network or additional background services.

## Build and upgrade
1. Exit NOVA from its system tray and back up `%LOCALAPPDATA%\NOVA`.
2. Extract this ZIP into a new folder. Open `NOVA.csproj` in Visual Studio 2022 with the .NET desktop development workload and .NET Framework 4.8 targeting pack. Select Release and build (Ctrl+Shift+B), or run `Build.cmd` in a Visual Studio Developer Command Prompt.
3. Launch `bin\Release\net48\NOVA.exe`. The existing JSON storage format is unchanged. Re-save Windows startup settings if the executable path changed. Do not run both versions together.

## Quick Add
Open Mission Control and choose **Quick add…** (Ctrl+Shift+N inside the dashboard), or right-click the robot or system tray icon and choose **Quick add task**. Type one sentence, inspect the live parsed preview, then select **Review in task editor** (or Enter). The normal Add task editor is prefilled; modify any field, notes or checklist, then select Save task. Cancelling either dialog creates nothing. Choose **Use literal text** to bypass all parsing. Refresh preview recalculates relative dates against the current clock; otherwise the reviewed deadline stays identical to the last preview. Quick Add does not modify existing tasks or settings. Same-title/deadline and same-minute deadline warnings are informational and do not automatically move tasks.

## Supported grammar and examples
Scheduling directives are recognized at the end of a task, separated by spaces, commas or semicolons, in flexible order. English scheduling keywords; Unicode task and category names, including Vietnamese, are supported. An optional leading `Remind me to` or `Remind me about` is removed.

| Example | Result |
|---|---|
| Check DUT tomorrow at 3 PM, high priority #Work | Tomorrow 15:00, High, Work |
| Inspect fixture every Monday at 09:00 | Next Monday 09:00 (today if Monday and still in future), weekly |
| Call supplier in 45 minutes | Relative local deadline |
| Review notes on 2026-12-20 at 16:30 | Exact date/time |
| Submit report by 20/12/2026 16:30 | DD/MM/YYYY date/time |
| Backup every 2 weeks tomorrow at 18:30 | Every two weeks from tomorrow |
| Check meter monthly | Monthly from next 17:00 |
| Check report tomorrow category: "Test Lab" urgent priority | Named multiword category and Urgent |
| Read notes | No deadline |

Rules: today/tomorrow; bare weekday means next occurrence strictly after today; `next Monday` etc. means the following Monday–Sunday week. ISO YYYY-MM-DD and DD/MM/YYYY accepted; no US month-first interpretation or slash dates without year. Times: 24-hour HH:mm, at 15, 3 PM, at 3:30 PM, by 15:30; bare hours mean 24-hour time and warn. Date-only and recurrence-only use 17:00 local time; time-only chooses the next future occurrence. Relative minutes/hours/days/weeks use the local PC clock and round up to minute precision. Daily, weekly, monthly, every N days/weeks/months (1–365), every Monday etc. supported. An explicit date must match a weekday recurrence. Priorities Low/Normal/High/Urgent and `priority: high`, categories `#Work` or `category: "Test Lab"`. Conflicting recognized metadata and invalid dates/times are rejected. Unknown trailing directives are retained as title text, with a warning for common scheduling-like patterns. A past deadline is allowed but flagged. The parser is intentionally not general natural-language understanding; check the preview, especially with ambiguous literal titles, uncommon phrasing, or unsupported scheduling words. No yearly recurrence, holiday calculations, multiple tasks in one entry, automatic conflict resolution, or separate alarm engine. Input limited to 1000 characters and one line.

## Compatibility and performance
No data schema change; V1.3 history, calendar, CSV, backups, recurrence, subtasks, categories, smart reminders, focus, snooze, skins, emotions, animation and tray remain. QuickEntry.cs is a pure parser; only called while entering a task. No extra timers or external dependencies. Primary-monitor limitation unchanged. See V1.1_CHANGELOG.md, V1.2_CHANGELOG.md and V1.3_CHANGELOG.md for earlier functionality.

## Verification
Run `Tests\RunTests.cmd` from a Visual Studio Developer Command Prompt. The expanded suite covers combined fields, relative time rounding, ISO/day-first dates, weekdays, recurrence, AM/PM boundaries, invalid values, conflicting instructions, Unicode, unsupported instructions and integration with the existing recurrence engine. Static C# delimiter checks, project XML checks, archive integrity and source comparison are available in the authoring environment. C# compilation, actual tests and Windows WPF runtime verification are not performed here because no compiler/runtime is available. No measured RAM/CPU values are claimed.

Windows smoke tests: open Quick Add from all three entry points; check Ctrl+Shift+N in dashboard, press Enter to review, inspect due/priority/category/recurrence; cancel both stages and confirm no task is created; verify literal text and no-deadline tasks, refresh relative preview, save and reopen the app; check same-minute and duplicate warnings, edit parsed tasks and use recurring tasks to generate successors; compare old robot appearance, reminders, productivity and backup/restore. Verify keyboard focus, DPI and small window sizes. Confirm the app still operates with network disabled.


---

## V1.3 — historical release notes

# NOVA V1.3 — Productivity

Native C# WPF for Windows 10/11, .NET Framework 4.8, Visual Studio 2022. Offline, no AI, third-party packages, graphics assets, or database server.

## Upgrade and build
1. Exit NOVA using the tray menu. Copy `%LOCALAPPDATA%\NOVA` to a safe location.
2. Extract into a new directory. Open `NOVA.csproj` in Visual Studio 2022 with .NET desktop development and the .NET Framework 4.8 targeting pack. Build Release (`Ctrl+Shift+B`), or run `Build.cmd` in the Developer Command Prompt.
3. Run `bin\Release\net48\NOVA.exe`. Data is read from the existing `tasks.json`; old tasks remain available. If using Windows startup, re-save startup after moving the executable. Do not downgrade against migrated data or run both releases simultaneously.
4. Click the robot or reminder to open Mission Control. New buttons: History / statistics, Calendar / daily summary, Backup / restore. Each opens the corresponding tab. No automatic summary popups were added.

## New functionality
- Creation timestamps for new tasks and generated recurring occurrences. Completion timestamps and a snapshot of the due date when completed. Deadline edits after completion do not change the recorded on-time outcome. Reopening clears the completion record; completing again records a new time. Recurring completed occurrences retain history and successors start with no completion timestamp.
- Completed task history: today, last 7/30/90 days, all history; outcome filter (on time, late, no deadline, unknown); search titles, notes, categories; view/edit existing tasks. Unknown legacy completion dates are shown only in All history. No fake dates are assigned. Statistics reflect retained records, not an immutable activity audit log. Deleting a task removes its history.
- Statistics: created and completed counts within selected date period (inclusive local calendar days); on time, late, no deadline, unknown legacy completions (all-time count); on-time rate = on time / (on time + late), N/A if no rated completions. History search and outcome filters do not change the aggregate figures. A separate seven-day completion trend shows daily counts.
- Calendar: pick any date to view due, created and completed task events; current pending tasks due that day and total current overdue count. Monthly activity list shows days with due or completion events. Calendar reflects current recorded due dates and retained tasks, not historical snapshots or future recurring occurrences not yet generated. Daily summary is on demand, with Today shortcut. History and calendar update on opening, selection/filter change, editing and manual refresh.
- JSON backup: all current tasks and subtasks, timestamps, settings and robot position. Restore replaces the dataset, not merges. A 32 MB input limit, JSON root/array structure checks, task entry checks, duplicate ID checks and normalizing/reading data occur before confirmation. A unique `before-restore-*.json` recovery file is saved in the live data folder before the new state is written atomically. The original in-memory state is kept if the new disk write fails. Reminder schedule is reset after restore to avoid stale reminders, robot appearance/position/visibility/topmost applied immediately. Windows startup registration is OS state and not restored. User-chosen export destinations inside the live data folder are blocked. Recovery copies can be selected for restore. A failure applying the UI after successful disk commit may require restarting NOVA; the recovery copy remains.
- CSV export: UTF-8 BOM for Excel, all retained tasks, dates, due-date snapshot, outcome, category, priority, notes, recurrence and subtask counts. Quoted/escaped CSV fields; text starting with common spreadsheet formula triggers is prefixed with an apostrophe. CSV is for analysis, not restore. JSON is the full backup format.

## Preserved functionality
V1.2 skins, personality, emotions, appearance settings, sounds, quiet animations, floating robot, stable clickable reminder bubbles, task editing, recurrence, subtasks, categories, search, smart scheduling, snooze, focus, tray, startup and single-instance protection. See V1.2_CHANGELOG.md and V1.1_CHANGELOG.md. No new background timers or services; the existing scheduler and personality rules are unchanged. Primary monitor only.

## Verification and Windows tests
The authoring environment has no Windows WPF runtime or C# compiler. Static C# delimiter checks, XML parsing, source comparison and ZIP integrity are checked. This does not establish compile or runtime correctness. The expanded `Tests\RunTests.cmd` suite is provided but not executed here. It includes V1.1/V1.2 tests plus V1.3 timestamp, recurrence, migration, date range, history, statistics, CSV quoting/encoding, backup replacement and invalid-file rejection tests.

Windows smoke tests:
- Start with V1.2 data containing completed and pending tasks. Verify legacy completed dates are Unknown in All history, excluded from dated stats; settings and robot remain unchanged.
- Add tasks with past, future and no deadlines, complete them, then verify history and on-time rate. Edit completed deadline and verify recorded outcome stays unchanged. Reopen and re-complete; confirm recurring successor gets a fresh checklist and timestamps.
- Select days in calendar, switch months, open edit from both lists, confirm summary and event counts. Use a 100% and 150% DPI display and resize window.
- Back up; change tasks/settings, then restore backup. Verify old state recovery JSON exists, replacement data matches backup (except reset schedule), robot skin/size/position/topmost/visibility correct, and restore persists after restart. Cancel a restore, try invalid/duplicate/oversized JSON and confirm live state unchanged. Check read-only/unavailable destination handling. Export to CSV and open in Excel; test commas, quotation marks, newline, Vietnamese text and formula-like text.
- Recheck all V1.2 reminders, pause, focus, hide/unhide, sounds and animation. Check resource usage via Task Manager while idle, hidden, and with productivity window open. No measured RAM/CPU figures are claimed.

## Next release
V1.4 Quick Intelligence: offline rule-based natural-language task entry and scheduling. No AI model required.


---

## V1.2 — historical release notes

# NOVA V1.2 — Robot Personality

Offline native WPF desktop task companion for Windows 10/11, C# 7.3 / .NET Framework 4.8. No external packages, web engine, AI, or media assets.

## Build and upgrade
1. Exit the previous NOVA from the system tray. Back up `%LOCALAPPDATA%\NOVA`.
2. Extract to a new directory. Open `NOVA.csproj` in Visual Studio 2022 with the .NET desktop development workload and .NET Framework 4.8 targeting pack. Select Release and build (Ctrl+Shift+B), or run `Build.cmd` from Developer Command Prompt for VS 2022.
3. Run `bin\Release\net48\NOVA.exe`. Previous task data, settings, and robot position are read from the same JSON file. Missing appearance fields receive V1.2 defaults. Re-save startup if the executable path changed. Do not run both versions or downgrade using upgraded data.
4. Click the robot or its message to open Mission Control. Right-click the robot or tray icon to access controls. Choose Robot / Customize robot to change appearance.

## V1.2 changes
- Six vector skins: Pearl (silver/cyan), Midnight (dark/cyan), Mint (green), Sunset (warm orange), Violet (purple), Retro (cream and green, squarer screen).
- Three personalities: Calm (7–14 seconds between idle expression selections), Playful (3–7 seconds, more expressions and playful reminder copy), Minimal (mostly static, occasional blinking, plain reminders). Idle expression returns to neutral after a short hold. Random rolls may choose neutral, so not every selection produces a visible change.
- Twelve expressions: Idle, Curious, Happy, Sleepy, LookLeft, LookRight, Yawn, Wink, Excited, Reminder, Overdue, Celebrate. Alert colors and sleep are independent of skin. Mouse hover produces curiosity if enabled; task completion briefly celebrates, unless the robot is hidden or reminders are suppressed. Speech animation lasts only the first three seconds of a reminder. No speech synthesis.
- Size 60–160% in 10% increments. Vector graphics scale without external images. A preview shows all skins, sizes, and expressions; Save commits, Cancel leaves live settings unchanged. Restore defaults resets the draft only.
- Idle animation, mouse reaction and sound are separately configurable. Optional reminder and completion sounds use Windows system sounds; default is silent. No sounds for hidden robot or suppressed reminders (Windows may play its own tray notification sound independently). Test sound is explicit and uses the dialog checkbox.
- Priority: pause/focus/snooze → alert → celebration → hover → idle. Minimal or disabled animation does not block deadline expressions. Focus remains silent and sleepy. Hidden animation timer stops. The existing one-second scheduler remains. Animated mode uses an 8 Hz UI timer; static mode uses a 2 Hz timer and redraws only when state changes. Minimal mode avoids idle bobbing. Idle memory/CPU are not measured.
- Speech bubble placement keeps a stable head anchor and chooses above/below depending on space. Dragging and changing robot size retain a consistent position. Primary monitor only; unusually small work areas may cause bubble overlap.
- Existing V1.1 features preserved: add/edit/delete/complete/reopen, deadlines, priority, subtasks, recurrence, categories, filtering/search, reminder intervals, smart scheduling, snooze, focus, system tray, startup, local persistence and single-instance protection. See V1.1_CHANGELOG.md for details.

## Tests and verification
Run `Tests\RunTests.cmd` from Developer Command Prompt for VS 2022. It compiles the actual MissionLogic.cs and Personality.cs, without WPF or external test frameworks. Prior V1.1 logic cases are retained. New cases cover appearance migration, JSON roundtrip, invalid settings, mood priority, static mode, personality variety, timing bounds and messages. These are supplied but not executed here: the authoring environment has no Windows or C# compiler. Project XML, ZIP integrity and source delimiter checks are performed separately; these do not prove compilation or UI behavior.

Windows smoke test checklist:
1. Upgrade with a backup of V1.1 data; verify tasks, filters, recurring tasks and existing reminder settings. Restart and confirm saved appearance and position.
2. Cycle six skins and twelve preview expressions. Resize from 60% to 160%; drag to each corner. Verify reminder bubble above/below, no head jump, no clipping at normal screen sizes and 100%/125%/150% DPI. Click bubble/head to open dashboard; dismiss a bubble by timeout. Confirm drag doesn't open dashboard.
3. Try Calm, Playful, Minimal and static mode. Verify hover toggle, blinking, idle expressions, brief celebration and talking. Hide/unhide via tray and check idle CPU/RAM; no repeating redraws while hidden.
4. Set reminder interval to 1 minute with smart off and verify a pending task triggers a reminder. Test smart deadline alert, snooze, pause, focus and expiry; confirm no reminders or application sounds while suppressed. Dashboard already visible must not auto-popup. Check sound off/on and manual test sound.
5. Confirm no task/reminder regression: add/edit/delete/complete/reopen; recurring next occurrence, subtasks, category filtering; settings persistence and startup. Run automated logic test suite.

## Known limits
Source release, not a compiled executable. Windows build, actual rendering, animation smoothness, DPI interaction and performance are unverified. App must be running to remind; no background service. Primary monitor only. No cloud, installer, AI or audio assets. V1.3 remains the history/statistics/export release.


---

## V1.1 — historical release notes

# NOVA V1.1 — Smart Companion

Native C# WPF desktop companion, Windows 10/11, .NET Framework 4.8. Offline, no AI, external packages, browser engine, accounts, or network calls.

## Build and upgrade
1. Exit V1.0 from the system tray. Back up `%LOCALAPPDATA%\NOVA` before upgrading.
2. Extract this ZIP into a new folder. Open `NOVA.csproj` in Visual Studio 2022 (Desktop development with .NET workload and .NET Framework 4.8 targeting pack). Select Release and build. Alternatively run `Build.cmd` in Developer Command Prompt for VS 2022.
3. Run `bin\Release\net48\NOVA.exe`. It reads the same `%LOCALAPPDATA%\NOVA\tasks.json` as V1.0, filling in missing V1.1 fields. Re-save the Windows startup setting if upgrading from a different executable location. Do not run both versions or downgrade against the upgraded JSON: V1.0 may discard new fields.
4. If the robot was hidden, use the tray icon (including the hidden tray icons). Click the robot or its speech bubble to open Mission Control.

## What changed
- Existing floating robot, idle emotions, animation, draggable position, clickable speech bubble, local tasks, priorities, tray controls and startup retained.
- Categories: select existing categories or type new names. Filter and search tasks, notes, category and checklist text. Due-today filter.
- Subtasks: add, rename, remove and check individual steps in the edit dialog. Save commits all changes; Cancel discards the draft. Completing a parent with unfinished steps asks for confirmation to complete them too.
- Recurrence: daily, weekly or monthly, every 1–365 units. Requires a deadline. Completing an occurrence keeps its completed record and creates one new future occurrence with the same settings and unchecked steps. Missed occurrences are skipped; completing early schedules after the original deadline. Monthly repeats retain the original day (31 Jan → last day of Feb → 31 Mar). A completed occurrence that generated a successor cannot be reopened, avoiding duplicate recurrence chains. Deleting a pending recurring occurrence stops that chain; previous completed records remain.
- Smart reminders: enabled by default, adjustable in Settings. Regular interval remains the maximum time between reminders while tasks are pending. Default intervals: within 24h 30 min, 3h 15 min, 1h 10 min, 15m 5 min, overdue 15 min. Crossing a deadline/urgency threshold may prompt a reminder earlier. The nearest deadline is displayed, alongside pending, overdue and soon counts. One shared reminder combines tasks and resets the reminder clocks; no independent pop-up per task. Newly created/changed near-due tasks may trigger promptly. If the dashboard is visible, the scheduler advances without displaying a redundant reminder. No automatic focus stealing.
- Focus: choose custom 1–1440 minutes or presets 25/45/60/120. Snooze: custom or 5/10/15/30. Both block periodic, smart and manual reminders, including hidden-robot tray balloons. A paused reminder setting takes precedence. If focus and snooze overlap, both must expire; End focus resets the regular schedule and leaves a separate snooze intact. Natural expiration permits one catch-up reminder if due. No pending tasks = no reminder. Robot uses sleepy expression during suppression. Windows may suppress tray balloons independently.
- No AI. A 1-second scheduler, 250-ms vector animation timer (stopped when hidden), JSON persisted on changes/reminders. Actual memory and CPU usage not measured.

## Tests and verification
Run `Tests\RunTests.cmd` from Developer Command Prompt for VS 2022. This compiles the same MissionLogic.cs used by the application, with no WPF or test framework dependency. Tests cover scheduling thresholds, pause/focus/snooze, no pending tasks, recurrence, subtask reset, monthly anchors, duplicate prevention and legacy JSON migration. The test runner is supplied but not executed in the Linux authoring environment; Windows compilation and runtime behavior remain unverified.

Manual Windows smoke test:
- Start with a copy of V1.0 data, confirm tasks and settings survived. Create/edit/delete a test task, restart and confirm persistence.
- Create a due-in-10-min task; verify the smart message and click it. Close dashboard; click robot again. Check normal interval with smart off, automatic dismissal, drag, hide/show, tray and pause.
- Set focus/snooze for 1 minute, check reminders stay quiet even when a deadline crosses. Verify expiration and explicit pause. Complete all tasks, verify no messages.
- Add monthly recurring task on day 31, add subtasks and complete it. Confirm a single successor and reset checklist. Check category/status/search filters and edit cancellation.
- Check monitor scaling and Task Manager idle CPU/RAM on your machine.

## Known limits
Primary monitor only; no cloud sync, AI, sound, installer or packaged executable. App must remain running to remind; sleep/shutdown delays reminders until it runs again. No background catch-up flood. The source package requires Windows build and UI validation. V1.2 roadmap: richer robot personality and customization; V1.3: history/statistics and export; V1.4: offline rule-based quick entry.


---

## V1.0 — historical release notes

# NOVA 1.0 — Core Companion
Windows 10/11, C# WPF, .NET Framework 4.8. No network calls, NuGet package dependencies, AI, or external assets.

## Build and run
Open NOVA.csproj in Visual Studio 2022 (install .NET desktop development and .NET Framework 4.8 targeting pack if missing). Select Release and Build Solution, then run bin/Release/net48/NOVA.exe. Alternatively run Build.cmd from Developer Command Prompt for VS 2022. No administrator rights needed for ordinary use. Framework must already be installed on the target PC.

## Use
Click robot or reminder to open Mission Control. Drag robot to reposition on primary screen. Right-click robot or tray icon for controls. Close dashboard to leave robot running. Hide robot keeps the schedule active, with Windows tray notifications instead; pause disables both. Exit stops all reminders until restarted. Add tasks with optional due date, notes, priority. Select a task to edit, complete/reopen or delete. Settings control reminder cadence, bubble lifetime, always-on-top and startup. Snooze resets the next reminder to 10 minutes. Notifications summarize pending tasks by earliest due date, then priority. No reminder is displayed if dashboard is already open or no pending tasks exist. Default 30 minutes, 15-second bubble. No reminders while PC is off; a missed interval is processed once on resume/restart. Windows notification settings may suppress tray balloons.

## Data
%LOCALAPPDATA%/NOVA/tasks.json; atomic replacement and backup files. Back up this directory to retain tasks. Single instance per Windows session.

## Roadmap
1.0 core companion; 1.1 recurrence, subtasks, categories, smart deadlines; 1.2 skins and personality; 1.3 statistics and import/export; 1.4 rule-based natural language.

## Validation
Source-only delivery: Linux authoring environment has no Windows WPF runtime or C# compiler. Not compiled or executed. Verify on Windows before relying on reminders. Performance targets not measured. Primary screen only; overdue list row styling refreshes when dashboard is reopened or edited. No deadline-specific alarms yet, only periodic summaries. 

Manual acceptance checks: build Release; start once and attempt second launch; add task with no date and task with past due date; reject invalid time; edit title/date; complete/reopen; delete confirmation; set interval to 1 min and duration to 5 sec; confirm bubble appears without dashboard activation; click bubble and robot; snooze; pause and wait beyond interval; hide/unhide and check tray; drag and restart; close dashboard while robot remains active; exit and restart to verify persisted tasks; test startup toggle; confirm no pending tasks produces no reminders; check CPU/RAM in Task Manager and high DPI screen placement.


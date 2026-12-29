# NOVA V3.4.1 — Wizard Incantations

- Every three minutes during Wizard Season, NOVA displays a randomly selected spell and waves the wand. If busy, it waits until safe; no consecutive repeats or queued bursts. Dialogue Off disables spoken casts.
- Existing hat, wand, particle settings, seasonal dates and companion priorities are unchanged. See the Windows checklist for desktop acceptance.

# NOVA V3.4.0 — Wizard Season

- One classical wizard decoration (no new presets): curved felt hat, burgundy band, brass buckle and carved wooden wand. The hat is a fitted mesh in native 3D and shaded vector art in cached mode.
- Automatic: Dec 29 to the beginning of the existing Tết season (seven days before Tết), recurring with the supported calendar through 2045. The first interval is Dec 29, 2026–Jan 29, 2027 inclusive. Existing birthday priority, manual overrides and Classic/off remain.
- NOVA occasionally flicks and waves its wand, with golden sparks, an egg-tart summoning or a miscast. Task completion triggers a flourish; feeding, charging and wandering have passive, action-owned effects. Existing dialogue and battery/scheduling rules stay intact.
- NOVA Studio → Classic & seasonal → Wizard to preview manually; use Expression preview → Wand wave. Use Auto for the seasonal schedule. Seasonal particles and animation settings are respected.
- No extra runtime dependencies. See Version/WINDOWS_CHECKLIST.md for desktop acceptance.

# NOVA V3.3.3 — Compact Category Board

- One fixed pair of To-do / Completed Today column headings with overall counts; they stay aligned with the scrollable rows, including the scrollbar.
- Categories are full-width compact rows with a small color marker, item count, and quick-add button. No repeated section headers or nested tinted panels. Empty categories take minimal space. Completion stays in the same category.
- Filters, edit/complete/reopen, weekly overview, archive, and popup dismissal logic are retained. The board projection is regression-tested.
- Apply the incremental patch over 3.3.2 or the cumulative patch over 3.2.1. See the Windows checklist for manual visual acceptance.

---

# NOVA V3.3.2 — Category Workspace & Quiet Popup

- To-do List: one category card at a time, with separately bordered To do and Completed today panels inside each category.
- Upcoming tasks: use × to hide it for 30 minutes by default. Change the interval (1–1440 minutes) in Settings → General & Data → General. The dismissal survives restart. Regular reminders are unaffected; turning the mini widget off and back on clears dismissal. Changing the interval affects future dismissals.
- Settings → Tasks & Reminders → Categories now archives instead of moving items to Uncategorized. History → Archived categories shows original category names, unfinished and completed records (all dates), and templates. Restore a category to edit or reactivate its items. Pending archived items do not trigger reminders or count as active tasks; selected-week completed records stay in the overview/chart with an archived label.
- Items moved to Uncategorized in older versions cannot automatically recover their original category; their data is kept. Category archive/restore is undoable. Back up the data folder before upgrading.
- Use the incremental patch over 3.3.1, cumulative patch over 3.2.1, or full source. Windows acceptance remains manual.

---

# NOVA V3.3.1 — Modular Workspace Fix

- Two independent, side-by-side sections for To do and Completed today, each grouped by category. The completed section shows only categories with matching records.
- Overview cards, pending counts, weekly chart segments and legend follow the current category list, including custom categories. Renamed categories update automatically; deleted categories move their items into Uncategorized without losing history or item behavior. Pending counts are current, completed counts belong to the selected week.
- Each Upcoming tasks row has a completion checkbox, independent of opening the item. Issue completion asks for the solution. Recurring tasks, undo, timestamps and saving use the same task completion path as the dashboard.
- Apply the 3.3.1 changed-files patch over V3.3.0, or use the complete source. When upgrading directly from V3.2.1 use the cumulative patch or complete source. Back up the full NOVA data folder first.

---

# NOVA V3.3.0 — Simplified Workspace

Windows 10/11, .NET Framework 4.8. This update replaces the Kanban board with three English pages: **To-do List**, **Overview**, and **History**.

- To-do List: pending items on the left; completed today on the right, grouped by category. Learning and Reading require a date; Reading also requires an HTTP(S) link. Resolve Issues by recording the solution. Notes are saved directly into completed records.
- Overview: Monday–Sunday activity, stacked daily progress, six statistics and completed items. Previous weeks can be browsed. Pending counts are current.
- History: search all completed records, filter by category and date, reopen actionable items or edit notes. Daily and weekly rollovers never delete records. Ctrl+Z / Ctrl+Y undo and redo task/category changes while NOVA is running.
- Settings: five sections, with a shared NOVA Studio preview and controls for modular design, dock, classic skins, seasonal decorations and cosmetics. Behavior and Feeding & Search are grouped, with the encrypted private document settings retained.
- Companion: V3.2.1 daily randomized battery, 30-minute zero-to-full charging, activity drain, feeding animations, wandering and randomized sayings retained. Dialogue frequency is adjustable. Optional focus tools, backup/export, activity log, and templates are under General & Data.

## Upgrade and build

Exit NOVA and copy the entire `%LOCALAPPDATA%\NOVA` folder somewhere safe. The first launch creates a pre-upgrade task-state snapshot and migrates the old workflow without deleting items, including completed/archived records and existing categories. The old boards remain stored as metadata; In progress becomes pending. Existing custom robot/dock files are preserved.

Apply the V3.3.0 changed-files patch over V3.2.1, or use the full source. Run `BuildPortable.cmd` or the GitHub Windows workflow. Only use the exact 3.3.0 artifact from a successful build and test run. Complete the focused manual checks in Version/WINDOWS_CHECKLIST.md before publishing `v3.3.0`.

Historical release notes follow.

---

# NOVA V3.2.1 — Living Companion

- New English/Vietnamese dialogue pools for idle, wandering, rushing home, low battery, returning to dock, full charge, feeding, task completion, all tasks complete, long computer-use sessions, double-tap, repeated taps and hover. Each event starts with its signature line and then picks a different random phrase; per-event and shared cooldowns prevent chatter spam.
- Hover signature: You should go back to working. I need EBT 2.0. Feeding still chews and swallows before launch; fast consecutive feeds suppress only the optional dialogue, never the action.
- New local day: virtual battery starts at a random 45–90%. Battery and same-day charging session are stored locally; restarting on the same date does not reroll. No activity drain or charging while NOVA is hidden, in standby, or closed. A new day is applied at launch or when NOVA is next visible.
- Charging at 100/30 percentage points per minute (0 to 100% in 30 minutes of actual charging time). At home, automatic charging starts at 20% or below; at 10% or below, NOVA returns home, then charges to 100%. Charge now requests charging at any level; Leave dock pauses automatic charging as before. Activity reduces the battery: idle 0.1%/min, away 0.2%/min, tracked work 0.25%/min, wandering 1%/min, accepted feed 0.5%, touch reaction 0.2%, completion celebration 0.3%. The battery never blocks tasks or feeding.
- Occasional idle chatter after 8–12 minutes when idle and no computer input for at least two minutes. Long-work nudge after 60 minutes of continued computer use; five minutes without input or a scheduled break resets it. No keystrokes or content are recorded. Quiet mode, reminders, feeding and other higher-priority interactions suppress optional chatter. Existing charging progress messages and dock visibility settings are preserved.
- Windows 10/11, .NET Framework 4.8; no new dependencies or timers. Back up %LOCALAPPDATA%\NOVA before updating. Apply the V3.2.1 patch over V3.2.0, build/test, and only then publish v3.2.1. Historical release notes follow.

---

# NOVA V3.2 — Companion Evolution (3.2.0)

Release preparation: the stable version is promoted from Beta 5 without changing application behavior or renderer code. Publish only after completing the release-candidate Windows acceptance checks. Earlier preview notes below are historical.

- Universal Feeding: drag selected text for search or configured document lookup, Shift+Drop choice, consent for web search, animated chewing and the egg-tart message.
- Companion housing: four differentiated docks, cosmetic battery, automatic charging, charging-only default for new settings, shared home position and coordinated behavior.
- Advanced Workshop: five shells, seven simulated materials, nine built-in presets, appearance customization and preview. Capsule/Home are stylized 2.5D scenes; Christmas hat has a hanging tip.
- Existing task management and local settings retained. Document server configuration is private, per-user encrypted storage; no endpoints are shipped. Search sends the selected text to the chosen provider after consent; do not feed confidential text to public search.

Windows 10/11 with .NET Framework 4.8; extract the portable ZIP into a writable folder. Exit NOVA and back up `%LOCALAPPDATA%\NOVA` before upgrading. Existing custom profiles and explicitly saved housing visibility remain unchanged; reselect a built-in preset for the Beta 5 redesign.

The GitHub workflow builds and tests the final version separately. From `main`, use Actions > Build and release NOVA > Run workflow with `publish` checked only after testing the exact final artifact. Expected tag `v3.2.0` and portable archive `NOVA-3.2.0-Windows.zip`. See `Version/WINDOWS_CHECKLIST.md` and `Version/VERIFICATION.md` for the release gate.

---

## V3.2 Beta 5 — Habitat & preset refinement (3.2.0-beta.5)

- Capsule and Home use layered perspective artwork, curved chamber surfaces, bevels, lighting, recessed walls, and dimensional furnishings. Existing landing geometry and separate dock window retained. These are stylized 2.5D scenes, not full 3D rooms.
- Redesigned Cyberpunk, Golden, Arctic, Inferno, Emerald and Stealth built-in recipes; Original, Galaxy and Sakura unchanged. Existing saved appearances and custom presets are not overwritten; reselect a built-in preset to apply its new recipe.
- Christmas hat now has a curved hanging tip and lowered pom-pom in native 3D and cached rendering; shape-aware hat placement. Other seasonal designs and feeding/charging logic unchanged.
- Windows build and visual verification pending.

---

# NOVA V3.2 Beta 4 — Visual Overhaul (3.2.0-beta.4)

- Independent dock artwork: low ceramic ring, angular industrial station, tall open-front laboratory chamber, warm open-front miniature habitat. Different landing offsets and shared combined bounds; dock stays behind the robot when shown or moved. Open-front chambers intentionally avoid a glass overlay over the drop target.
- Stronger native 3D and cached vector shell silhouettes, segmented/pixel/slit/round/anime eye designs, side modules, material texture and lighting treatments, and nine structurally differentiated built-in presets. Glass/chrome are simulated. Existing saved appearance profiles and original non-workshop skins remain compatible.
- Larger combined live preview in Workshop and Housing Settings, clickable static comparison thumbnails, zoom, expression and housing-style preview; preview-only choices do not alter saved housing. Rotation is native-3D only.
- Existing feeding, battery scheduling, reminder priorities, private document settings and charging-only default preserved. No new runtime dependencies or background timers.
- Windows compilation and actual rendering/input tests pending. See Version/WINDOWS_CHECKLIST.md.

---

# NOVA V3.2 Beta 3 — Feeding and bubble polish (3.2.0-beta.3)

- Defer nonurgent startup greeting/briefing during feeding and add in-memory feed event counters to Companion status; task/focus reminders retain priority.
- Keep the external text drag target fixed until drop or leave; use window-level preview events, reset pending touch gestures and give feeding exclusive ownership. No move-only drops accepted (copy semantics protect the source text).
- Display `Egg tarts are more delicious than this...` during the existing eating sequence, before a document launch, web search or selection.
- Measure and center short speech bubbles; display only one notice at a time. Task/reminder panels retain their separate layout.
- Show a four-second charging progress notice after ten eligible seconds, then approximately every two minutes while charging; suppress during feeding, reminders, focus, quiet hours and menus.
- New housing configurations default to Charging only. Existing explicitly saved visibility values are preserved; select Charging only in Housing Settings if needed.
- Windows build, real OLE drag/drop and visual checks pending. No new dependencies or timers.

---

# NOVA V3.2 Beta 2 — Companion stabilization (3.2.0-beta.2)

Preview only: use `alpha/nova-3.2`. Includes both Beta 1 build repairs.

- Shared home footprint keeps the dock and robot centered at either screen edge; home coordinates are still normalized to the monitor, with the combined width and height used for placement, saving, snapping, and resizing. Vertical spacing uses the existing padded robot render and dock rim. Native and cached visual spacing still requires Windows validation.
- One behavior-priority resolver coordinates reminders, feeding, choice, browser launch, feedback, manual actions, return, charging, wandering and idle. Feeding stops wandering without teleporting the drop target. Returning waits for feeding, choice and feedback to finish. Charging resumes when eligible. A reminder cancels an unfinished feed rather than launching unexpectedly after dismissal. Existing completed launches are not repeated. AP/EU/AM remains manual fallback.
- Battery is cosmetic. Charging pauses during active feeding, choice, feedback, and direct interaction; stationary hover or a focus timer need not prevent battery recovery. A low battery cannot prevent feeding. Automatic wandering waits during charging; Leave Dock allows a scheduled excursion. No extra timer or runtime.
- Tray > Companion status (debug) shows phase, energy, return request, current and home coordinates and renderer, without document text or URLs.
- Windows build, C# console tests, visual alignment, focus/drag/drop and real browser testing are pending. No claim of a completed Windows build. Back up `%LOCALAPPDATA%\NOVA` before testing.

---

# NOVA V3.2 Beta 1 — Companion Evolution (3.2.0-beta.1)

**Preview only.** Apply the cumulative patch to your Alpha 1 branch. A separate patch from V3.1.5 includes Alpha 1 as well. Do not merge to main or publish as stable until the Windows checklist passes.

- Feeding: existing Alpha 1 rules, Shift+Drop choice, search consent, AP/EU/AM private settings and 1.2-second animation preserved.
- Housing: Settings / tray / Shift+right-click > Housing settings. Enabled by default; 100% starting cosmetic battery; visible default standard dock. Drag dock or robot to change saved home, right-click dock or use tray for Charge now / Leave dock. Leave dock wakes and allows existing idle scheduler for 60 seconds; it does not force a new excursion. Low energy holds automatic wandering until fully charged. Charge from 20% to 100% nominally 40 minutes uninterrupted. Battery off freezes level; no charge/depletion while application closed or hidden. Reminders and feeding retain priority. Four compact stylized dock designs; custom colors, opacity, lighting, decorations, sync and import/export.
- Advanced robot workshop: Settings / tray / classic robot menu. Opt-in modular appearance; legacy appearance remains by default. Choose shell shape, simulated material, visor, eyes/mouth, ears, antenna, accessory, independent shell/eye/accent colors, ring/particles, glow, size, ambient FPS cap and quality. Native 3D uses shared mesh/face rendering; cached mode uses vector custom shell. Preview with expression and rotation. Nine presets, custom profile management and JSON import/export. Save applies immediately; Cancel leaves active settings unchanged. Disable workshop to restore legacy skins. Seasonal headwear has priority.
- Cosmetic settings under `%LOCALAPPDATA%\NOVA`: housing-settings.json, companion-state.json, appearance.json, Presets/. They are separate from task backups and DPAPI document configuration. Import/export only cosmetic properties. Back up local folder before preview testing. No new runtime dependencies or timers.
- Windows compilation and UI/performance tests are **pending**. See Version/WINDOWS_CHECKLIST.md and Version/VERIFICATION.md. This Beta is not a certified stable release. Motion-trail customization, separate per-part lighting controls and fully transparent physical materials are not implemented.

---

# NOVA V3.2 Alpha 4 — Advanced Housing & Integration

Expose Standard, Cyberpunk, Capsule and Home stylized dock designs, color/lighting/decorations, workshop-accent sync, housing preview and safe JSON import/export. Add shared home anchoring, charging pose and wake behavior, stop nonessential wandering during low-energy return, pause charging during reminders, feeding and direct interaction. Cosmetic housing is a compact desktop dock, not a full 3D room; normal app behavior remains independent of energy. Windows checks pending.

Preview build only; use `alpha/nova-3.2`, not main. Windows compilation and UI testing pending.

---

# NOVA V3.2 Alpha 3 — Advanced Robot Workshop

Add opt-in modular appearance, shared expression drawing, native mesh shapes and cached vector fallback, shell/material/visor/eyes/mouth/ears/antenna/accessory colors, effects, adjustable size and ambient frame cap. Add live preview, nine presets and validated local preset save/load/rename/duplicate/delete/import/export. Legacy settings and seasonal accessories remain available. Material effects are simulated, not physical transparency or ray-traced reflections. Windows rendering and compatibility tests pending.

Preview build only; use `alpha/nova-3.2`, not main. Windows compilation and UI testing pending.

---

# NOVA V3.2 Alpha 2 — Housing & Charging Core

Add a separate, draggable standard dock, visibility/size/opacity settings, a virtual battery, low-energy return and charging, sleep pose and wake-on-interaction. The dock follows the persisted home anchor, independent of wandering; battery is cosmetic only. Use existing timers; local settings separate from task and document data. Leave dock wakes NOVA and allows the existing wandering scheduler; no forced trip. Windows testing pending.

Preview build only; use `alpha/nova-3.2`, not main. Windows compilation and UI testing pending.

---

# NOVA V3.2 Alpha 1 — Universal Feeding Engine

Preview based on V3.1.5. Feed selected text to NOVA: a 2–4 ASCII alphanumeric prefix, one hyphen and an alphanumeric suffix containing a digit opens a document. Letter-only suffixes ask Text / Document. Other text searches the selected provider. Shift + Drop forces the choice for any accepted input. Document mode still validates safe identifiers (up to 128 characters). General text is limited to 500 UTF-16 units; whitespace is trimmed. Empty or unsafe input is ignored. Files are not accepted. Feeding finishes the existing eat/chew/swallow sequence before opening or asking. Escape, outside click, a new accepted drag, reminder, hide, click-through, monitor change or session suspension cancel a pending choice; no automatic choice or timeout. Duplicate drops during eating are blocked. Feeding while actively wandering remains unavailable until NOVA returns (existing behavior).

Tray, Settings, or classic robot menu > Feeding Settings. Enable/disable feeding, automatic document recognition, web search and Shift override independently. Turning off automatic recognition asks instead of silently searching document-like IDs. Google/Bing/DuckDuckGo or trusted custom HTTPS template with one `{Query}` in the query string. First search asks for persistent consent; changing providers/templates or disabling search resets consent. Web search sends text externally; disable it for confidential work. No feeding history, no saved query or automatic fallback from documents to web. No URLs embedded for private document lookup: existing DPAPI settings and AP/EU/AM manual fallback are unchanged. Feeding preferences are stored separately in `feeding-settings.json` (local, not encrypted; do not place secrets in a custom search template). Neither dropped text nor document URLs are included. No new timer or runtime package.

Test on `alpha/nova-3.2`, not main. Apply patch to V3.1.5 at repository root; build with Actions or VS 2022 Developer Command Prompt `BuildPortable.cmd`. Download artifact `nova-windows`, extract `NOVA-3.2.0-alpha.1-Windows.zip` separately. Exit other NOVA instances and back up `%LOCALAPPDATA%\NOVA` first. Preview cannot publish via existing workflow. Housing and Workshop are excluded until later alphas. Windows build and UI verification still required.

---

# NOVA V3.1.5 — Private Document Drop Settings

Open Settings > Document Drop Settings, tray > Document Drop Settings, or Shift+right-click NOVA > Document Drop Settings. Enter up to three HTTP(S) URL templates ending in `/{DocumentNumber}`; priority is top-to-bottom (AP, EU, AM suggested). Enable the feature and Save. URLs are masked by default; use Show server URLs to view/edit, or Import TXT to load a privately shared template list. Import does not save until Save is pressed. A fresh installation has no default endpoints and document drop is disabled. Existing valid `document-servers.txt` is imported automatically on first load when no encrypted settings exist. Once saved, the local encrypted settings take precedence; the old TXT remains for rollback and can be deleted after testing. No file editing needed thereafter.

Storage: `%LOCALAPPDATA%\NOVA\document-settings.dat`, Windows DPAPI CurrentUser protection, separate from task backups and exports. No company URLs in the public source or build. Do not commit either local settings file or distribute it. Encrypted data is tied to the Windows user/profile and may not be portable. The current user or software running as that user can decrypt; URLs can still be seen in settings, browser history and network traffic. HTTP is unencrypted. Only configure trusted authorized endpoints. Corrupt/unreadable encrypted settings disable document drop; explicitly re-enter or import and save to repair. Changes apply immediately and clear pending fallback. No network probe, no additional timers. Existing 1.2-second eating animation and AP/EU/AM manual fallback remain unchanged.

---

# NOVA V3.1.4 — Document eating animation

Drop a valid document number onto NOVA: mouth opens while hovering, then eat (0.30 s), chew (0.50 s), swallow and smile (0.40 s). Browser launch is deferred until the sequence finishes (about 1.2 s, longer if the UI stalls). The confirmation bubble says Opening document · AP/EU/AM, according to the configured host; other hostnames use a numbered server label. Explicit next-server actions launch immediately, in local file order. New drops are blocked during the sequence; hiding, session suspension, click-through or exit cancels a pending launch. No server checks or new runtime dependencies; existing private configuration is unchanged. Both renderer modes share the mouth and expression state. Animation settings still control idle animation, not the explicit eat sequence. Existing reminders/update/work moods retain priority.

---

# NOVA V3.1.3 — Direct document navigation

Replaces the V3.1.2 HTTP probe with direct browser navigation. Drop one document identifier on NOVA: mouth/swallow animation stays; first configured server opens immediately via Windows default browser. If that page fails, select **Open next document server** in the system tray or Shift+right-click classic menu. The next configured server opens only on explicit selection; no wrap or automatic status detection. A new drop resets the sequence. Existing local `document-servers.txt` order is retained (AP, EU, AM for the supplied configuration). No credentials, cookies, or document response data are accessed by NOVA. The identifier and candidate URLs are kept in memory until a new drop, configuration reload or exit; not written to NOVA data. Existing browser history/network logging still applies. Browser launch is not document validation. Keep the configuration private. Historical notes below are superseded for document lookup.

---

# NOVA V3.1.2 — Document Drop

**Current version: 3.1.2.** Based on V3.1.1, with all existing features retained.

- Drag a single document identifier (letters, digits, hyphen, underscore, dot; surrounding whitespace trimmed) over NOVA: its mouth opens smoothly. Leaving or cancelling closes the mouth. Dropping triggers a short swallowing motion, a checking bubble and one document lookup. Both cached and native 3D share the face drawing.
- The optional feature is disabled until local server templates are configured. Put `document-servers.txt` in `%LOCALAPPDATA%\NOVA`, one HTTP(S) URL ending in `/{DocumentNumber}` per line (up to three; comments beginning with `#` allowed). Use **Document drop setup / reload** in the system tray or Shift+right-click classic menu to reload. Restart is also supported. The server file must not be included in a public repository or release. Delete it and reload to disable.
- On an explicit valid drop, NOVA checks servers in file order with asynchronous HTTP GET, five-second deadline per candidate, no automatic redirects or Windows credentials, and a short binary prefix check. HTTP 200 alone is not accepted. Recognizable PDF, RTF, JPEG/PNG/TIFF, and Office files with matching signature and media/filename hints qualify. This is identification, not full document integrity verification. The first qualifying URL opens once in the Windows default browser; if none qualify, no browser is opened. Browser authentication or downloads may still behave differently from the probe. No document number is saved to NOVA task data or logs; the servers and browser may log requests. HTTP is unencrypted; use only an authorized network and non-sensitive identifiers.
- Extra drops are rejected while a lookup is active. Wandering and touch reactions pause during an accepted drag/lookup. Hiding, click-through, locking or closing cancels the pending lookup. Task reminders retain their bubble priority. No new periodic timers or dependencies.
- Apply patch to a clean V3.1.1 repository, build/test via GitHub Actions. Configure private server list separately on the target PC before testing. Do not publish until Windows tests pass.

---

# NOVA V3.1.1 — Companion Menu + Focus UI Fix

**Current version: 3.1.1.** Based on V3.1 plus the CS0136 test correction. The following changes supersede older historical descriptions below.

- Right-click the real NOVA robot to show eight smaller action buttons, with no background panel or center replacement. Full circle when it fits, inward semicircle near edges and two concentric arcs at corners; native menu fallback for small work areas. Shift+right-click or Appearance > Full menu gives the original menu. Escape, deactivation or clicking the robot closes the radial menu. The live robot is not hidden or copied.
- Focus: compact theme-explicit timer, 25:00 when ready by default, focus / manual task timer / short and long breaks, pause, resume, stop or skip break, optional linked task, 15/5, 25/5, 50/10, 90/15 and custom settings. Preset durations and task selection persist. Daily focus time and completed-session counters start collecting from this upgrade; lifetime totals are retained. Prior versions did not record daily history, so it cannot be reconstructed. Breaks remain manually started.
- Christmas automatic decorations and seasonal greeting: **December 1–26 inclusive**. Manual mode and birthday priority unchanged. Tết and Halloween unchanged.
- Existing weekday reminders, wandering, touch, seasonal rendering and updater retained. No new timer, dependency or asset.

Apply the V3.1.1 changed-files patch to the repository root containing V3.1 (including the test build fix), review, commit and push on your test branch. Download `NOVA-3.1.1-Windows.zip` from the successful `nova-windows` artifact. Back up `%LOCALAPPDATA%\NOVA`, exit the previous instance, test separately, and only then merge into main and manually publish. Source checks and independent geometry model were run, not Windows WPF or C# tests.

# NOVA V3.1 — Living Companion (3.1.0)

Source release candidate with final stable version metadata. Includes Alpha 1 Hotfix 1, Alpha 2, Alpha 3, daily startup greetings, adaptive quick-action menu, and weekday reminders. Windows build and manual acceptance are required before publishing. No executable is included here.

- Right-click robot: animated eight-action radial menu; center More opens original full menu. Corner-adaptive fan, clamped full circle elsewhere, classic fallback on small screens. Escape, outside click, hide/standby, or action close it. Disable radial menu in Companion behavior. The Today shortcut opens today's view of the selected board. Reminders, appearance and wandering open submenus. The tray retains the classic menu.
- Companion behavior: enable/disable greeting, optional nickname and daily summary; preview greeting without consuming it. First eligible startup per local calendar day; defer to due reminders, quiet hours, focus, update, menu, lock, fullscreen or open dashboard. A delivered summary replaces the scheduled daily briefing for that day, to avoid duplicates. Existing briefing already shown suppresses the greeting summary. Greetings are enabled by default; Windows startup still requires the existing Start with Windows option.
- Add/Edit task > More options > Set individual reminder > Reminder repeat: Once, Mon / Wed / Fri, Tue / Thu. Set start date and time; no due date needed. Runs independently while task remains unfinished, at most once per selected date. If suppressed, delivery can be late on the same day; missed calendar days are skipped. Existing general/smart reminders remain independent and may still appear on other days. Completing the task stops its alarms. A separately recurring task creates a successor, which inherits the weekday reminder without replaying delivered dates. Changing a deadline does not shift a weekday reminder.
- More options > Repeat: the same two weekday patterns are also available for recurring tasks. Select a matching due date and time. Every N is disabled for these weekly patterns. Completion creates the next selected weekday after both the old deadline and completion time, skipping missed dates, as before. Existing Daily/Weekly/Monthly patterns retain interval behavior.

## Build and test before publication

Use the cumulative changed-files patch from Alpha 1 Hotfix 1 if skipping Alpha 2/3; standard patch if on Alpha 3. Keep `.git`, review changes and work on `alpha/nova-3.1`. Push, download `nova-windows` artifact, extract `NOVA-3.1.0-Windows.zip` to a separate writable folder. Exit running NOVA and back up `%LOCALAPPDATA%\NOVA` first. All builds share that data path and mutex. Run Windows checklist, including untested Alpha 2/3 features. Only after approval merge to `main` (fast-forward when possible), then manually run Build and release NOVA with publish enabled. Alpha branch never publishes even with stable version metadata. Existing public stable v3.0.4 stays unchanged until publication. No new timers, runtime dependencies or external data service.

---

## Historical milestones

# NOVA V3.1 Alpha 3 — Seasonal Companion

Experimental `3.1.0-alpha.3`, based on Alpha 2 (not yet Windows-tested by user). Right-click NOVA or its tray icon > Seasonal appearance. Automatic (default), Classic/off, Christmas, Tết, Halloween and Birthday; choose Subtle or Festive, optional particles during happy reactions, optional recurring birthday month/day. Preview any decoration with either renderer without saving; save to apply, cancel to discard. The original skin, pet unlocks and saved accessory remain intact. Seasonal headwear temporarily replaces the regular accessory; focus headphones remain. Classic restores the selected accessory. Native 3D uses retained geometry; cached 3D uses vector artwork. The shared particle layer is bounded and uses the existing animation cadence. Static preview shows decorations, not live particles.

Automatic dates use the PC's local civil date, Tết date table for Vietnam (UTC+7) 2025–2045, ±7 days; Christmas Dec 15–26; Halloween Oct 25–31; optional birthday takes precedence. Feb 29 birthdays use Feb 28 in non-leap years. Outside the table no automatic Tết; manual selection remains available. This is an offline decoration schedule, not an official holiday leave calendar. Source: https://amlichvn.net/en/festivals/tet-nguyen-dan/ . No network calls or birth year required. Seasonal greeting redesign and radial quick-action menu remain deferred to Beta.

## GitHub preview build
Use `alpha/nova-3.1`. The standard Alpha 3 patch is relative to Alpha 2; the cumulative patch is relative to Alpha 1 Hotfix 1. Use one, not both. Build and download `nova-windows` artifact, then extract `NOVA-3.1.0-alpha.3-Windows.zip` to a separate folder. Exit other NOVA instances and back up `%LOCALAPPDATA%\NOVA` first. Alpha 2 interactions must still be manually tested along with this release. Do not publish as stable. No live Windows UI or C# compilation was performed here.

---

## Previous milestone (historical)

# NOVA V3.1 Alpha 2 — Interactive Personality

Experimental `3.1.0-alpha.2`, based on Alpha 1 Hotfix 1. This build adds a direction-aware startled-to-rush-to-brake-to-relieved animation when Windows keyboard/mouse input interrupts an excursion. Existing Back to work! / Quay lại làm việc! bubble stays through the rush and for 2.5 seconds afterward. The rush accelerates and slows near home, with a bounded speed floor to guarantee exact arrival. Both cached and native 3D use the same lightweight composited pose and trails. Manual drag and higher-priority actions still cancel wandering.

Customize robot > Interactive touch enables gesture reactions (default ON). Single left-click toggles dashboard after the Windows double-click interval; double-click plays a happy expression without toggling; a third rapid nearby click plays an annoyed expression; deliberate 2-second hover gives one petting reaction per uninterrupted eligible hover. Right-click still opens the old menu, drag repositions home. Disabling Interactive touch, disabling animation or using Minimal restores immediate single-click behavior. Hover reaction remains separately configurable. Reactions do not award pet happiness or affect task history. Reminder, update, work/focus and hidden/standby states take priority. Touch bubbles are transient and independent of task notifications. English/Vietnamese phrases supported. New expressions are available in Customize robot's expression preview.

Alpha 1 Hotfix 1 remains: choose Test (10 seconds) for 5 seconds idle and 10 seconds between completed excursions; tray > Wandering status (debug) shows trip counts and blocking reasons. Normal schedules and route avoidance unchanged. Stationary hover does not block repeat wandering. No new timer, hook, dependency or robot model. Actual animation and CPU/GPU use require Windows testing.

## GitHub test build

Use your existing `alpha/nova-3.1` branch. Extract the Alpha 2 patch over Alpha 1 Hotfix 1 at the repository root, review changes, commit and push. Download the `nova-windows` artifact, extract `NOVA-3.1.0-alpha.2-Windows.zip` to a separate folder and run after exiting other NOVA instances. Back up `%LOCALAPPDATA%\NOVA` first; all versions share the existing data and mutex. Do not publish as stable. The preview workflow is unchanged; stable updater policy remains. Local build output: `dist\NOVA-3.1.0-alpha.2\NOVA.exe` after `BuildPortable.cmd` passes. Windows compilation and rendering are not certified here. See Version/WINDOWS_CHECKLIST.md.

Seasonal decorations, daily greeting overhaul and radial menu are intentionally deferred to subsequent milestones.

---

# NOVA V3.0.4 — Unified Window Chrome (source release candidate)

This patch extends the shared theme-matched caption to Add/Edit Task, Settings, all dashboard-owned forms, Productivity, Focus and timer settings, plus application-owned OK and Yes/No messages (including the GitHub update confirmation). The robot stays frameless. The operating system file/folder dialogs and emergency startup/recovery or standalone updater failures retain their native appearance. No task schema, renderer, scheduler or release workflow changes. The CS0136 test fix from the GitHub build is included.

## Updating the existing GitHub repository

Use the changed-files ZIP (or selectively copy source files from the full package) into the existing working tree, keeping `.git` intact. Inspect `git status` and `git diff`, especially if you made additional changes after the 3.0.3 version bump. Commit only the intended changes, push to main, download and manually test the new build artifact, then use Actions > Build and release NOVA > Run workflow > main > publish. The workflow publishes `v3.0.4` only after build/tests pass. The local update repository is configured as `sharkherocamap-del/Nova`; CI continues to set it automatically. See Version/GITHUB_SETUP.md for the existing workflow.

The native caption and modal interactions require real Windows testing; see Version/WINDOWS_CHECKLIST.md. No compiled executable is included in this source package.

# NOVA V3.0.2 — GitHub Updates (source RC)

See [GitHub setup guide](Version/GITHUB_SETUP.md) for repository setup, automatic builds and releases. GitHub-built packages embed the repository name automatically. Local builds use `UpdateRepository.txt`. Updates replace only NOVA.exe; the existing portable config remains unchanged. No account credentials or task data are sent.

# NOVA V3.0.1 — Compact Neon UI (RC2)

Windows 10/11, Visual Studio 2022, WPF, C# 7.3, .NET Framework 4.8. Offline operation; no third-party runtime, AI, browser engine or SAPI speech. Pre-rendered 3D shell images are embedded as WPF resources. The desktop companion now supports native WPF Viewport3D with cached artwork as a fallback.

## Build and upgrade
1. Exit older NOVA from its tray and back up `%LOCALAPPDATA%\NOVA` to a separate folder.
2. Extract this package. Install the Visual Studio .NET desktop development workload and .NET Framework 4.8 targeting pack if not already present (IT approval may be needed). No Developer Mode is needed.
3. From Developer Command Prompt for VS 2022, run `BuildPortable.cmd`. It builds Release, runs `Tests\RunTests.cmd`, and stages `dist\NOVA-3.0.4\NOVA.exe` only after a successful rebuild, console tests and packaging. The previous canonical folder is retained as `dist\NOVA-3.0.4.previous` (replacing the older previous folder). Build/test logs are in `dist` and the successful portable folder. `BUILD-VERIFIED.txt` is written only after success and removed before a rebuild. Failed staging is not a release; check the exit code and marker.
4. Alternatively build `NOVA.csproj` in Release and launch `bin\Release\net48\NOVA.exe`. The resulting executable is not bundled here. Runtime requires .NET Framework 4.8.
5. Existing data stays in `%LOCALAPPDATA%\NOVA\tasks.json`. A one-time byte copy `before-v3.0.4.json` is attempted. V2.2 re-enables smart scheduling, pet animations and the work countdown when migrating an older schema; all seven selected optional modules are enabled. Existing tasks, recurrence configuration, timestamps, cosmetic credits and older dependency IDs are retained. The latter never block work. Do not open upgraded data with earlier versions; unknown fields may be dropped.

## V3.0.1 — Compact Neon UI
- Dashboard and Productivity use a matching 30-DIP client caption instead of the native light title bar. Native resize hit testing, drag/double-click caption, maximize/restore and close remain available; main dashboard can also minimize. Other dialogs keep their normal system title bars.
- Productivity tabs and noneditable dropdowns use compiled WPF theme templates with explicit selected/unselected foreground/background pairs. Slim vertical and horizontal scrollbars follow the theme. Windows calendar/date controls and system message boxes still use native styling.
- Main board layout: smaller title, three compact count tiles, combined workspace/search/filter row (wraps when narrow), compact lane headers and cards. Counts follow the current view and filters. In dark mode, To do uses the chosen accent, In progress uses lavender and Done uses mint; custom columns use amber. No board or task completion percentage bars. Subtasks still show counts, not percentages.
- Cards show one line of title, metadata and an optional note preview alongside compact action buttons. Hover for full text; click the title to edit; drag the grip to move. ▶ starts, ↶ returns/reopens, ✓ completes and ⋯ opens all task actions. Long content is intentionally ellipsized; full data is retained. There is no fixed visible-card count guarantee: DPI, available height and wrapping determine the number.
- Clicking the robot opens/restores the board; clicking again hides it (retains filter and scroll state where no refresh is needed). Dragging does not toggle. A modal dialog must be dismissed before toggling; tray Open, reminder buttons and task links remain open-only. Click-through must be disabled for robot interaction. No changes to task schema or rendering engine.
- No new dependencies or timers. Windows compilation and visual acceptance of the new XAML/chrome remain unverified here; see Version/WINDOWS_CHECKLIST.md.

## Final Companion (V3.0 RC1)
- Feature freeze: retain V2.7 neon dark/light palette, board-first task workflow, all existing enabled modules, both robot renderers and all eight cached textures. Quick Add, task dependency enforcement and speech remain inactive.
- Recovery checks the ordinary three files first, then valid dated daily backups newest-first. A damaged primary remains archived before replacement. Retention only deletes files with valid dated daily-backup names. Same-day backup is revalidated at first scheduled check after launch or restore. Back up manually before any recovery or upgrade.
- Reminder presentation distinguishes a live reminder from a mini widget or a stale expiry. Automatic alerts wait while another bubble is active, including an until-dismissed reminder (manual Remind now can replace it). Dismissal, suppression, fullscreen, session lock and schedule reset clear stale notification holds. If a panel cannot fit, use a tray notification. Acknowledge task reminders and briefings after attempting presentation, not before; this is not a guarantee that Windows delivers a tray toast. Simultaneous personal alerts remain pending individually: only the named task alarm is acknowledged. Other due alarms are presented after the active message clears. Tray-only alerts have a five-second minimum separation.
- Backward wall-clock corrections greater than two seconds while running rebase regular/smart cadence and transient notices. Explicit dates, delivered individual reminders and saved focus/snooze deadlines are not changed. Offline startup with a manually changed clock is not covered by that runtime detection.
- Rebuild the application and console tests, retire a previous portable folder, copy to a staging directory, publish the canonical folder only after successful packaging. No executable included in this source archive. Build requires installed VS/targeting pack; runtime remains offline.
- `Tools\Measure-Nova.ps1` samples an existing NOVA process, records local CPU percentage (normalized to all logical CPUs), working set/private memory, handles and threads. Run separately for equivalent idle/active/cached/live conditions; it measures neither GPU nor actual rendering FPS. It does not read task data. See `Version\WINDOWS_CHECKLIST.md` for the validation matrix.
- Windows compilation, console-test execution, UI checks and CPU/RAM measurements remain outstanding. This is RC1, not a verified production-stable release.

## Neon Optimization (V2.7, historical)
- Dark theme uses a deep navy canvas and neon Ocean cyan, Lavender violet, Mint green, Rose pink, Amber gold and Slate ice blue. Primary buttons and selected table rows use dark text on neon fills. Status colors are vivid mint, amber and pink-red; column titles/outlines, progress, charts, hover/focus and desktop panels use the brighter palette. Light-theme colors and saved accent names are unchanged. Settings swatches preview the selected theme before saving. Native calendar/date-picker surfaces and OS dialogs still use Windows templates.
- Kanban groups visible tasks once by lane and reuses cards whose visible fields and task object are unchanged. Unchanged lanes are not detached; only modified cards are created on ordinary edits, status changes and filter refreshes. Full layout/board/theme changes and some editor operations still rebuild the board. No unbounded card cache: it retains only currently visible lane cards. Deadline transitions, midnight and backward clock changes trigger refresh without counting overdue tasks on every status tick. All existing sorting and filtering semantics are retained.
- The mini widget keeps at most 12 selected records in a bounded list, instead of sorting and allocating every pending task each second. It still scans all boards and preserves pin/deadline/ID ordering and total pending count. The scheduler remains one second; reminder timing and suppression logic are unchanged.
- Live robot updates target 12 Hz (Calm) or 20 Hz (Playful) while active, falling to 4 or 8 Hz respectively after configured idle dimming; suppressed animation checks use 2 Hz. Cached rendering rates remain 4/8 Hz (2 Hz when suppressed or Minimal); hidden animation remains stopped. Reuse the same cursor sample and avoid redundant parent visual invalidation when the live scene is already active. No new timers or dependencies. Actual CPU/RAM/GPU improvements are not measured.
- Manual/daily JSON exports respect the existing 32 MB recovery read limit. When scheduled backup runs and a same-day backup already exists, validate it before accepting it; preserve unreadable copies with an `.invalid-<id>` suffix before replacement. Invalid recovery copies are not subject to ordinary 14-day retention. Atomic save and recovery behavior retained. Upgrade snapshot named `before-v2.7.json`.
- Existing workspace, modular functions, robot models, task records and fallback textures retained. Quick Add, dependencies and speech remain inactive. No full UI virtualization; very large boards can still be expensive. Windows build and runtime validation required.

## Visual Overhaul (V2.6, historical)
- Settings > Dark theme and Accent color: Ocean (default), Lavender, Mint, Rose, Amber or Slate. Save to apply. Preferences persist in the existing JSON backup; missing or invalid accent values use Ocean.
- Shared rounded button, input and progress-bar templates for dashboard and dialogs, consistent typography, themed tables and selection states. Native dropdowns, date pickers, calendar and OS dialogs retain their Windows templates; the calendar date grid intentionally stays light for contrast.
- Kanban highlights the active Board/Today/Archive view, lane counts, hover outlines, priority chips and checklist progress. Header shows completed / total on the selected board (including archived records, independent of filters); it animates briefly when the count changes. No extra timers.
- Insights shows four KPI tiles and a graphical seven-day completion trend; calendar and focus windows have improved card layouts. Existing task statistics and work session calculations are unchanged.
- No task, robot, reminder, or workspace engine changes, apart from adding the accent preference and one-time upgrade snapshot name. This is not a compiled or runtime-tested build.

## Task Workspace (V2.5)
- General is the default board; older tasks and templates without a board migrate to it without altering dates, history, completion or other metadata. The selected board is stored in JSON. Create up to 30 boards with unique names (1–60 characters). Rename any board; General can be renamed but cannot be deleted.
- Use the Workspace dropdown above Kanban to switch. `+ Board` creates a board. `Manage boards / columns` manages the selected board. Three core columns remain fixed: To do, In progress and Done. Add up to eight extra active-work columns per board (e.g. Waiting, Review, QA), rename or reorder them between In progress and Done. Scroll horizontally when the board is wider than the window. Extra columns use the existing InProgress status; only Done triggers completion, pet reward and recurrence. Drag the card handle or use its `⋯` menu to move to a column.
- Adding a task defaults to the selected board; the editor also includes a board selector. `⋯ > Move to board…` transfers a task without deleting history, attachments, deadlines or timer data. Custom stages reset to In progress on transfer. Recurring successors start in To do on the board where the occurrence was completed. Templates are reusable on any board.
- Search, category, Today and Archive are scoped to the selected board and remembered independently while NOVA is running, including when reopening the dashboard. Clear filters resets that board's view. Board selection survives restart; filters do not. Archive-all in More archives completed tasks on the current board only. Reminders, mini widget, calendar, insights, focus task list, backup and CSV remain global. CSV adds Board and Workflow column fields. Mini-widget task clicks switch to the relevant board and clear its filters to reveal the task.
- Deleting a custom column returns its cards to In progress. Deleting a non-default board moves all its tasks and templates to General, keeping completion/archive and other data. Board/column edits and transfers are included in the same 20-level in-session undo/redo stack as task edits (stop an active timer to undo). Board selection is a preference rather than an undoable operation.
- No new rendering assets, runtime libraries or timers. Existing live/cached 3D, desktop polish, smart reminders, work sessions, pet, backup and modular features retained. Quick Add, dependencies and text-to-speech remain inactive.

## Desktop Polish (V2.4)
- Enable the mini task list in Settings or directly via the robot/tray context menu. Compact view shows up to 3 pinned/soonest open tasks; expanded view shows up to 6 by default (4–12 configurable). Scroll if needed. Click a card to open that task in the normal editor, or Open board to open Kanban. Expansion is remembered. A reminder replaces the mini list; the list returns when the reminder is dismissed and suppression is clear. It stays hidden during pause, snooze, quiet hours, focus, fullscreen, lock, or when the dashboard is open.
- Reminder cards have rounded panels, a title, urgency border, clickable message, Open board, Snooze 10m and Dismiss. Duration can be 0 (no automatic expiry) or 1–300 seconds; subsequent eligible reminders can replace an unexpired message. Dismiss clears only the current message, not the task or future reminders. Snooze uses the existing global 10-minute suppression.
- Desktop settings: base head opacity 30–100% (default 100), idle dim toggle (on), idle opacity 20–100% (55), dim delay 5–600 seconds (45), smooth fade toggle (on), preferred panel position Auto/Above/Below/Left/Right (Auto), expanded task limit (6), reminder duration (existing setting, default 15 seconds). Hover, nearby mouse, drag, reminder, celebration or visible work countdown restore full head opacity. Panel text stays fully legible. Idle dimming never increases base opacity. Click-through disables nearby-cursor activation.
- The panel uses available work-area space around the head; preferred side is used when the full panel fits, otherwise the largest usable area is chosen. Limited space reduces panel size and allows scrolling. On very small work areas with no non-overlapping space, the panel has no visible area; use the robot or tray to access tasks. Robot anchor does not shift when panels open or expand. System-wide DPI awareness remains; mixed-DPI monitors are not fixed in this release.
- Manual robot show/hide and normal reminder show/dismiss/expiry use brief optional fades. Fullscreen, Windows lock/sleep and module disable hide immediately. If the mini widget immediately replaces an expired reminder, the new panel takes precedence over its fade-out. No extra dispatcher timers. Click-through applies to the whole companion and panel; Ctrl+Alt+T is now actually registered (unless disabled or in use); tray remains available. Ctrl+Alt+Q stays inactive.
- Existing V2.3 live/cached renderers and V2.2 Kanban and task modules are retained. New desktop preferences migrate automatically and persist in the same JSON. No new assets, AI or third-party runtime dependencies.

## Living Robot (V2.3, retained)
- In More > Customize robot (or the robot/tray context menu), choose Auto, Real-time 3D or Cached 3D. Auto selects WPF live 3D when the reported rendering tier is at least 1; tier 0 selects cached artwork. A handled scene initialization/update exception falls back to cached mode for that Face instance. Graphics tier is not a GPU performance measurement; transparent WPF windows can use software rendering even on capable hardware.
- If the robot is blank, unusually slow or not displayed properly, right-click the tray icon and choose **Use cached 3D (safe mode)**. This saves the cached setting. Auto cannot detect every rendering or driver fault. No automatic CPU/GPU benchmarking.
- Use the rotation slider and expression picker to preview the selected renderer. The preview does not change live task state. Mouse tracking is optional, limited to a nearby cursor, and disabled while dragging, in click-through mode, in Minimal personality, or during suppressed reminders. Important reminder/celebration expressions take precedence.
- Native 3D has a low-poly ellipsoid shell, curved visor with dynamic expression drawing, ear caps, antenna, directional and ambient lighting, 3D cosmetics, headphones and a waving arm. The head actually rotates. The rim light changes for due/overdue/completion moods. Two extra idle expressions (Confused and Wave), occasional double blinks in live mode, gentle floating and smoothed cursor pose. Cached mode retains all expressions with a static shell and animated face/arm overlay; dashboard and pet thumbnails intentionally use cached artwork.
- Live Calm ~12 updates/s, Playful 20 updates/s; cached Calm 4, Playful 8; Minimal or disabled animation 2 state checks/s. Existing animation timer only. Hidden/disabled/fullscreen robot stops that timer. Actual WPF composition frame rate and resource consumption are not measured. No external 3D engine or AI model.
- V2.2 task modules, storage schema version, reminder cadence, board, templates, backups and pet achievements retained; new renderer preferences migrate automatically. Older settings and task records should be preserved. Full translation and mixed-DPI handling are still unfinished.

## Everyday workflow
- Board: To do, In progress, Done. Drag the handle or use card buttons. Click title to edit. Only task name is required; optional due date/time is shown by a checkbox. More options is collapsed initially.
- More options contains notes, priority, category, comma-separated tags, repeat interval, subtask checklist, pin, one-shot individual reminder and attachment references. Recurring tasks need a deadline. Complete a task to generate its next occurrence, with fresh checklist and time tracking; missed occurrences are skipped. Reopening a completed recurring occurrence with an existing successor is prevented; use Undo immediately if it was completed accidentally.
- Card ⋯ menu: pin/unpin, tomorrow/next week, archive/unarchive completed tasks, save as template, open attachments, and start task timer if Focus is enabled. Attachments are absolute local file/folder paths or HTTP(S) URLs. No copying or uploading; links open only on explicit confirmation, through Windows. File paths must still exist and backup does not include linked files.
- Today shows pending tasks due today or overdue and completed tasks finished today; Archive shows archived completed cards, not deleted history. Search matches titles/notes/categories/tags. Category filter is available with Advanced tasks enabled. Archive all completed is under More.
- Templates retain task details and recurring choice but reset dates, time tracking, completion and checklist progress. Choose a new deadline when instantiating a recurring template.
- Undo/Redo: up to 20 task/template snapshots in memory; disabled while a work timer is active; resets on restart or restore. Undo reverses automatic recurrence creation and associated pet reward state. Activity events remain logged; this is not a full audit trail. Recorded time on retained task IDs is not reduced by undo.
- More > Feature manager: Core always on. Smart reminders, Advanced tasks, Calendar, Productivity insights, Focus sessions, Virtual pet and 3D companion are enabled by default. Switches hide their main entry points and suspend module automation, retaining data. Disabling Focus stops an active session. Disabling Advanced tasks prevents new recurrence generation and subtask auto-completion. No retrospective catch-up for completions made while disabled. Disabling 3D companion hides robot; tray/shortcuts still work and task alerts fall back to tray.
- More > Smart reminders: urgency intervals, custom phrases and optional daily briefing. Default briefing remains opt-in; choose time. Individual reminders remain available even when smart cadence is disabled. Multiple due individual alerts are grouped. Pause/snooze/focus/quiet hours/fullscreen/dashboard-open suppression defer reminders. Quiet hours can cross midnight.
- Settings: basic reminder interval, visibility, auto startup, language, dark theme, mini list, quiet hours, daily backup. Mini list shows 3 cards in compact mode and 4–12 when expanded (default 6); click a card to edit it. Reminder takes precedence. More > Customize robot changes name, skin, personality, size and animation. Pet window has cosmetic progression, greetings, accessory selection. No decay/overdue penalties.
- Calendar/Insights opens existing calendar/history/statistics; Focus opens timer without duplicate Kanban. Advanced dialogs use shared theme palette where practical; native controls and some English-only labels remain. More > Data backup / CSV export offers manual backup/restore and CSV. Automatic backup creates one local file per date while running, retains 14 date files under `DailyBackups`, retries failed attempts after 5 minutes. It does not replace a same-day snapshot. Retention is local only; use separate backups for disk failure.
- More > Activity log displays the newest 200 events; up to 5,000 stored. New activity only, no fabricated historical events.
- Ctrl+Alt+N board; Ctrl+Alt+H hide/show; Ctrl+Alt+T click-through. No Ctrl+Alt+Q or Quick Add. Tray is always available if shortcuts conflict. Multi-monitor/system-DPI/fullscreen handling inherited; verify on your PC.

## Scope
Task dependencies, natural-language Quick Add and offline speech are not active. Their old fields/source may remain for compatibility; legacy parser source is excluded from the app project. Tests may still exercise historical pure functions. No runtime speech dependency. Live 3D uses native meshes, a curved textured visor and real geometry for cosmetics. Cached mode retains the V2.2 shell images.

Read `Version/CHANGELOG.md` and `Version/VERIFICATION.md` before deployment. Windows build, logic test execution, UI tests and performance measurements remain unverified in this environment.


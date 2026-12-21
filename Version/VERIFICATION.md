## V3.2.1 — verification

Base: V3.2.0 stable promotion over Beta 5 complete source. Changed existing code/doc files were compared against their live GitHub main blob SHA before patch preparation. Application and manifest version raised to 3.2.1. No external repository writes or release publication.

New pure C# tests cover localized dialogue pools, non-repetition, per-event and shared cooldowns, original requested sayings, rapid-feed chatter suppression, work-use duration and break reset; battery tests cover 30-minute nominal charge, rate-specific drain, bounds, threshold/hysteresis, 1,000 date changes, same-day restart persistence, clock rollback, and legacy JSON migration. Windows CI must run these tests.

Local checks passed: C# lexical delimiter/error scan across 12 changed/new C# files; XML and version checks; 13 bilingual pools with 43 lines per language; independent model checks for 13,000 no-repeat selections, charging/drain rates, threshold and daily-date guards, and an eight-hour cycle simulation. Source wiring checks confirmed optional feed dialogue is independent of dispatch and the ambient notice participates in the existing single-notice layout.

No Windows MSBuild/.NET Framework compiler or WPF runtime is available in the preparation workspace. Packaging/static and independent rule-model checks are not a substitute for Windows build or manual UI acceptance. See WINDOWS_CHECKLIST.md.

---

# V3.2 release preparation audit — 2026-12-14

Audited Beta 5 commit `60b16c96398d410037483826ae297be1669586d5` on `main`. [Windows Actions run 49206335574](https://github.com/sharkherocamap-del/Nova/actions/runs/49206335574) completed successfully; build log reports `3138 tests passed.` Eight existing CS0649 warnings are for GitHub release data-contract fields; no compilation errors. Executable assembly version and packaging checks succeeded. Publish job skipped because the run was a preview push. Artifact `nova-windows` available at audit time.

The 95-file Beta 5 archive and the live Git tree matched exactly after accounting for one additional one-byte newline-only file `a` in the repository (Git tree `3b95002979d013a8966c5835cb465fccb95878c5`). Both Beta 5 patch overlays reconstructed the full source byte-for-byte (11 changed files from Beta 4; 37 cumulative from V3.1.5). ZIP CRC, all four XML files, eight PNG assets, linked test paths and known private endpoint literal checks passed. No private config or binaries packaged. This is a current-tree/package check, not a scan of Git history or a full security audit.

The promotion changes only project version and release documentation. Manifest already uses 3.2.0.0, and the existing updater recognizes stable v3.2.0 including migration from a same-base preview. No existing tag v3.2.0 was found at audit time. No app code, CI policy or private settings changed. The final build, actual Windows UI/drag-drop/DPI/visual/performance tests and end-to-end updater verification remain pending. No release or remote mutation was performed.

---

# V3.2 Beta 5 verification

Base: packaged Beta 4 source, not the live GitHub branch. Static lexical delimiter checks passed for 70 C# files; 4 XML files parsed; console test linked sources exist. All nine built-in preset recipes use allowed options and have distinct structural signatures. The six requested recipes changed and Original, Galaxy and Sakura recipes are byte-identical. Independent reproduction of the curved Santa mesh: 1089 vertices and 2048 nondegenerate triangles, finite unit normals and tip below base. 29 literal drawing paths checked for command arity. These checks are not WPF rendering or compiled C# tests. Existing feeding, document, behavior, housing rules/controller and preview files compared byte-identical to Beta 4. Known corporate endpoint hostnames absent. No new runtime dependency or timer. Capsule and Home use perspective-based 2.5D vector art, not fully navigable 3D models. Windows compilation, C# tests, actual appearance, hit-testing, clipping, DPI, performance and visual regression remain pending. ZIP integrity and exact patch overlay checked.

---

# V3.2 Beta 4 verification

Base: supplied Beta 3 source archive, not live GitHub. Four independent WPF dock drawing paths and style-dependent shared home geometry; native and cached shell, shared face and material brush changes; visual comparison galleries and combined previews. 20,000 independent Python geometry cases (5,000 per dock style) passed: centers, landing offsets, screen bounds and normalized position round-trip. Nine built-in preset structural signatures are distinct in source. 70 C# files passed lexical delimiter checks; 4 XML project/manifest/XAML files parsed; linked console test source paths exist. Existing feeding/controller/browser and document files listed in verification script remain byte-identical. Known private server hostname scan passed. No new external dependencies or timers. C# geometry/preset regression tests added but not executed. No Windows compiler or WPF runtime available; actual visual distinctions, DPI, Z order, drag/drop, clipping, resource usage and native rotation remain to be tested on Windows. Glass/chrome are simulations; chamber has an open front and preview uses actual renderer, not physical refraction. ZIP CRC and exact overlay reconstruction verified.

---

# V3.2 Beta 3 verification

Base: previously supplied Beta 2 full source, not a live GitHub checkout. Source changes reviewed for fixed drag-target bounds, one drop commit, stale drag-leave cleanup, feeding dialogue before dispatch, charging eligibility and measured notices. 68 C# files passed Pygments delimiter checks, four XML files parsed, console project linked sources exist. Independent Python model checks: 11 fixed charging timing assertions, 100,000 randomized schedule steps and 2,000 drag-leave generation scenarios passed. These do not execute WPF or the C# application. C# schedule/default tests added to the existing console suite. Known corporate hostname literal scan passed. Existing saved housing preference preserved; new settings default charging-only. Task and focus reminder priority unchanged; nonurgent greeting and briefing deferred. ZIP CRC and overlay reconstruction checked for both patch bases. No Windows compiler/runtime available: real drag/drop, browser launch, alignment and console execution pending. No new timer or dependency. No corporate endpoint contacted.

---

# V3.2 Beta 2 verification

Basis: previously supplied Beta 1 complete source plus Build Fix 2; feeding source present in complete archive. No live GitHub checkout or changes. Model checks in Python: 1,024 priority combinations, 5,000 geometry cases, 1,000 interrupted return trajectories passed. 68 C# files passed lexical delimiter checks, four XML files parsed and linked console sources exist. C# BehaviorTests included but not executed. Private company endpoint scan passed. No new timer/runtime. Geometry is based on the existing logical robot and dock art bounds, not a measured native-render screenshot; actual visual spacing and DPI need Windows validation. Windows compilation, WPF, browser and C# console tests are pending. ZIP CRC and exact overlay reconstruction checked for both patch bases. Prior report follows.

---

# V3.2 Beta 1 verification

Basis: exact Alpha 1 folder from the supplied source ZIP (the archive also contains a second directory; only NOVA_V3.2_Alpha1 was used). Alpha 2–4 and Beta changes are cumulative. No live GitHub mutation.

- 65 C# files passed Pygments lexical delimiter checks; 4 XML project/manifest/XAML files parsed, linked console test source files exist. This is not compilation.
- 15,000 independent Python model cases passed: 5,000 battery bounds/rates/disabled tests, 5,000 dock/monitor coordinate cases, and 5,000 shape/visor coordinate cases. This is not execution of the C# implementation, and not visual validation.
- 66 of 79 original Alpha 1 files were byte-identical before updating this report. Feeding classifier, picker, document encryption/navigation, task store, mission logic, work timer, wandering rules, updater and CI workflow verified unchanged. Existing RobotDocumentDrop change is only the energy hook. No additional DispatcherTimer constructions. No private company endpoint literals in source. No private endpoint contacted.
- Added C# HousingTests and AppearanceTests, linked into the existing console runner. Windows build, C# tests, WPF rendering, DPAPI, actual CPU/RAM measurement, docking lifecycle and full regression remain pending. Alpha 2–4 intermediate snapshots are not separately compiled or runtime tested. Use cumulative Beta for testing.
- Dock is compact stylized vector art (not a full room/transparent 3D capsule); native materials are simulated and cached custom shapes use vector approximations. Ambient FPS is a cap, not guaranteed frame rate. Leave dock wakes and permits existing scheduler, not a forced excursion. Existing active wandering still prevents feeding until return. Battery and charging do not gate task functions. Full planned motion-trail customization, separate per-part lighting colors, true transparent/reflection materials and automatic companion app-awareness are not implemented. No performance target certified.
- Beta version 3.2.0-beta.1; existing workflow only publishes stable non-preview builds on main. Patch reconstruction and ZIP CRC checks run during packaging.

---

# V3.2 Alpha 1 verification

Base: exact supplied V3.1.5 source ZIP; not a live repository checkout. Added C# console regression tests covering classification, override, encoding, provider validation and settings persistence. No C# compiler or WPF runtime available here; actual Windows build, console test execution, drag/drop focus, popup rendering, browser launch and DPAPI regression remain pending. See Windows checklist. No corporate endpoint contacted. No new timer/runtime. Independent Python model checks and package integrity/reconstruction checks are recorded in the accompanying release response; they are not C# execution.

---

# V3.1.5 verification

Basis: exact V3.1.4 source ZIP previously delivered; not a live checkout. Source-level checks: project/manifest XML, version, settings routes, encrypted storage wiring and no private endpoint literals in packaged files; exact patch reconstruction and ZIP integrity checked. Added Windows console tests for defaults, validation, migration, encryption, disabled/cleared precedence, corruption and repair. These C# tests have not been compiled or executed in this environment. WPF rendering, DPAPI operation, automatic updater and live browser behavior require Windows verification. Legacy file deliberately retained for rollback; user may delete after testing. No new runtime package or timer.

---

# V3.1.4 verification

Basis: exact previously delivered V3.1.3 source archive (not a live repository checkout). 48 C# files passed lexical delimiter checks, four project/manifest/XAML files parsed, linked test sources and 3.1.4 metadata checked. Independent Python reproduction of the eating timeline passed 2,000 randomized tick/cancellation cases, including UI stalls; each uncancelled sequence reached a closed-mouth smile before one launch, and cancelled sequences did not launch. Source inspection checked that the drop handler starts the sequence rather than launching and that the completion gate performs the launch. New C# console assertions cover the stages, one-shot completion, cancellation, reset and server labels. These are not compiled/executed C# results. Both renderers use the existing shared face renderer; no new timer, dependencies, or network requests. Actual WPF visual timing, focus handoff, shell launch and corporate server behavior require Windows testing. No compiler/WPF runtime is available here. No server was contacted. Patch reconstruction and ZIP integrity verified during packaging.

---

# V3.1.3 verification

Base: previously delivered V3.1.2 source ZIP. Source/package checks only; Windows compilation, C# test execution, external browser launch and company server access are not verified in this environment. New C# tests cover order, explicit fallback, no wrap, single/no server, preserved identifier and launch failure. No actual company endpoints were contacted.

---

# V3.1.2 — Document Drop verification

Basis: V3.1.1 supplied full source archive, not a live repository checkout. 48 C# files passed lexical delimiter checks (not compilation); XML projects/manifest/XAML parsed, linked source files and version metadata verified. Public source contains none of the supplied corporate domain names. Changed-files patch reconstruction and ZIP integrity checked. New C# console tests cover identifier and template validation, leading zeros, known binary signatures, HTML and error responses, ordered selection, first-success stop, all-fail, cancellation and local configuration. HTTP tests use an in-memory fake handler and `.example.test` hostnames; they do not access corporate servers. No Windows compiler/WPF runtime is available here; these tests await CI. The supplied three corporate endpoints were not probed. Actual response formats, authentication, redirects and network availability must be verified on an authorized PC with a known valid document number. Prefix verification is not a full document download/integrity check. Source uses no automatic redirects, cookies or default Windows credentials. Other supported MIME types require the expected binary signature. If a browser-only authentication/redirect is necessary, lookup may report no match.

# V3.1.1 — verification

Source basis: distributed V3.1 full source + corrected V3.1 LogicTests.cs. 45 C# files passed Pygments lexical delimiter checks; 4 XML project/manifest/XAML files parsed; linked tests and version checked. No C# compiler or WPF runtime available.

Independent Python reproduction of the new menu planner: 1,500 randomized configurations (multiple screen sizes, negative monitor origins, robot sizes 60–160%, corners and edges). 1,476 valid layouts: 1,051 quarter fans, 371 semicircles, 54 full circles. 24 small/short work-area configurations returned classic menu fallback. All accepted layouts met monitor bounds, robot clearance, and pairwise button-gap assertions. All 54 fixed desktop grid configurations returned a layout. These are Python model checks, not WPF or compiled C# results.

December boundary model checked 21 years (2025–2045). Added/updated C# tests for actual anchor and monitor bounds, overlap, fallback, December 1 and 26 boundaries, birthday and manual overrides, timer formatting, daily/lifetime accounting, break exclusion, date rollover, selected task and JSON persistence. C# tests await CI. Existing assets and selected core modules (wandering, interaction, rush effects, seasonal effects, reminders, updater, state store, workflow) byte-identical. Daily stats only available from this upgrade; no reconstruction of historical daily totals.

Actual mouse/focus ownership, transparent hit-testing, mixed-DPI multi-monitor coordinates, corner layout aesthetics, both themes, focus controls and performance need Windows verification. Source-level patch only; no executable or live UI test here.

# V3.1 — Living Companion verification

Source-level integration based on distributed Alpha 3 source, with final stable version metadata. User previously confirmed Alpha 1 Hotfix 1 repeat wandering works; Alpha 2 and Alpha 3 were not yet Windows-tested. The public version remains v3.0.4 until user publishes.

- 45 C# files passed lexical delimiter checks (Pygments, not a compiler); 4 project/manifest/XAML XML files parsed, all linked test sources exist, workflow YAML parsed.
- Independent Python reproduction: 10,000 randomized weekday reminder cases compared to a brute-force date oracle; 3,000 randomized menu work-area layouts checked for bounds, button/hub and pairwise non-overlap. Not execution of C# or WPF.
- Added console assertions for weekday task next dates, late completion, independent alarms, same-day acknowledgement, missed days, reschedule, successor, greeting priority/day dedupe/locale, JSON legacy and round-trip, menu geometry. Actual console execution pending Windows CI.
- Wandering, touch, rush, seasonal engines, robot renderer, updater, workflow, work engine, and state store unchanged from Alpha 3. No new background timer, runtime dependency or network service.
- The quick menu is an owned WPF popup-like window, bounded in logical monitor coordinates; at corners it uses a staggered fan layout with eight non-overlapping buttons. Mouse/keyboard activation and close behavior, mixed DPI, font clipping, focus ownership and real rendering require Windows verification. Classic menu fallback retained. Daily greeting uses existing timer and persisted date; missed weekday alarms skip days, general smart reminders remain independent.
- Source-only delivery. No Windows .NET Framework compiler or runtime available here; no compiled executable, manual UI certification, performance measurements or actual auto-update test. Before publishing, use Windows checklist and test on alpha branch. Prior verification entries below are historical.

# V3.1 Alpha 3 — verification

Checks performed: 42 C# files passed lexical delimiter balance; 4 project/manifest/XAML XML files parsed and all linked test source paths exist. Independent Python reproduction swept 7,670 calendar days (2025–2045), yielding 315 Tet, 252 Christmas and 147 Halloween decoration days, with boundary/priority checks. This is not execution of C#. Wandering rules, touch rules, rush effects, updater, workflow, state store, work and workspace rules and all eight PNGs were byte-identical.

Based on the distributed Alpha 2 source; the user chose to postpone Alpha 2 runtime testing. Seasonal rules are pure C# and linked into the console suite. Added tests for all 21 Tet windows, holiday boundaries, birthday priority and leap-year fallback, manual mode, invalid preferences, JSON migration/round-trip and particles gating. These assertions have not been executed in a Windows .NET Framework runtime. Date table source: https://amlichvn.net/en/festivals/tet-nguyen-dan/ (Vietnam UTC+7 dates). Outside 2025–2045 automatic Tet is disabled. Manual decoration remains available.

Native accessories are retained geometry attached to the existing head transform; cached artwork is a bounded vector layer. The particle layer is noninteractive, limited to at most six marks, and only active in selected happy animated moods. No extra timer, dependency, PNG asset or screen footprint change. Classic restores the original accessory; seasonal hats temporarily suppress it, while work headphones remain. The static preview intentionally does not animate particles. Native and cached props are visually similar, not pixel-identical. Visual fit, material appearance, overlapping headphones/props, DPI and actual CPU/GPU use need Windows testing. No binary, compiled test result or UI certification is provided. Previous verification below is historical.

# V3.1 Alpha 2 — verification

Based on distributed Alpha 1 Hotfix 1 source. User reported repeat movement works; keyboard/mouse interruption was not separately confirmed. Alpha 2 preserves the Hotfix 1 schedule and route planner; modifies only the rush speed profile and presentation, touch input and preference.

- Lexical delimiter balance across 39 C# source files; project/XAML/manifest XML parsing; version 3.1.0-alpha.2 and linked test source verified. These are structural checks, not C# compilation.
- Python reproduction of the rush equations: 5,000 randomized trajectories, with mixed step sizes, arrived exactly at home without distance increasing; maximum simulated duration 4.07 seconds for generated paths up to about 850 logical pixels. The Python model is not WPF or the actual C# runtime. Four click-sequence scenarios reproduced; 360 trail directions checked for in-footprint coordinates. Scheduler methods, GitHub workflow, updater source and all 8 PNG assets remain byte-identical.
- Added C# assertions for gesture timing and cancellation, hover eligibility, data migration, pose stages, speed, 250 simulated rush paths. The console suite has not been executed here; GitHub Actions must compile and run it. No Windows/.NET Framework WPF toolchain is installed here.
- Existing animation DispatcherTimer drives temporary 33 ms updates while rushing, reacting or resolving a pending click. No new background timers, input hooks or external dependencies. Actual FPS, CPU/RAM/GPU, gesture timing and visual clipping remain unmeasured on Windows. Short rushes can skip intermediate animation stages. Visual overlay is a shared WPF composition effect, not a newly modeled 3D body.
- Manual Windows test required for input interruption, all renderer modes and priorities, multi-monitor/DPI and interaction regression; see WINDOWS_CHECKLIST.md. No stable publication; alpha users must install manually. No live repository checkout was used.

# Alpha 1 Hotfix 1 — verification

Based on the exact distributed Alpha 1 source ZIP. Source inspection identified stationary hover as an indefinite eligibility gate, potential animation callback reentry, and silent route/priority deferrals. User's actual blocker is unconfirmed. The repeat schedule is now explicitly monotonic and rearmed on completion. New C# tests cover five complete cycles, route retry, reset and test-mode idle/cooldown behavior; Windows compilation and execution remain pending. No new timer, dependencies or state fields. Original verification below is historical and does not certify this hotfix.

# NOVA V3.1 Alpha 1 — Wandering Engine verification

Baseline: supplied V3.0.4 GitHub source ZIP. The prior CS0136 test fix is retained. The live repository was not accessed or modified. This is a source-only experimental build.

## Checks performed here

- C# lexical/delimiter checks: 37 files passed; 28 C# files byte-identical to baseline. This does not establish compilation.
- XML parse: NOVA.csproj, LogicTests.csproj, app.manifest and ThemeTemplates.xaml passed. Workflow YAML parsed; preview guard and version metadata checked.
- All eight original robot textures byte-identical. Task/reminder rule engines, data store, Kanban UI, focus engine, productivity, face and live 3D scene retained. State has six new wandering preference fields with explicit old-save defaults and normalization.
- Independent Python reproduction of the route and direct return math: 6,000 randomized cases with varied positive/negative monitor origins, monitor sizes, robot sizes and foreground rectangles; 4,447 valid routes checked for bounds, route-segment clearance and direct rush arrival, 1,553 cases safely deferred. This is not execution of the C# implementation, and obstacle clearance was asserted for outward segments only.
- C# regression suite now contains 311 assertion call sites, including legacy JSON defaults, speed bounds, tick rollover, foreground footprint, outbound movement, rush, normal return, optional dwell, 900 randomized routes and alpha-to-final update version policy. Not executed here.
- GitHub workflow accepts alpha/beta/rc suffixes for artifact builds; publication requires main, manual dispatch, publish=true and preview=false. Preview retains stable-only automatic update checks. Matching final version accepted for alpha-to-stable migration; no alpha-to-alpha automatic distribution.
- ZIP integrity verified after packaging. Patch includes only new/changed files relative to supplied V3.0.4.

## Not executed

Actual Windows compilation, console regression execution, WPF motion and speech-bubble rendering, multi-monitor behavior, native last-input API behavior, CPU/GPU/RAM measurements, GitHub workflow execution, and alpha-to-final automatic install have not been verified in this environment. Run the GitHub alpha branch build and manual checklist. No binary or verification marker is supplied.

## Design choices and limitations

- Wandering opt-in; current monitor only; logical pixel speeds. Requires animation enabled, non-Minimal personality, visible companion, reminders not suppressed, no active work timer, no update badge, no dashboard or context menu. The idle setting uses session-wide last input, not time since robot hover. The first eligible excursion starts after the idle threshold; frequency is a cooldown for subsequent excursions.
- Foreground avoidance is conservative and evaluated when planning an outward path. A maximized foreground window may leave no usable route. This is not continuous multi-window obstacle avoidance; direct emergency return may cross an active window. An extremely small monitor may not fit the speech bubble. Mixed-DPI support retains the baseline limitation.
- The saved home is the user's existing position (normally a corner). A manual drag establishes a new home. Other interruptions cancel the excursion without saving its transient position. User input during exploration causes a fast direct return and a separate non-reminder bubble. Higher-priority task/update notices can interrupt it.
- Actual startled expression, running/flying pose and acceleration/braking visual effects are scheduled for Alpha 2, not implemented here. Alpha 1 reuses existing robot animation; target travel update rate ~30 Hz, not measured rendering FPS.
- Alpha builds are manually installed and share the existing task-data directory and single-instance mutex; back up data before testing. Source patch is not a release asset. The GitHub stable release stays V3.0.4 until a later stable version is published.

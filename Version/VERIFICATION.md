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

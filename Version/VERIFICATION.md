# NOVA V3.0.4 — Unified Window Chrome verification

Source release candidate based on the supplied V3.0.2 GitHub package, the user-directed V3.0.3 version bump and the exact corrected LogicTests.cs from the previous CS0136 fix. The user's current repository was not cloned or modified; inspect Git differences before applying the patch if it contains other changes.

## Checks executed in this environment

- Lexical delimiter checks of 36 C# source files, including excluded legacy modules and tests: passed. This is not compilation.
- XML parsing of both projects, WPF resource dictionary and application manifest: passed.
- Project version 3.0.4 and manifest version 3.0.4.0: verified.
- Exact corrected LogicTests.cs retained: byte-identical to the previously supplied correction.
- Shared frame coverage: dashboard calls WindowFrame directly; dashboard dialog factory, Productivity, Focus and nested timer settings call StyleSecondary, which wraps their UI once; themed OK/Yes-No windows call WindowFrame directly. Transparent Robot window is excluded.
- Application-owned OK and Yes/No calls audited. Default answer for confirmation is No; Escape/close cannot approve. Native startup/recovery/helper errors and native OS pickers intentionally excluded.
- All eight embedded robot textures and .github/workflows/build-release.yml byte-identical to V3.0.2. Task model, scheduler rules, backup/recovery engine and renderer are unchanged.
- GitHub update download, validation and replacement logic unchanged; only message presentation changed. Local repository configuration set to sharkherocamap-del/Nova; CI overrides this from GITHUB_REPOSITORY as before.
- ZIP integrity checked during packaging.

## Not executed

Windows compilation, console tests, WPF rendering, nonclient hit testing, keyboard/focus behavior, GitHub Actions on V3.0.4 and end-to-end update installation were not run here. The available environment does not have the Windows WPF build/runtime. A prior version's successful GitHub build does not verify this new patch. Run the new push build, manually exercise the revised WINDOWS_CHECKLIST.md, then publish from the manual workflow. No executable or test pass marker is supplied.

Known limitations: OS file dialogs and emergency messages keep the Windows title bar; actual window corner shape is controlled by native chrome/OS, not a transparent rounded window. Captions match the selected theme on creation; settings changes rebuild the dashboard and subsequently opened dialogs use the new theme. No new runtime dependencies or background timers. Existing mixed-DPI and partial localization limitations remain.

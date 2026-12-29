# V3.4.1 verification
Baseline: V3.4.0. Timing, speech acceptance, blocked casts, cooldown, random selection, season reset and animation priority are covered by console regression tests. Visual timing still requires Windows desktop acceptance.

# V3.4.0 verification

Baseline: V3.3.3. Tests/WizardTests.cs covers recurring season boundaries, Tết and birthday priority, manual/off modes, geometry at minimum/maximum scales, wave trajectory, interruption, cooldown, charging and retained sayings. Desktop visual acceptance on Windows is separate from the Windows compile and logic tests.

# V3.3.3 verification

Baseline: V3.3.2. Regression coverage in Tests/KnowledgeTests.cs validates the shared board projection and global totals, category order and color index, filtering, sorting, same-category completion and rollover. WPF layout, real scrollbar alignment, theme and DPI checks require Windows desktop acceptance.

# V3.3.2 verification

Source baseline: V3.3.1. Tests/KnowledgeTests.cs covers archive/restore, historical counts, pending exclusions, backup persistence, undo/redo and upcoming popup UTC dismissal boundaries. Windows GUI appearance and interaction require manual acceptance.

# V3.3.1 verification

Baseline: NOVA V3.3.0 complete source. New regression cases in Tests/KnowledgeTests.cs cover dynamic category aggregation, rename/delete effects, weekly boundaries, chart reconciliation and shared completion behavior (including issue solution validation and undo). Windows UI acceptance remains manual; see WINDOWS_CHECKLIST.md.

# V3.3.0 verification

Baseline: NOVA V3.2.1 complete source. Existing changed source files were checked against GitHub main blob SHAs. The upgrade retains the full companion renderer/assets and the existing GitHub Windows build/test workflow. New console regression cases are in Tests/KnowledgeTests.cs.

Windows GUI interaction and DPI acceptance require a Windows desktop. See WINDOWS_CHECKLIST.md. No old executable is included in the source package.


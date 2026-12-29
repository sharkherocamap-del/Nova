# V3.4.1 Windows acceptance
- [ ] Select Wizard and wait three minutes in idle: a spell bubble and wand wave must start together, with the next cast three minutes after the previous start. Verify varied spells and no consecutive duplicates.
- [ ] Feed a document, charge, wander, open a menu or trigger a reminder at the due time; the spell waits and does not interrupt. Verify no catch-up burst. Set dialogue Off and switch to Classic/Tet: no periodic spoken spells.

# V3.4.0 Windows acceptance

- [ ] In NOVA Studio, choose Wizard manually. Compare all five shells and legacy skins in Cached 3D and Real-time 3D at minimum/maximum sizes; rotate native preview, verify hat contact, visible eyes/mouth, and no clipping. Verify with the dock visible and at 100/125/150% DPI.
- [ ] Select Expression preview → Wand wave. Verify wand flick/sweep, glow, no face obstruction; leave Studio and confirm preview timer stops. Choose Classic and Auto to check existing decorations and dates.
- [ ] Leave NOVA idle: within 35–75 seconds of eligibility it waves, with 90–180 seconds between random casts. Confirm a completion flourish; feeding/charging/wandering, reminders, drag, hidden and focus states interrupt or suppress autonomous magic. The feeding egg-tart bubble and browser launch still work. Test particles off, animations off, Minimal personality and quiet hours.
- [ ] Verify original dock designs, charging progress, 30-minute virtual charge, category workspace and updater remain unchanged. Check all four screen corners.

# V3.3.3 Windows acceptance

- [ ] To-do List shows exactly one To-do and one Completed Today header, each with a total. Scroll a long category list; headers remain fixed and align to both columns when the scrollbar appears/disappears.
- [ ] Each active category is a compact full-width row with a color marker, item count and + button. Empty categories occupy minimal space. No repeated column headings, nested tinted panels or red dividers.
- [ ] Complete a task, reopen it, undo/redo; it moves within the same category and the global totals reconcile. Filter with Search, rename/archive/restore a category, and change theme; verify no duplicated headings and consistent row alignment.
- [ ] Switch to Overview and History; the fixed To-do headers no longer appear. Check narrow/wide window sizes and 100/125/150% DPI. All V3.3.2 archive and dismissal tests remain applicable; the earlier V3.3.2 nested-panel layout check is superseded by this version.

# V3.3.2 Windows acceptance

- [ ] With multiple categories, each category has its own full-width card, To do and Completed today divided by a gap and separate borders. Complete a task: it moves to the right *inside the same category*. Check light/dark theme, minimum window size and high DPI.
- [ ] Enable Upcoming tasks, click ×, and verify it stays hidden during the chosen interval (including after NOVA restart). Try a 1-minute interval, verify it returns after expiry when otherwise eligible; normal reminders still work. Re-enable the mini widget to clear dismissal.
- [ ] Archive a category containing pending tasks, done items, and a template. It disappears from To-do List and pending counts, reminder and widget; history and selected-week completed counts retain its original name. Restore from History → Archived categories; it returns with original contents and item types. Check undo/redo, search, empty categories, and backup/restore.
- [ ] Archive all categories; workspace remains usable, and adding/restoring a category re-enables new item creation.

# V3.3.1 — Windows acceptance
- [ ] Confirm separately grouped To do and Completed today sections; complete items in different categories, including Work; right side shows only populated categories.
- [ ] Add, rename and delete Learning/Reading/custom categories. Overview cards, weekly bar segments and legend update; deleted items remain under Uncategorized; compare overall count and daily totals.
- [ ] Tick a normal item in Upcoming tasks without opening the dashboard; verify it disappears and appears in Completed today/History. Click the task title to open its editor.
- [ ] Complete an issue from Upcoming tasks, cancel the solution dialog, then retry and enter a solution. Confirm no completion on cancel, and saved solution on confirm. Check recurring task and Undo.
- [ ] Check both themes at narrow and wide window sizes, 100–150% DPI.
- [ ] Existing V3.3.0 acceptance checks below remain applicable.

# V3.3.0 — final Windows acceptance

Use ONE exact 3.3.0 artifact from a successful Windows build. Back up the full NOVA data directory before upgrading.

- [ ] Launch over a copy of V3.2.1 data. All pending, completed, archived tasks and custom categories survive; formerly active tasks are pending. English UI, no Kanban or In progress.
- [ ] Create Learning with date, Reading with date and valid HTTP(S) URL, Issue, Note, and custom category item. Invalid reading URL is refused. Note saves directly.
- [ ] Tick a pending item, resolve an issue with a solution, search for the note and solution. Completed items appear on the right and in Overview/History. Reopen and Ctrl+Z/Y. Rename/delete categories without losing items.
- [ ] Test day/week rollover on disposable data or with the clock test fixture; do not change the system clock on a production installation. Previous days disappear from today's view; previous weeks remain in History and week navigation.
- [ ] Inspect the dashboard at 100%, 125%, and 150% DPI, dark/light themes, and common window sizes. Check chart, row alignment, keyboard focus, date controls.
- [ ] Open each of the five Settings sections. Change robot preset, actual dock design, seasonal decoration and classic skin using shared Studio preview; Save, restart, confirm settings persisted. Check private document links remain masked.
- [ ] Drag/drop Text and Document identifiers; chewing/swallowing and browser launch; charge or leave dock, wander, reminders, activity and randomized sayings. Try click-through recovery from tray and optional focus timer. Verify no conflicts or clipping.
- [ ] Test backup/restore/CSV using a disposable data copy and confirm new fields are present.
- [ ] Publish only after successful automated build/tests and this acceptance, from main using explicit publish workflow dispatch. No old executable or failed build should be distributed.


# V3.1.5 release procedure

Apply patch to clean V3.1.4. Build and test via GitHub Actions, then manually publish from main after acceptance. No company defaults in source, workflow or executable. Existing local TXT imports automatically into a DPAPI-protected local settings file. Never commit or include either local configuration file in release assets. Share templates privately only if authorized.

---

# V3.1.4 release procedure

Apply patch to clean V3.1.3. Build and test via GitHub Actions before publishing from main. Existing private local configuration is unchanged; do not add it to Git or release packages.

---

# V3.1.2 release procedure

Version `3.1.2`. Apply changed-files patch on clean V3.1.1. Build and test on a supported alpha branch, or build `main` without publish. Keep local document server configuration out of Git, CI and release assets. Configure separately in `%LOCALAPPDATA%\NOVA` for authorized users. Once Windows acceptance tests pass, merge to main if needed, manually dispatch with publish checked. Existing updater is unchanged; local configuration survives executable replacement.

# V3.1.1 release procedure

Current version `3.1.1`. Test on the existing `alpha/nova-3.1` branch (or another supported `alpha/**` branch). Once accepted, merge into `main`, build and manually dispatch with `publish` checked. Existing workflow unchanged; alpha branch cannot publish stable releases. The previous sections below describe historical versions.

# Alpha builds

Version `3.1.0-alpha.3` builds on `alpha/**` branches and main but is blocked from stable publication. Use branch `alpha/nova-3.1` and obtain the `nova-windows` artifact. Do not mark an alpha as stable manually. Future final `3.1.0` can be published normally after merge and Windows tests. Alpha builds do not receive other alpha versions automatically; stable updater policy is preserved.

---

# GitHub setup and release workflow

1. Create a public repository named NOVA at https://github.com/new (only publish code you are authorized to share). Leave it empty: no initial README, license or gitignore. Do not upload task data, company files or secrets.
2. Extract the source package. Open PowerShell in the folder containing NOVA.csproj and .github. Install Git for Windows if `git --version` fails.
3. Run `git init -b main`, `git add .`, `git commit -m "Initial NOVA 3.0.2"`, `git remote add origin https://github.com/YOUR-USERNAME/NOVA.git`, `git push -u origin main`. Replace YOUR-USERNAME. Authenticate through Git Credential Manager if prompted. If using a browser upload, ensure .github/workflows/build-release.yml is present at the repository root.
4. GitHub Actions > Build and release NOVA: inspect the automatically triggered build. The runner builds the .NET Framework 4.8 WPF app and runs console tests using BuildPortable.cmd. Download nova-windows artifact for manual testing; build-logs contains compiler/test results.
5. After the build and Windows smoke tests succeed: Actions > Build and release NOVA > Run workflow > main > check publish > Run workflow. The new run rebuilds/tests, creates a draft with NOVA.exe and NOVA-3.0.2-Windows.zip, then publishes it as latest. No personal token is embedded in the app. The workflow uses its short-lived GitHub token. If org settings disallow writes, ask your admin. A draft left by a failed publish should be inspected before publishing; do not blindly delete/reuse tags.
6. Releases > v3.0.2 > download NOVA-3.0.2-Windows.zip. Extract into a user-writable folder such as %LOCALAPPDATA%\NOVA-App (not the data folder), exit previous NOVA, launch NOVA.exe. Do not run from inside a ZIP or a protected Program Files folder. Back up %LOCALAPPDATA%\NOVA before upgrading. Existing pre-updater versions require this one manual installation. If Windows startup is enabled for a different path, toggle it off/on from settings once.
7. For each new release, edit source and <Version>3.0.3</Version> in NOVA.csproj (and update app.manifest version and cumulative Version/CHANGELOG.md). Commit, push, inspect the build, test the artifact, then run the publish workflow again. Tags must be unique and strictly increasing; use vMAJOR.MINOR.PATCH. Do not publish preview builds as stable. No manual build or manual binary upload is required.
8. On old 3.0.2 copies: right-click tray > Check for updates, or wait for automatic startup/hourly check. Click Update on the robot, confirm, and allow NOVA to restart. The app requests public Releases metadata, verifies exact asset URL, size, SHA-256 and assembly name/version, saves local data and replaces NOVA.exe after the old process exits. It retains NOVA.exe.previous-<version>-<id>.bak. It does not replace the .config or supporting files; use a full ZIP for future updates that change those. No automatic recovery from a later app startup crash is implemented. If needed, exit NOVA, rename the failed EXE, and copy the backup to NOVA.exe. Restore a compatible task-data backup before downgrading if necessary.
9. If you build locally instead, edit UpdateRepository.txt to OWNER/NOVA before running BuildPortable.cmd. GitHub Actions overwrites the file during CI with the actual repository. Without configuration the updater stays inactive. Public read access avoids shipping any token. No source push alone is considered an update.

## Two-version acceptance test
- Install the published v3.0.2 ZIP in a writable folder. Create a disposable task. Check manually; no newer version is expected.
- Publish v3.0.3 from a fresh version bump after CI and smoke test. Check for updates from v3.0.2. Verify confirmation, cancellation, download, restart, assembly version and task preservation. Repeat offline and with a read-only installation directory. Test save failure, modal task editor, active work timer, click-through and hidden robot via tray menu. Test manual executable rollback with disposable data.
- The update uses HTTPS and GitHub-provided digest, not publisher code signing. Protect repository access with 2FA, review changes, restrict release permissions and consider Authenticode before distributing broadly.

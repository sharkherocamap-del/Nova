# V3.0.2 verification

Source release candidate based on V3.0.1 RC2. Windows compilation, console tests, GitHub Actions execution, API integration and installation/restart not executed in this environment. The included workflow is the route to actual Windows build verification. Eight new logic assertions cover version ordering, tag parsing, repository and asset validation, and digest format. Existing WPF UI and renderer are retained; a robot Update badge and tray/context commands are added. No credentials required for public releases. Update only replaces NOVA.exe, preserving other installation files and local data. Previous executable retained; no automatic rollback for a later startup crash. See GITHUB_SETUP.md for acceptance tests.

Local structural validation: C# delimiters, XML and YAML parsing passed. These checks are not compilation.

# Client UI update

The Client login/register and Agent dashboard were updated to avoid clipped or overlapping labels.

## What changed

- Replaced fixed pixel placement with nested WinForms `TableLayoutPanel` layouts.
- Login/register content uses a scrollable right-side panel so fields and buttons remain reachable on shorter screens.
- Server host and TCP port fields resize with the window.
- Login and registration forms use consistent field captions, input heights, spacing, and button sizing.
- Agent dashboard KPI cards resize evenly across the available width.
- Network information is arranged in a 3-column by 2-row grid instead of a single long horizontal strip.
- Chart and TCP/UDP connection table share a responsive two-column layout.
- DataGridView headers/cells do not wrap into overlapping rows and can scroll when endpoint strings are long.
- Long host names, Device IDs, traffic strings, and connection status text use ellipsis where appropriate.
- Forms use DPI-aware autoscaling and size themselves against the current display's working area.

## Files changed

- `src/NetworkMonitor.Client/UI/LoginForm.cs`
- `src/NetworkMonitor.Client/UI/AgentSessionForm.cs`
- `README.md`

## Build note

Build and run on Windows with the .NET 8 Windows Desktop workload installed. The current source-editing environment does not include `dotnet`/MSBuild, so a real WinForms render and compile could not be performed here.

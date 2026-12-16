# Client UI Layout Fix (v2)

## Symptom
The connection/login screen showed the content cards at roughly 200 px wide while the right side of the window remained empty. The server address, port, tab captions, labels, inputs, status text and footer were consequently clipped or displayed with ellipses.

## Root cause
The main content `TableLayoutPanel` and the per-tab layout tables were configured with `AutoSize = true` while also being hosted in a scrolling panel/tab page. WinForms calculated their preferred width from the child controls instead of the full available width. The scroll panel therefore did not stretch the content to the right-hand column.

## Fix
- Main login content table now uses `Dock = DockStyle.Top`, `AutoSize = false`, and a height matching its defined rows. Docking makes it take the available width of the scroll panel while preserving vertical scrolling.
- Login and registration tab layouts now use `Dock = DockStyle.Fill` and `AutoSize = false`, so the percent-width column expands to the full TabPage width.
- Removed the manual width calculation that forced a minimum width and could conflict with WinForms AutoScroll/DPI layout.
- Kept the two-column branded layout and the existing authentication/network logic unchanged.

## Verification
- Inspected the revised layout definitions and confirmed the parent/child docking relationships and row heights are consistent.
- The project targets `net8.0-windows` with WinForms. A Windows/.NET build and visual runtime check are still required; this environment does not have the .NET SDK or MSBuild installed.

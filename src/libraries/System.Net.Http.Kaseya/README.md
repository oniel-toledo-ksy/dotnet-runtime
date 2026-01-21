# System.Net.Http.Kaseya

This folder contains a parallel HTTP handler stack built as a **separate assembly** from the inbox `System.Net.Http` library.

Notes / intended direction:
- Current target is `net8.0` on Windows for initial bring-up.
- Future: expand to Linux/macOS and additional TFMs (e.g., `netstandard` / `net10.0`).
- Goal is to keep changes isolated to this project and not modify the existing `System.Net.Http` handler stack.

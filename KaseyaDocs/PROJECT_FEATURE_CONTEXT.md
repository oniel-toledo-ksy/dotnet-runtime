# OpenSSL-based HTTP Handler for dot net/runtime (v8.0.21) — Project Context
Note to AI Agents: this file contains context for the work and desired changes to be done. Use this as a reference for why certain questions and decisions are being taken.

## Repository Baseline
- Forking `dotnet/runtime` at tag **v8.0.21** with derived branch from that.
- Goal is to add new functionality **without modifying existing** `SocketsHttpHandler`, `SslStream`, or any existing TLS stream creation logic in the repo.
- Existing `System.Net.Http` implementation must remain intact and build as-is.

## High-Level Goal
Implement a parallel HTTP handler stack that utilizes the implementation provided in this dotnet runtime v8.0.21 fork and mirrors the behavior of `SocketsHttpHandler` but uses a custom OpenSSL-backed TLS provider.

### Custom TLS Provider
- Provider name: **OFMI**
- OFMI is a .NET wrapper around a **bundled OpenSSL build**.
- OFMI replaces the role of `SslStream` in the new handler stack.

## Required New Components
1. **`OpenSslStream`**
   - A new `Stream`-derived type.
   - Acts as the TLS stream wrapper using OFMI/OpenSSL.
   - Does *not* need to mimic `SslStream` API; only needs to behave correctly as a `Stream`.

2. **`OpenSslHttpHandler`**
   - A new handler implementation that is derived from **`HttpMessageHandler`** (must be usable with `HttpClient`).
   - Fundamental logic should remain similar to `SocketsHttpHandler`, but TLS handshake/encryption should go through `OpenSslStream` (OFMI).
   - At minimum, should expose these configuration property parameters from `SocketsHttpHandler`:\
     - `MaxConnectionsPerServer`
     - `PooledConnectionIdleTimeout`
     - `PooledConnectionLifetime`
     - `Proxy`
     - `UseProxy`
     - `AllowAutoRedirect`
   - Publically exposed class stub should look something like this: `public class OpenSslHttpHandler: HttpMessageHandler`

3. **Parallel Source Tree**
   - Implemented as copies of the necessary `System.Net.Http` sources, adjusted to use `OpenSslStream`.
   - No edits to the original handler stack. Changes must be self-contained.

## Build/Assembly Strategy
### Chosen Approach: Option A (Primary)
- New functionality will be contained as a new assembly within the `src/libraries/System.Net.Http.Kaseya` project folder.
- Copy required files into this new project and modify freely.
- The external consumer application will continue to reference the stock `System.Net.Http.dll` from the runtime and additionally references this new assembly.
- New assembly's namespace will be `System.Net.Http.Kaseya`
- The new `System.Net.Http.Kaseya` assembly will not be referenced or used by any other part of this dotnet/run time repository. It will only be referenced and used by external consumers as a depedency import.
- These changes are forked from the .NET Runtime repository but are not intended to be be internal and will not be pushed as a Pull Request to the public .NET Runtime repository.
- Building the `System.Net.Http.Kaseya` should occur separate from the rest of the .NET runtime build (via `build.cmd`) to save time. A separate build command should be created for this specific assembly.

### Possible Future Alternative: Option B (If Footprint Stays Small)
- New project links unmodified source files from `System.Net.Http`.
- Any file requiring modifications is copied locally into the new project.
- This is only considered if the number of touched files remains small/stable.

## Platform/Feature Expectations
- Target platforms: **Windows, Linux, macOS**.
- OpenSSL bundling/native interop details are assumed handled separately; `OpenSslStream` will be plugged with working OS support.
- HTTP/2 support is required **eventually**, but can be added later.
  - (Implementation should not block initial HTTP/1.1 functionality.)
- TLS requirements:
  - Support **SNI**
  - Support server/client certificate checks
  - **No custom certificate validation callback** requirement
- API compatibility with `SocketsHttpHandler` is desirable long-term but not required initially; correctness and isolation take priority.

## Non-Goals / Constraints
- Do not wrap or modify existing runtime `SocketsHttpHandler` internals in place.
- Do not change existing `System.Net.Http.dll` output or replace it.
- Keep changes isolated to new files/folders/projects that build a separate assembly.

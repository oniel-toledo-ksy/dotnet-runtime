# Tasks

## Summary
Use the PROJECT_FEATURE_CONTEXT.md (C:\Code\dotnet-runtime-fork\KaseyaDocs\PROJECT_FEATURE_CONTEXT.md) for reference in these Task Listings.

## Task Listing

- [x] 0.0 Base `System.Net.Http.Kaseya` assembly creation
  - [x] 0.1 Create a base project folder in /src/libraries/ called `System.Net.Http.Kaseya`.
  - [x] 0.2 Add sample test files to ensure the project can run tests correctly
  - [x] 0.3 Generate a build command file that generates an assembly from this created project folder.
  - [x] 0.4 Ensure the project builds properly and tests build runs work
- [ ] 2.0 Make copy/clone of `SocketsHttpHandler` implementation and all internal dependencies over to `System.Net.Http.Kaseya`
  - [x] 2.1 Copy all files from `System.Net.Http` needed for the `SocketsHttpHandler` copy in the new `System.Net.Http.Kaseya` assembly. Start from the call path of SocketsHttpHandler.SendAsync. Identify the minimum set of types you must bring over to get HTTP/1.1 working: connection pooling / connection creation; request write + response parse; proxy/auth plumbing (optional at first); decompression/cookies/redirect handling (optional at first); Copy those files into your new project under a distinct folder hierarchy.
  - [x] 2.2 Update the namespace and import references for the files you brought into `System.Net.Http.Kaseya`
  - [x] 2.3 Verify what you've brought over and that there are no reference, import, or mapping errors
  - [x] 2.4 Review the changes once more and verify no issues exist. The goal here is to have a working clone of the SocketsHttpHandler stack which will be modified later.
  - [x] 2.5 Validate basic scenarios:
    - [x] direct HTTPS GET
    - [x] HTTP (no TLS)
    - [x] large response bodies / chunked responses
    - [x] cancellation and timeouts
    - [x] connection reuse (keep-alive)
  - [x] 2.6 Compile the project using the created script from task 1 (build-kaseya-http.ps1), run it all in debug mode. Don't build the dotnet build (build.cmd)
  - [ ] 2.5 Validate basic scenarios:
    - [ ] direct HTTPS GET
    - [ ] HTTP (no TLS)
    - [ ] large response bodies / chunked responses
    - [ ] cancellation and timeouts
    - [ ] connection reuse (keep-alive)
  - [ ] 2.6 Compile the project using the created script from task 1 (build-kaseya-http.ps1), run it all in debug mode. Don't build the dotnet build (build.cmd)

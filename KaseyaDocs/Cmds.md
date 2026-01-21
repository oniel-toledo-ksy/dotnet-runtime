
Build whole repo needed for test runs
.\build.cmd -subset clr+libs+libs.tests -test -rc Release -c Debug -arch x64

Alternatives
Option 1 (best “inner loop”): run the library Test target
This is the recommended way to build + run tests for a single library: run the Test MSBuild target from that library’s test folder.
cd C:\Code\dotnet-runtime-fork\src\libraries\System.Net.Http.Kaseya\tests
..\..\..\..\dotnet.cmd build /t:Test -c Debug

Option 2: build only what’s needed to create the testhost dotnet
Build the “pretest” subset (the thing that creates that local layout) and then run your tests:
cd C:\Code\dotnet-runtime-fork
.\build.cmd -subset libs.pretest -rc Debug -c Debug -arch x64

----

Build the System.Net.Http.Kaseya assembly:
powershell -NoProfile -ExecutionPolicy Bypass -File "C:\Code\dotnet-runtime-fork\build-kaseya-http.ps1" -Test -Configuration Debug -Verbosity minimal

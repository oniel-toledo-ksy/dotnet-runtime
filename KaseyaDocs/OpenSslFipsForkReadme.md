Command to build all projects in libraries
`.\build.cmd -subset libs`

Command to build single projects
`.\dotnet.cmd build .\src\libraries\System.Net.Http\src\System.Net.Http.csproj -c Debug`
for tests...
`.\dotnet.cmd build .\src\libraries\System.Net.Http\tests\System.Net.Http.Tests.csproj -c Debug`

Build the CoreCLR
`.\build.cmd -subset clr.runtime -rc Release`


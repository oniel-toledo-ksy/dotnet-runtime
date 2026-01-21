[CmdletBinding()]
param(
    [ValidateSet('Debug', 'Release')]
    [string]$Configuration = 'Release',

    # Run tests after building (builds/tests ONLY System.Net.Http.Kaseya)
    [switch]$Test,

    # Skip restore (assumes packages already restored)
    [switch]$NoRestore,

    # For -Test: skip building (assumes the test project was already built)
    [switch]$NoBuild,

    [ValidateSet('quiet', 'minimal', 'normal', 'detailed', 'diagnostic')]
    [string]$Verbosity = 'minimal'
)

$ErrorActionPreference = 'Stop'

$repoRoot = Split-Path -Parent $MyInvocation.MyCommand.Path

$dotnetCmd = Join-Path $repoRoot 'dotnet.cmd'
$dotnet = if (Test-Path $dotnetCmd) { $dotnetCmd } else { 'dotnet' }

$libraryProject = Join-Path $repoRoot 'src\libraries\System.Net.Http.Kaseya\src\System.Net.Http.Kaseya.csproj'
$testProject = Join-Path $repoRoot 'src\libraries\System.Net.Http.Kaseya\tests\System.Net.Http.Kaseya.Tests.csproj'

if (!(Test-Path $libraryProject))
{
    throw "Library project not found: $libraryProject"
}

Write-Host "Building System.Net.Http.Kaseya ($Configuration)" -ForegroundColor Cyan
$buildArgs = @('build', $libraryProject, '-c', $Configuration, '-v', $Verbosity)
if ($NoRestore) { $buildArgs += '--no-restore' }

& $dotnet @buildArgs
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

if ($Test)
{
    if (!(Test-Path $testProject))
    {
        throw "Test project not found: $testProject"
    }

    Write-Host "Running System.Net.Http.Kaseya tests ($Configuration)" -ForegroundColor Cyan
    $testArgs = @('test', $testProject, '-c', $Configuration, '-v', $Verbosity)
    if ($NoRestore) { $testArgs += '--no-restore' }
    if ($NoBuild) { $testArgs += '--no-build' }

    & $dotnet @testArgs
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
}

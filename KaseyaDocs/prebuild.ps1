@REM Prebuild script for getting .net to build properly

@REM Create a temporary directory and set TEMP and TMP environment variables
New-Item -ItemType Directory -Force C:\temp | Out-Null
$env:TEMP = "C:\temp"
$env:TMP  = "C:\temp"

@REM Optional - remove previous build output
Remove-Item -Recurse -Force .\artifacts\obj\native\* -ErrorAction SilentlyContinue

@REM build just the debug subset of libraries
@REM .\build.cmd -subset libs

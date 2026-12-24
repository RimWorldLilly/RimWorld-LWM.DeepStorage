@echo off
setlocal EnableExtensions

pushd "%~dp0"

set "PROJECT=Source\LWM.DeepStorage.csproj"
set "GAME_ROOT=%~dp0..\.."
set "HARMONY_PATH=%GAME_ROOT%\..\..\workshop\content\294100\2009463077\1.7\Assemblies\0Harmony.dll"

if not exist "%PROJECT%" (
    echo ERROR: Project file not found: %PROJECT%
    popd
    exit /b 1
)

for /f "tokens=1 delims=." %%V in ('dotnet --version 2^>nul') do set "SDK_MAJOR=%%V"
if not defined SDK_MAJOR (
    echo ERROR: .NET SDK is not installed or dotnet is not available.
    popd
    exit /b 1
)
if %SDK_MAJOR% LSS 10 (
    echo ERROR: .NET SDK 10 or newer is required. Detected SDK major version: %SDK_MAJOR%.
    popd
    exit /b 1
)

if not exist "%GAME_ROOT%\Assembly-CSharp.dll" (
    echo ERROR: RimWorld 1.7 Assembly-CSharp.dll not found at "%GAME_ROOT%".
    popd
    exit /b 1
)
if not exist "%GAME_ROOT%\UnityStubs.dll" (
    echo ERROR: RimWorld 1.7 UnityStubs.dll not found at "%GAME_ROOT%".
    popd
    exit /b 1
)
if not exist "%HARMONY_PATH%" (
    echo ERROR: Harmony 3.0 for RimWorld 1.7 not found at "%HARMONY_PATH%".
    popd
    exit /b 1
)
if not exist "Assemblies\IHoldMultipleThings.dll" (
    echo ERROR: Required IHoldMultipleThings.dll is missing from Assemblies.
    popd
    exit /b 1
)

dotnet build "%PROJECT%" --configuration Release --nologo
set "BUILD_RESULT=%ERRORLEVEL%"

if not "%BUILD_RESULT%"=="0" (
    echo BUILD FAILED.
    popd
    exit /b %BUILD_RESULT%
)

if not exist "Assemblies\LWM.DeepStorage.dll" (
    echo ERROR: Build completed but Assemblies\LWM.DeepStorage.dll was not produced.
    popd
    exit /b 1
)

echo BUILD SUCCEEDED.
popd
exit /b 0

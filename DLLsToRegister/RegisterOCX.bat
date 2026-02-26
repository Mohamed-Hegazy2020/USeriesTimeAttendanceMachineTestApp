@echo off
echo Registering biometric SDK files...

REM Set the folder where your files are located
set SDKPath=C:\Program Files\USeriesDeviceTestApp\DLLsToRegister

REM Check if 64-bit Windows
if exist "%SystemRoot%\SysWOW64\regsvr32.exe" (
    echo 64-bit Windows detected
    "%SystemRoot%\SysWOW64\regsvr32.exe" "%SDKPath%\FP_CLOCK.ocx"
    "%SystemRoot%\SysWOW64\regsvr32.exe" "%SDKPath%\TMPCCOMM.dll"
    "%SystemRoot%\SysWOW64\regsvr32.exe" "%SDKPath%\CH375DLL.dll"
) else (
    echo 32-bit Windows detected
    "%SystemRoot%\System32\regsvr32.exe" "%SDKPath%\FP_CLOCK.ocx"
    "%SystemRoot%\System32\regsvr32.exe" "%SDKPath%\TMPCCOMM.dll"
    "%SystemRoot%\System32\regsvr32.exe" "%SDKPath%\CH375DLL.dll"
)

echo Done.
pause

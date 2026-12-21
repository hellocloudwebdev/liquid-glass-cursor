@echo off
title Build Standalone Windows .EXE Installers
set "ROOT=%~dp0.."
set "DIST=%ROOT%\dist"
if not exist "%DIST%" mkdir "%DIST%"

set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"

if not exist "%CSC%" (
    echo ERROR: Built-in .NET C# compiler (csc.exe) not found.
    pause
    exit /b 1
)

echo Compiling AppleLiquidGlassArrow-Setup.exe ...
"%CSC%" /nologo /target:winexe /optimize+ /out:"%DIST%\AppleLiquidGlassArrow-Setup.exe" /resource:"%ROOT%\assets\Arrow.cur",Arrow.cur /reference:System.Windows.Forms.dll "%~dp0Setup.cs"

echo Compiling AppleLiquidGlassArrow-Uninstall.exe ...
"%CSC%" /nologo /target:winexe /optimize+ /out:"%DIST%\AppleLiquidGlassArrow-Uninstall.exe" /reference:System.Windows.Forms.dll "%~dp0Uninstall.cs"

echo.
if exist "%DIST%\AppleLiquidGlassArrow-Setup.exe" (
    echo SUCCESS! Built standalone executables in:
    echo   %DIST%\AppleLiquidGlassArrow-Setup.exe
    echo   %DIST%\AppleLiquidGlassArrow-Uninstall.exe
) else (
    echo Build failed.
)
pause

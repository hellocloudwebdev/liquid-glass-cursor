$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
$dest = Join-Path $env:LOCALAPPDATA 'AppleLiquidGlassCursor'
if (-not (Test-Path $dest)) { New-Item -ItemType Directory -Path $dest -Force | Out-Null }

$arrowDest = Join-Path $dest 'Arrow.cur'
Copy-Item -Path (Join-Path $root 'assets\Arrow.cur') -Destination $arrowDest -Force

$reg = 'HKCU:\Control Panel\Cursors'
$others = @('Help','AppStarting','Wait','Crosshair','IBeam','NWPen','No','SizeNS','SizeWE','SizeNWSE','SizeNESW','SizeAll','UpArrow','Hand')

Set-ItemProperty -Path $reg -Name '(Default)' -Value 'Apple Liquid Glass (Arrow Only)'
Set-ItemProperty -Path $reg -Name 'Scheme Source' -Value 1 -Type DWord
Set-ItemProperty -Path $reg -Name 'Arrow' -Value $arrowDest
foreach ($k in $others) { Set-ItemProperty -Path $reg -Name $k -Value '' }

$schemesReg = Join-Path $reg 'Schemes'
if (-not (Test-Path $schemesReg)) { New-Item -Path $schemesReg -Force | Out-Null }
Set-ItemProperty -Path $schemesReg -Name 'Apple Liquid Glass (Arrow Only)' -Value ($arrowDest + (',' * 14))

Add-Type -TypeDefinition @"
using System;
using System.Runtime.InteropServices;
public class CurRefresh {
    [DllImport("user32.dll", SetLastError = true)]
    public static extern bool SystemParametersInfo(uint uiAction, uint uiParam, IntPtr pvParam, uint fWinIni);
}
"@
[CurRefresh]::SystemParametersInfo(0x0057, 0, [IntPtr]::Zero, 3) | Out-Null
Write-Host "Apple Liquid Glass Arrow applied! All other cursors remain Windows Default." -ForegroundColor Cyan

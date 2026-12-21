$ErrorActionPreference = 'SilentlyContinue'
$reg = 'HKCU:\Control Panel\Cursors'
$names = @('Arrow','Help','AppStarting','Wait','Crosshair','IBeam','NWPen','No','SizeNS','SizeWE','SizeNWSE','SizeNESW','SizeAll','UpArrow','Hand')

Set-ItemProperty -Path $reg -Name '(Default)' -Value ''
Set-ItemProperty -Path $reg -Name 'Scheme Source' -Value 0 -Type DWord
foreach ($n in $names) { Set-ItemProperty -Path $reg -Name $n -Value '' }
Remove-ItemProperty -Path (Join-Path $reg 'Schemes') -Name 'Apple Liquid Glass (Arrow Only)' -ErrorAction SilentlyContinue

Add-Type -TypeDefinition @"
using System;
using System.Runtime.InteropServices;
public class CurRefresh {
    [DllImport("user32.dll", SetLastError = true)]
    public static extern bool SystemParametersInfo(uint uiAction, uint uiParam, IntPtr pvParam, uint fWinIni);
}
"@
[CurRefresh]::SystemParametersInfo(0x0057, 0, [IntPtr]::Zero, 3) | Out-Null

$dest = Join-Path $env:LOCALAPPDATA 'AppleLiquidGlassCursor'
if (Test-Path $dest) { Remove-Item -Path $dest -Recurse -Force }
Write-Host "Windows Default cursors restored!" -ForegroundColor Green

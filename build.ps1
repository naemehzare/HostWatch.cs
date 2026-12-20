$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
$csc = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if (!(Test-Path $csc)) { $csc = "$env:WINDIR\Microsoft.NET\Framework\v4.0.30319\csc.exe" }
& $csc /nologo /target:winexe /platform:anycpu /optimize+ /out:HostWatch.exe /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /codepage:65001 HostWatch.cs Detector.cs MetricTile.cs MetricBand.cs
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }

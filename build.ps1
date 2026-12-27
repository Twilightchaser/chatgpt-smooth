$ErrorActionPreference = 'Stop'
$fw = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319'
$wpf = Join-Path $fw 'WPF'
$out = Join-Path $PSScriptRoot 'ChatGPT-Smooth.exe'
$src = Join-Path $PSScriptRoot 'Smooth.cs'
& (Join-Path $fw 'csc.exe') /nologo /unsafe /optimize+ /target:winexe /out:$out /r:"$wpf\PresentationCore.dll" /r:"$wpf\WindowsBase.dll" /r:"$fw\System.Windows.Forms.dll" /r:"$fw\System.Drawing.dll" $src
if($LASTEXITCODE -ne 0){throw 'Compilation failed'}

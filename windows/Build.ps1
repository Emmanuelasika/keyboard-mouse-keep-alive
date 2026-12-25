param([switch]$Test)
$ErrorActionPreference='Stop'
Push-Location -LiteralPath $PSScriptRoot
try {
    $framework=Join-Path $env:SystemRoot 'Microsoft.NET\Framework64\v4.0.30319'
    $compiler=Join-Path $framework 'csc.exe'
    $refs=@('/r:System.Management.dll')
    foreach ($assembly in 'System.Runtime.WindowsRuntime','System.Runtime','System.Runtime.InteropServices.WindowsRuntime','System.Threading.Tasks') {
        $refs+="/r:$framework\$assembly.dll"
    }
    $refs+=Get-ChildItem "$env:SystemRoot\System32\WinMetadata\*.winmd" | ForEach-Object { "/r:$($_.FullName)" }
    $refs+=@("WindowsBase","PresentationCore","PresentationFramework") | ForEach-Object { "/r:$framework\WPF\$_.dll" }
    $refs+="/r:$framework\System.Xaml.dll"
    $flags=@('/nologo','/optimize+','/platform:x64','/win32icon:..\docs\icon.ico','/resource:View.xaml,View.xaml','/resource:..\docs\icon.png,Icon.png')
    $sources=@('Radio.cs','Engine.cs','App.cs','Program.cs')
    & $compiler @flags @refs /target:winexe /out:WakePair.exe @sources
    if($LASTEXITCODE){throw 'WakePair build failed'}
    if ($Test) {
        & $compiler @flags @refs /target:exe /main:Verify /out:Verify.exe @sources Verify.cs
        if($LASTEXITCODE){throw 'Test build failed'}
        & .\Verify.exe
        if($LASTEXITCODE){throw 'Verification failed'}
    }
} finally { Pop-Location }

$ErrorActionPreference = 'Stop'
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$exe = Join-Path $env:TEMP ("IronWall-" + [guid]::NewGuid() + ".exe")
try {
    & $compiler /nologo /warnaserror "/out:$exe" "$PSScriptRoot\..\source\GestureState.cs" "$PSScriptRoot\GestureTests.cs"
    if ($LASTEXITCODE) { throw 'Compilation failed' }
    & $exe
    if ($LASTEXITCODE) { throw 'Gesture tests failed' }
} finally {
    if (Test-Path -LiteralPath $exe) { Remove-Item -LiteralPath $exe }
}

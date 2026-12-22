# handy-windows-hook

A 6 KB Windows shim for [Handy](https://github.com/cjpais/Handy)'s transcription hook. It runs a script without opening a console window.

## Install

Paste this into PowerShell. It installs the extensionless executable and this README in Handy's hooks folder. No administrator access or execution policy changes are needed.

```powershell
& {
    $ErrorActionPreference = 'Stop'
    $dir = Join-Path $env:APPDATA 'com.pais.handy\hooks'
    $url = 'https://raw.githubusercontent.com/travis-mcdevitt/handy-windows-hook/v0.1.0'
    New-Item -ItemType Directory -Force -Path $dir | Out-Null
    $hook = Join-Path $dir 'transcription'
    if (Test-Path -LiteralPath $hook) { throw "A transcription hook already exists: $hook" }
    $tmp = [IO.Path]::GetTempFileName()
    try {
        Invoke-WebRequest "$url/transcription" -UseBasicParsing -OutFile $tmp
        if ((Get-FileHash $tmp -Algorithm SHA256).Hash -ne 'CDDFEC1DB5E1567AAE095BE93AEE33278BACB22475CB4291B3B7D874B764743E') {
            throw 'Hook checksum mismatch.'
        }
        $readme = Join-Path $dir 'README.md'
        if (-not (Test-Path -LiteralPath $readme)) {
            Invoke-WebRequest "$url/README.md" -UseBasicParsing -OutFile $readme
        }
        Move-Item -LiteralPath $tmp -Destination $hook
    } finally {
        if (Test-Path -LiteralPath $tmp) { Remove-Item -LiteralPath $tmp }
    }
}
```

## Write a hook

Create `transcription.ps1` or `transcription.cmd` in the same folder. PowerShell takes precedence if both exist.

The script reads the transcript from stdin and writes the replacement to stdout (UTF-8). With no script, the text passes through unchanged. A failed or timed-out script returns an error to Handy, which uses the original text.

For example, [this PowerShell script](https://github.com/travis-mcdevitt/handy-windows-hook/blob/v0.1.0/examples/transcription.ps1) adds 🎙️ before each transcription. Save it as `transcription.ps1` in the hooks folder.

The shim respects your Windows PowerShell execution policy; it never changes it or bypasses it. If a trusted downloaded script is blocked under RemoteSigned, review it before using `Unblock-File` on that file. If scripts are disabled, use a CMD hook or choose an appropriate PowerShell policy yourself. [PowerShell execution policies](https://learn.microsoft.com/en-us/powershell/module/microsoft.powershell.core/about/about_execution_policies).

To uninstall, remove the extensionless `transcription` file. Keep your scripts if you want to reuse them.

## Build

From Windows PowerShell in the repo:

```powershell
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /platform:anycpu /optimize+ /out:transcription.exe Hook.cs
Rename-Item transcription.exe transcription
python test.py
```

Tested on Windows x64 with Handy 0.10.3's hook contract. ARM64 not tested.

Thanks to [rossdonald](https://github.com/cjpais/Handy/discussions/2715#discussioncomment-20616542) for the extensionless GUI executable approach.

# handy-windows-hook

Run [Handy](https://github.com/cjpais/Handy) transcription hooks on Windows with a 6 KB executable. No console window.

## Install

Paste into PowerShell to install the shim and this README. Existing hooks are kept.

```powershell
& {
    $ErrorActionPreference = 'Stop'
    $dir = "$env:APPDATA\com.pais.handy\hooks"
    $url = 'https://raw.githubusercontent.com/travis-mcdevitt/handy-windows-hook/main'
    New-Item -ItemType Directory -Force $dir | Out-Null
    if (Test-Path "$dir\transcription") { throw 'A hook already exists.' }
    if (!(Test-Path "$dir\README.md")) { Invoke-WebRequest "$url/README.md" -UseBasicParsing -OutFile "$dir\README.md" }
    Invoke-WebRequest "$url/transcription" -UseBasicParsing -OutFile "$dir\transcription"
}
```

## Use

Create `transcription.ps1` or `transcription.cmd` in `%APPDATA%\com.pais.handy\hooks`. If both exist, PowerShell wins.

Read the transcript from stdin and return the new text on stdout (UTF-8). Without a script, the text passes through.

Try the [🎙️ microphone emoji example](https://github.com/travis-mcdevitt/handy-windows-hook/blob/v0.1.0/examples/transcription.ps1). Save it as `transcription.ps1`.

Your [PowerShell execution policy](https://learn.microsoft.com/en-us/powershell/module/microsoft.powershell.core/about/about_execution_policies) stays unchanged. If scripts are blocked, use a CMD hook or configure PowerShell yourself. Failed hooks leave the original text intact.

To uninstall, delete the extensionless `transcription` file.

<details>
<summary>Build and test</summary>

```powershell
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /platform:anycpu /optimize+ /out:transcription.exe Hook.cs
Rename-Item transcription.exe transcription
python test.py
```

Tested on Windows x64; ARM64 untested.

</details>

Thanks to [rossdonald](https://github.com/cjpais/Handy/discussions/2715#discussioncomment-20616542) for the idea.

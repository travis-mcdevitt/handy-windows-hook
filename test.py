"""Run on Windows with Python 3 after building transcription."""
import os
import pathlib
import shutil
import subprocess
import tempfile

data = "hello & world!\ncafé 😀".encode("utf-8")
with tempfile.TemporaryDirectory(prefix="handy & % test ! ") as tmp:
    root = pathlib.Path(tmp)
    exe = root / "transcription"
    shutil.copyfile(pathlib.Path(__file__).parent / "transcription", exe)
    env = dict(os.environ, PSExecutionPolicyPreference="RemoteSigned")

    def run(payload=data):
        return subprocess.run([str(exe)], input=payload, capture_output=True,
                              env=env, timeout=25)

    assert run().stdout == data and run().returncode == 0
    cmd = root / "transcription.cmd"
    cmd.write_bytes(b"@echo off\r\n@echo cmd-hook\r\n")
    r = run()
    assert r.returncode == 0 and r.stdout.strip() == b"cmd-hook", r
    ps = root / "transcription.ps1"
    shutil.copyfile(pathlib.Path(__file__).parent / "examples" / ps.name, ps)
    r = run()
    assert r.returncode == 0 and r.stdout == "🎙️ ".encode() + data, r
    r = run(b"")
    assert r.returncode == 0 and r.stdout == b"", r
    ps.write_text("exit 7", encoding="ascii")
    r = run()
    assert r.returncode == 7 and r.stdout == b"", r
    ps.unlink()
    r = run()
    assert r.returncode == 0 and r.stdout.strip() == b"cmd-hook", r
print("PASS: no hook, CMD fallback, PS precedence, Unicode, empty and errors")

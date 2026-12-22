using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;

internal static class Hook {
    private static int Main() {
        try {
            string dir = AppDomain.CurrentDomain.BaseDirectory;
            bool ps = File.Exists(Path.Combine(dir, "transcription.ps1"));
            bool cmd = File.Exists(Path.Combine(dir, "transcription.cmd"));
            using (var input = Console.OpenStandardInput())
            using (var output = Console.OpenStandardOutput()) {
                if (!ps && !cmd) {
                    input.CopyTo(output);
                    return 0;
                }
                string exe = Path.Combine(Environment.SystemDirectory,
                    ps ? @"WindowsPowerShell\v1.0\powershell.exe" : "cmd.exe");
                string args = ps
                    ? "-NoLogo -NoProfile -NonInteractive -File .\\transcription.ps1"
                    : "/d /v:off /s /c .\\transcription.cmd";
                var info = new ProcessStartInfo(exe, args) {
                    WorkingDirectory = dir, UseShellExecute = false, CreateNoWindow = true,
                    RedirectStandardInput = true, RedirectStandardOutput = true,
                    RedirectStandardError = true
                };
                using (var buffer = new MemoryStream())
                using (var p = Process.Start(info)) {
                    var send = Task.Run(() => {
                        try { input.CopyTo(p.StandardInput.BaseStream); }
                        finally { p.StandardInput.Close(); }
                    });
                    var receive = p.StandardOutput.BaseStream.CopyToAsync(buffer);
                    var errors = p.StandardError.BaseStream.CopyToAsync(Stream.Null);
                    if (!Task.WaitAll(new Task[] { send, receive, errors }, 20000)
                        || !p.WaitForExit(1000)) {
                        if (!p.HasExited) p.Kill();
                        return 1;
                    }
                    if (p.ExitCode != 0) return p.ExitCode;
                    buffer.Position = 0;
                    buffer.CopyTo(output);
                    output.Flush();
                    return 0;
                }
            }
        } catch { return 1; }
    }
}

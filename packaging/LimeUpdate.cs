// SPDX-License-Identifier: GPL-3.0-only
// Windows portable installer. Only the launcher may start an interactive update.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

internal static class LimeUpdate
{
    static readonly string Root = AppDomain.CurrentDomain.BaseDirectory;
    static readonly string ProgramFile = Path.Combine(Root, "polymc.exe");
    const string Releases = "https://github.com/howllC/PolyMC-Lime/releases/download/";
    static bool tr;
    static string Text(string turkish, string english) { return tr ? turkish : english; }

    [STAThread]
    static void Main(string[] args)
    {
        int pid;
        if (args.Length != 4 || !Regex.IsMatch(args[0], @"^v\d+\.\d+\.\d+\z") ||
            !Regex.IsMatch(args[1], @"^[a-f0-9]{64}\z") || !int.TryParse(args[2], out pid) ||
            !File.Exists(ProgramFile) || !File.Exists(Path.Combine(Root, "portable.txt"))) return;
        tr = args[3] == "tr";
        Application.EnableVisualStyles();
        using (var form = new Form {
            Text = "PolyMC Lime " + args[0], ClientSize = new Size(418, 104),
            StartPosition = FormStartPosition.CenterScreen, ControlBox = false,
            FormBorderStyle = FormBorderStyle.FixedDialog, BackColor = Color.FromArgb(35, 35, 41)
        })
        {
            var status = new Label { Left = 20, Top = 20, Width = 380, Height = 30,
                Font = new Font("Segoe UI", 11), ForeColor = Color.White,
                Text = Text("Güncelleme indiriliyor…", "Downloading update…") };
            var progress = new ProgressBar { Left = 20, Width = 378, Top = 63, Height = 12 };
            form.Controls.Add(status);
            form.Controls.Add(progress);
            form.Shown += async delegate {
                string stage = Path.Combine(Root, ".lime-stage-" + Guid.NewGuid().ToString("N"));
                try
                {
                    Directory.CreateDirectory(stage);
                    string zip = Path.Combine(stage, "release.zip");
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                    using (var web = new WebClient())
                    {
                        web.Headers["User-Agent"] = "PolyMC-Lime";
                        web.DownloadProgressChanged += delegate(object sender, DownloadProgressChangedEventArgs e) {
                            progress.Value = Math.Max(0, Math.Min(100, e.ProgressPercentage));
                        };
                        var url = new Uri(Releases + args[0] + "/PolyMC-Lime-Windows-x64.zip");
                        await web.DownloadFileTaskAsync(url, zip);
                    }
                    status.Text = Text("Paket doğrulanıyor…", "Checking package…");
                    await Task.Run(delegate {
                        Verify(zip, args[1]);
                        try
                        {
                            using (var launcher = Process.GetProcessById(pid))
                                if (!launcher.WaitForExit(30000))
                                    throw new IOException(Text("Önce PolyMC'yi kapat.", "Close PolyMC first."));
                        }
                        catch (ArgumentException) { /* The original process has already exited. */ }
                        Install(zip, Root, stage);
                    });
                    Process.Start(new ProcessStartInfo(ProgramFile) { WorkingDirectory = Root, UseShellExecute = false });
                }
                catch (Exception ex)
                {
                    MessageBox.Show(form, Text("Güncelleme tamamlanamadı.\n", "Update failed.\n") + ex.Message,
                        "PolyMC Lime", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                finally
                {
                    try { Directory.Delete(stage, true); } catch (IOException) {} catch (UnauthorizedAccessException) {}
                    form.Close();
                }
            };
            Application.Run(form);
        }
    }

    internal static void Verify(string zip, string expected)
    {
        using (var file = File.OpenRead(zip))
        using (var sha = SHA256.Create())
        {
            string value = BitConverter.ToString(sha.ComputeHash(file)).Replace("-", "").ToLowerInvariant();
            if (value != expected) throw new InvalidDataException("SHA-256 mismatch");
        }
    }

    // The archive never supplies paths to player data or custom configuration.
    static bool Allowed(string name)
    {
        if (name.Contains("..") || name.Contains("\\") || name.Contains(":") ||
            name.StartsWith("/") || name.Contains("//") || name.Contains("/./")) return false;
        return Regex.IsMatch(name,
          @"^(polymc\.exe|LimeUpdate\.exe|[A-Za-z0-9_.+-]+\.dll|qt\.conf|LICENSE|COPYING\.md|OKU\.txt|legacy-jar-security\.properties|jars/[\w.-]+\.jar|(platforms|styles|iconengines|generic|imageformats|networkinformation|tls)/[\w.-]+\.dll|licenses/[\w./+-]+)\z");
    }

    internal static void Install(string zip, string root, string stage)
    {
        var files = new List<string>();
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        string backup = Path.Combine(root, ".lime-backup-" + Guid.NewGuid().ToString("N"));
        long bytes = 0;
        using (var archive = ZipFile.OpenRead(zip))
        {
            foreach (var entry in archive.Entries)
            {
                if (!entry.FullName.StartsWith("PolyMC/", StringComparison.Ordinal)) throw new InvalidDataException();
                string name = entry.FullName.Substring(7);
                if (entry.Name == "" || name == "portable.txt" || name == "polymc.cfg" ||
                    name == "translations/mmc_tr.qm" || name == "translations/index_v2.json") continue;
                if (!Allowed(name) || !names.Add(name) || entry.Length > 512L * 1024 * 1024 ||
                    (bytes += entry.Length) > 1024L * 1024 * 1024) throw new InvalidDataException(name);
                string dest = Path.Combine(root, name);
                for (var dir = new FileInfo(dest).Directory; dir != null && dir.FullName.TrimEnd('\\') != root.TrimEnd('\\'); dir = dir.Parent)
                    if (dir.Exists && (dir.Attributes & FileAttributes.ReparsePoint) != 0) throw new IOException(name);
                string source = Path.Combine(stage, name);
                Directory.CreateDirectory(Path.GetDirectoryName(source));
                entry.ExtractToFile(source);
                files.Add(name);
            }
        }
        foreach (string required in new[] { "polymc.exe", "LimeUpdate.exe", "Qt6Core.dll", "platforms/qwindows.dll", "jars/NewLaunch.jar" })
            if (!names.Contains(required)) throw new InvalidDataException(required);
        files.Remove("polymc.exe");
        files.Add("polymc.exe");
        var installed = new List<string>();
        var saved = new List<string>();
        try
        {
            foreach (var name in files)
            {
                string dest = Path.Combine(root, name);
                string old = Path.Combine(backup, name);
                Directory.CreateDirectory(Path.GetDirectoryName(dest));
                if (File.Exists(dest))
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(old));
                    File.Move(dest, old);
                    saved.Add(name);
                }
                File.Move(Path.Combine(stage, name), dest);
                installed.Add(name);
            }
        }
        catch
        {
            foreach (var name in installed) File.Delete(Path.Combine(root, name));
            foreach (var name in saved) File.Move(Path.Combine(backup, name), Path.Combine(root, name));
            throw;
        }
    }
}

using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using Microsoft.Win32;

namespace TenrenDeploymentInstaller
{
    internal static class Updater
    {
        public static readonly string InstallDir =
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "tenrendp");

        public static void ExtractZip(string zipPath, string destDir)
        {
            if (!File.Exists(zipPath)) throw new FileNotFoundException("Zip not found", zipPath);
            if (Directory.Exists(destDir)) Directory.Delete(destDir, true);
            Directory.CreateDirectory(destDir);

            // Use Shell.Application COM (works on all Windows without .NET 4.5)
            Type shellType = Type.GetTypeFromProgID("Shell.Application");
            object shell   = Activator.CreateInstance(shellType);
            object zipNs   = shellType.InvokeMember("NameSpace",
                                 System.Reflection.BindingFlags.InvokeMethod, null, shell,
                                 new object[] { zipPath });
            object destNs  = shellType.InvokeMember("NameSpace",
                                 System.Reflection.BindingFlags.InvokeMethod, null, shell,
                                 new object[] { destDir });
            object items   = zipNs.GetType().InvokeMember("Items",
                                 System.Reflection.BindingFlags.InvokeMethod, null, zipNs, null);

            // 4=no progress dialog, 16=yes to all, 512=no new-folder confirm, 1024=no error UI
            destNs.GetType().InvokeMember("CopyHere",
                System.Reflection.BindingFlags.InvokeMethod, null, destNs,
                new object[] { items, 4 | 16 | 512 | 1024 });

            // CopyHere is async internally — poll until files appear
            int expected = (int)items.GetType().InvokeMember("Count",
                               System.Reflection.BindingFlags.GetProperty, null, items, null);
            int waited = 0;
            while (waited < 120000)
            {
                Thread.Sleep(300);
                waited += 300;
                try
                {
                    if (Directory.GetFiles(destDir, "*", SearchOption.AllDirectories).Length >= expected)
                        break;
                }
                catch { }
            }
            Thread.Sleep(300); // safety buffer
        }

        public static void SetChromeWin7Compat()
        {
            string chromePath = Path.Combine(InstallDir, "chrome.exe");
            const string keyPath = @"Software\Microsoft\Windows NT\CurrentVersion\AppCompatFlags\Layers";
            using (var key = Registry.CurrentUser.CreateSubKey(keyPath))
            {
                key.SetValue(chromePath, "~ WIN7RTM", RegistryValueKind.String);
            }
        }

        public static void CopyShortcuts()
        {
            string desktop = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            foreach (string name in new[] { "BI.lnk", "Nidin.lnk", "POS.lnk" })
            {
                string src = Path.Combine(InstallDir, name);
                if (File.Exists(src))
                    File.Copy(src, Path.Combine(desktop, name), true);
            }
        }

        public static void RunExtendBat()
        {
            string extendBat = Path.Combine(InstallDir, "extend.bat");
            if (!File.Exists(extendBat)) return;
            var psi = new ProcessStartInfo("cmd.exe", "/c \"" + extendBat + "\"")
            {
                WorkingDirectory  = InstallDir,
                CreateNoWindow    = true,
                UseShellExecute   = false
            };
            using (var p = Process.Start(psi)) { if (p != null) p.WaitForExit(); }
        }
    }
}
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using Microsoft.Win32;

namespace TenrenDeploymentInstaller
{
    internal static class Updater
    {
        public static readonly string InstallDir =
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "tenrendp");

        /// <summary>
        /// 解壓後的 GoogleChrome 子資料夾，實際檔案（chrome.exe、捷徑等）都在這層。
        /// </summary>
        public static readonly string ChromeDir =
            Path.Combine(InstallDir, "GoogleChrome");

        /// <summary>
        /// 偵測 Windows 主版號（從 registry 讀取，Win10/11 才有 CurrentMajorVersionNumber）。
        /// Win7 = 6.1 → 回傳 win7 下載網址；其餘視為 Win10/11。
        /// </summary>
        public static string GetDownloadUrl()
        {
            int major = Environment.OSVersion.Version.Major; // 預設值，manifest 已宣告 supportedOS
            try
            {
                using (RegistryKey k = Registry.LocalMachine.OpenSubKey(
                    @"SOFTWARE\Microsoft\Windows NT\CurrentVersion"))
                {
                    if (k != null)
                    {
                        // Win10/11 有 CurrentMajorVersionNumber (DWORD)
                        object majorVal = k.GetValue("CurrentMajorVersionNumber");
                        if (majorVal is int)
                            major = (int)majorVal;
                        else
                        {
                            // Win7/8 用 CurrentVersion 字串（格式 "6.1" / "6.2" / "6.3"）
                            string cv = k.GetValue("CurrentVersion") as string;
                            if (!string.IsNullOrEmpty(cv))
                            {
                                string[] parts = cv.Split('.');
                                if (parts.Length > 0) int.TryParse(parts[0], out major);
                            }
                        }
                    }
                }
            }
            catch { }

            return major <= 6
                ? "http://pos.tenren.com.tw:999/upload/tenrendp_win7.zip"
                : "http://pos.tenren.com.tw:999/upload/tenrendp_win10.zip";
        }

        /// <summary>
        /// 收集本機系統資訊，回傳 5 個字串項目（每項顯示 2 秒，共 10 秒）。
        /// </summary>
        public static string[] GetSystemInfo()
        {
            var items = new List<string>();

            // 1. 作業系統
            string os = ReadRegistryString(Registry.LocalMachine,
                @"SOFTWARE\Microsoft\Windows NT\CurrentVersion", "ProductName")
                ?? Environment.OSVersion.VersionString;
            items.Add("作業系統：" + os.Trim());

            // 2. CPU
            string cpu = ReadRegistryString(Registry.LocalMachine,
                @"HARDWARE\DESCRIPTION\System\CentralProcessor\0", "ProcessorNameString")
                ?? "無法讀取";
            items.Add("處理器：" + cpu.Trim());

            // 3. RAM
            ulong totalBytes = GetTotalPhysicalMemory();
            string ram = totalBytes > 0
                ? (totalBytes / 1073741824.0).ToString("F1") + " GB"
                : "無法讀取";
            items.Add("記憶體：" + ram);

            // 4. 系統磁碟割用空間
            try
            {
                string root = Path.GetPathRoot(
                    Environment.GetFolderPath(Environment.SpecialFolder.System));
                var drive = new DriveInfo(root);
                string free  = (drive.AvailableFreeSpace / 1073741824.0).ToString("F1");
                string total = (drive.TotalSize          / 1073741824.0).ToString("F1");
                items.Add("系統磁碟 " + root + "：可用 " + free + " GB / 共 " + total + " GB");
            }
            catch { items.Add("系統磁碟：讀取失敗"); }

            // 5. 電腦名稱
            items.Add("電腦名稱：" + Environment.MachineName);

            return items.ToArray();
        }

        private static string ReadRegistryString(RegistryKey hive, string subPath, string valueName)
        {
            try
            {
                using (RegistryKey k = hive.OpenSubKey(subPath))
                    if (k != null) return k.GetValue(valueName) as string;
            }
            catch { }
            return null;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct MEMORYSTATUSEX
        {
            public uint  dwLength;
            public uint  dwMemoryLoad;
            public ulong ullTotalPhys;
            public ulong ullAvailPhys;
            public ulong ullTotalPageFile;
            public ulong ullAvailPageFile;
            public ulong ullTotalVirtual;
            public ulong ullAvailVirtual;
            public ulong ullAvailExtendedVirtual;
        }

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool GlobalMemoryStatusEx(ref MEMORYSTATUSEX lpBuffer);

        private static ulong GetTotalPhysicalMemory()
        {
            try
            {
                var mem = new MEMORYSTATUSEX
                    { dwLength = (uint)Marshal.SizeOf(typeof(MEMORYSTATUSEX)) };
                if (GlobalMemoryStatusEx(ref mem)) return mem.ullTotalPhys;
            }
            catch { }
            return 0;
        }

        /// <summary>
        /// 將 sectigo_certs 資料夾內的憑證匯入本機憑證存放區。
        /// root_r46.crt  → Trusted Root Certification Authorities
        /// ca_dv_r36.crt → Intermediate Certification Authorities
        /// 已存在的憑證會自動略過。
        /// </summary>
        public static void ImportCertificates()
        {
            string certsDir = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "sectigo_certs");
            if (!Directory.Exists(certsDir)) return;

            // Root CA
            ImportCert(Path.Combine(certsDir, "root_r46.crt"), StoreName.Root);
            // Intermediate CA
            ImportCert(Path.Combine(certsDir, "ca_dv_r36.crt"), StoreName.CertificateAuthority);
        }

        private static void ImportCert(string certPath, StoreName storeName)
        {
            if (!File.Exists(certPath)) return;
            try
            {
                var cert = new X509Certificate2(certPath);
                var store = new X509Store(storeName, StoreLocation.LocalMachine);
                store.Open(OpenFlags.ReadWrite);
                store.Add(cert);
                store.Close();
            }
            catch { }
        }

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
            string chromePath = Path.Combine(ChromeDir, "chrome.exe");
            const string keyPath = @"Software\Microsoft\Windows NT\CurrentVersion\AppCompatFlags\Layers";
            using (var key = Registry.CurrentUser.CreateSubKey(keyPath))
            {
                key.SetValue(chromePath, "~ WIN7RTM", RegistryValueKind.String);
            }
        }

        public static void CopyShortcuts()
        {
            string desktop = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string chromePath = Path.Combine(ChromeDir, "chrome.exe");

            // ── 網址捷徑（用部署的 Chrome 開啟）──
            CreateShortcut(
                Path.Combine(desktop, "POS總部管理系統.lnk"),
                chromePath,
                "http://pos.tenren.com.tw:999/ -disable-background-networking",
                ChromeDir);

            CreateShortcut(
                Path.Combine(desktop, "BI二代.lnk"),
                chromePath,
                "https://bis.tenren.com.tw:666/ -disable-background-networking",
                ChromeDir);

            CreateShortcut(
                Path.Combine(desktop, "HR.lnk"),
                chromePath,
                "https://hrpm.tenren.com.tw/InfoPlug/SignIn.do -disable-background-networking",
                ChromeDir);

            CreateShortcut(
                Path.Combine(desktop, "你訂後台.lnk"),
                chromePath,
                "https://ecms.nidin.shop/ -disable-background-networking",
                ChromeDir);

            CreateShortcut(
                Path.Combine(desktop, "mytenren.lnk"),
                chromePath,
                "https://mytenren.net/ -disable-background-networking",
                ChromeDir);

            // ── Chrome 本身的捷徑 ──
            CreateShortcut(
                Path.Combine(desktop, "GoogleChrome.lnk"),
                chromePath,
                " -disable-background-networking",
                ChromeDir);
        }

        /// <summary>
        /// 透過 WScript.Shell COM 建立 .lnk 桌面捷徑（.NET 4.0 相容，不需額外參考）。
        /// </summary>
        private static void CreateShortcut(string lnkPath, string targetExe,
                                           string arguments, string workingDir)
        {
            try
            {
                Type wshType = Type.GetTypeFromProgID("WScript.Shell");
                if (wshType == null) return;
                object wsh = Activator.CreateInstance(wshType);

                object shortcut = wshType.InvokeMember("CreateShortcut",
                    BindingFlags.InvokeMethod, null, wsh, new object[] { lnkPath });

                Type scType = shortcut.GetType();
                scType.InvokeMember("TargetPath",
                    BindingFlags.SetProperty, null, shortcut, new object[] { targetExe });

                if (!string.IsNullOrEmpty(arguments))
                    scType.InvokeMember("Arguments",
                        BindingFlags.SetProperty, null, shortcut, new object[] { arguments });

                if (!string.IsNullOrEmpty(workingDir))
                    scType.InvokeMember("WorkingDirectory",
                        BindingFlags.SetProperty, null, shortcut, new object[] { workingDir });

                scType.InvokeMember("IconLocation",
                    BindingFlags.SetProperty, null, shortcut, new object[] { targetExe + ",0" });

                scType.InvokeMember("Save",
                    BindingFlags.InvokeMethod, null, shortcut, null);
            }
            catch { }
        }

        public static void RunExtendBat()
        {
            string extendBat = Path.Combine(ChromeDir, "extend.bat");
            if (!File.Exists(extendBat)) return;
            var psi = new ProcessStartInfo("cmd.exe", "/c \"" + extendBat + "\"")
            {
                WorkingDirectory  = ChromeDir,
                CreateNoWindow    = true,
                UseShellExecute   = false
            };
            using (var p = Process.Start(psi)) { if (p != null) p.WaitForExit(); }
        }

        /// <summary>
        /// 將部署的 Chrome 註冊為系統預設瀏覽器。
        /// 寫入 ProgId、URL 關聯（http/https）、檔案關聯（.htm/.html）、
        /// StartMenuInternet 用戶端、RegisteredApplications。
        /// </summary>
        public static void SetAsDefaultBrowser()
        {
            string chromePath = Path.Combine(ChromeDir, "chrome.exe");
            if (!File.Exists(chromePath)) return;

            string quoted = "\"" + chromePath + "\"";
            string openCmd = quoted + " -- \"%1\"";
            const string progId = "TenrenChromeHTML";

            try
            {
                // ── ProgId ──
                using (RegistryKey k = Registry.LocalMachine.CreateSubKey(@"SOFTWARE\Classes\" + progId))
                {
                    k.SetValue("", "Tenren Chrome HTML Document");
                    using (RegistryKey ico = k.CreateSubKey("DefaultIcon"))
                        ico.SetValue("", chromePath + ",0");
                    using (RegistryKey cmd = k.CreateSubKey(@"shell\open\command"))
                        cmd.SetValue("", openCmd);
                }

                // ── URL protocol handlers ──
                foreach (string proto in new[] { "http", "https" })
                {
                    using (RegistryKey k = Registry.LocalMachine.CreateSubKey(@"SOFTWARE\Classes\" + proto + @"\shell\open\command"))
                        k.SetValue("", openCmd);
                }

                // ── File associations ──
                foreach (string ext in new[] { ".htm", ".html" })
                {
                    using (RegistryKey k = Registry.LocalMachine.CreateSubKey(@"SOFTWARE\Classes\" + ext))
                        k.SetValue("", progId);
                }

                // ── StartMenuInternet client ──
                const string clientKey = @"SOFTWARE\Clients\StartMenuInternet\TenrenChrome";
                using (RegistryKey k = Registry.LocalMachine.CreateSubKey(clientKey))
                {
                    k.SetValue("", "Tenren Chrome");
                    using (RegistryKey cmd = k.CreateSubKey(@"shell\open\command"))
                        cmd.SetValue("", quoted);
                    using (RegistryKey cap = k.CreateSubKey("Capabilities"))
                    {
                        cap.SetValue("ApplicationName", "Tenren Chrome");
                        cap.SetValue("ApplicationDescription", "Tenren POS Chrome Browser");
                        using (RegistryKey url = cap.CreateSubKey("URLAssociations"))
                        {
                            url.SetValue("http", progId);
                            url.SetValue("https", progId);
                        }
                        using (RegistryKey fa = cap.CreateSubKey("FileAssociations"))
                        {
                            fa.SetValue(".htm", progId);
                            fa.SetValue(".html", progId);
                        }
                    }
                }

                // ── RegisteredApplications ──
                using (RegistryKey k = Registry.LocalMachine.CreateSubKey(@"SOFTWARE\RegisteredApplications"))
                    k.SetValue("TenrenChrome", clientKey + @"\Capabilities");
            }
            catch { }
        }

        /// <summary>
        /// 靜默解除安裝系統上的 Chrome 與 Firefox（背景執行，不顯示任何 UI）。
        /// 包含：(1) 正式安裝版（從 registry 找 uninstaller）
        ///        (2) 免安裝版（直接刪除固定路徑資料夾）
        /// 找不到或解除失敗時靜默略過，不影響主流程。
        /// </summary>
        public static void UninstallOldBrowsers()
        {
            // 先終止所有舊版瀏覽器程序，避免檔案鎖定無法刪除
            KillBrowserProcesses();

            // 正式安裝版
            SilentUninstallChrome();
            SilentUninstallFirefox();

            // 免安裝版（固定路徑）
            RemovePortableBrowsers();
        }

        // ─────────────────────────────────────────────
        //  免安裝版瀏覽器 — 已知固定路徑
        //  ★ 請依實際 POS 環境修改下方路徑 ★
        // ─────────────────────────────────────────────
        private static readonly string[] PortableBrowserPaths = new[]
        {
            // ── Chrome 免安裝版 ──
            @"C:\GoogleChrome",
            @"D:\GoogleChrome",
            // ── Firefox 免安裝版 ──
            @"C:\Firefox",
            @"D:\Firefox",
            // 若有其他路徑請加在此處，例如：
            // @"C:\Browser\Chrome",
        };

        /// <summary>
        /// 終止所有可能鎖住檔案的舊版瀏覽器程序。
        /// 只殺路徑不在我們 ChromeDir 底下的 chrome / firefox。
        /// </summary>
        private static void KillBrowserProcesses()
        {
            foreach (string procName in new[] { "chrome", "firefox" })
            {
                try
                {
                    foreach (Process p in Process.GetProcessesByName(procName))
                    {
                        try
                        {
                            // 保護我們自己部署的 Chrome — 不殺 ChromeDir 底下的程序
                            string mainModule = null;
                            try { mainModule = p.MainModule.FileName; } catch { }
                            if (mainModule != null &&
                                mainModule.StartsWith(ChromeDir, StringComparison.OrdinalIgnoreCase))
                                continue;

                            p.Kill();
                            p.WaitForExit(5000);
                        }
                        catch { }
                        finally { p.Dispose(); }
                    }
                }
                catch { }
            }
        }

        /// <summary>
        /// 刪除已知的免安裝版瀏覽器資料夾（含所有子目錄與檔案）。
        /// 同時清除桌面上可能殘留的舊捷徑。
        /// </summary>
        private static void RemovePortableBrowsers()
        {
            foreach (string dir in PortableBrowserPaths)
            {
                try
                {
                    if (Directory.Exists(dir))
                        Directory.Delete(dir, true);
                }
                catch { }
            }

            // 清除桌面可能殘留的舊版捷徑（與我們部署的 BI/Nidin/POS 不同名的舊捷徑）
            string desktop = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            foreach (string oldLnk in new[]
            {
                "Google Chrome.lnk", "Firefox.lnk", "Mozilla Firefox.lnk",
                // 舊版部署捷徑（改名前）
                "BI.lnk", "Nidin.lnk", "POS.lnk",
            })
            {
                try
                {
                    string path = Path.Combine(desktop, oldLnk);
                    if (File.Exists(path))
                        File.Delete(path);
                }
                catch { }
            }
        }

        private static void SilentUninstallChrome()
        {
            // Chrome 可能安裝在系統層（HKLM 64/32-bit）或使用者層（HKCU）
            string[] systemPaths = new[]
            {
                @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall",
                @"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall",
            };

            foreach (string path in systemPaths)
            {
                // 優先使用 QuietUninstallString（Chrome 官方靜默旗標，已含 --force-uninstall）
                string q = FindUninstallValue(Registry.LocalMachine, path, "Google Chrome", "QuietUninstallString");
                if (q != null) { RunUninstallCommand(q, null, 120); return; }

                string u = FindUninstallValue(Registry.LocalMachine, path, "Google Chrome", "UninstallString");
                if (u != null) { RunUninstallCommand(u, "--force-uninstall", 120); return; }
            }

            // 使用者層安裝
            const string hkcuPath = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall";
            string qcu = FindUninstallValue(Registry.CurrentUser, hkcuPath, "Google Chrome", "QuietUninstallString");
            if (qcu != null) { RunUninstallCommand(qcu, null, 120); return; }

            string ucu = FindUninstallValue(Registry.CurrentUser, hkcuPath, "Google Chrome", "UninstallString");
            if (ucu != null) { RunUninstallCommand(ucu, "--force-uninstall", 120); }
        }

        private static void SilentUninstallFirefox()
        {
            // Firefox NSIS 安裝程式支援 /S 旗標完全靜默解除
            string[] systemPaths = new[]
            {
                @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall",
                @"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall",
            };

            foreach (string path in systemPaths)
            {
                string u = FindUninstallValue(Registry.LocalMachine, path, "Mozilla Firefox", "UninstallString");
                if (u != null) { RunUninstallCommand(u, "/S", 120); return; }
            }

            string ucu = FindUninstallValue(Registry.CurrentUser,
                @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall", "Mozilla Firefox", "UninstallString");
            if (ucu != null) { RunUninstallCommand(ucu, "/S", 120); }
        }

        /// <summary>
        /// 在指定登錄路徑下逐一掃描子機碼，找出 DisplayName 開頭符合的應用程式，
        /// 回傳指定值名稱的字串；找不到回傳 null。
        /// </summary>
        private static string FindUninstallValue(RegistryKey hive, string subPath,
                                                  string displayNamePrefix, string valueName)
        {
            try
            {
                using (RegistryKey key = hive.OpenSubKey(subPath))
                {
                    if (key == null) return null;
                    foreach (string name in key.GetSubKeyNames())
                    {
                        using (RegistryKey sub = key.OpenSubKey(name))
                        {
                            if (sub == null) continue;
                            string dn = sub.GetValue("DisplayName") as string;
                            if (dn != null && dn.StartsWith(displayNamePrefix, StringComparison.OrdinalIgnoreCase))
                                return sub.GetValue(valueName) as string;
                        }
                    }
                }
            }
            catch { }
            return null;
        }

        /// <summary>
        /// 解析解除安裝命令字串（格式："exe路徑" 原始參數），
        /// 附加額外參數後以 CreateNoWindow 靜默啟動並等候完成。
        /// </summary>
        private static void RunUninstallCommand(string fullCommand, string extraArgs, int timeoutSeconds)
        {
            if (string.IsNullOrEmpty(fullCommand)) return;
            try
            {
                string exe, args;
                fullCommand = fullCommand.Trim();

                if (fullCommand.StartsWith("\""))
                {
                    int end = fullCommand.IndexOf('"', 1);
                    exe  = end > 0 ? fullCommand.Substring(1, end - 1) : fullCommand;
                    args = end > 0 ? fullCommand.Substring(end + 1).Trim() : string.Empty;
                }
                else
                {
                    int sp = fullCommand.IndexOf(' ');
                    exe  = sp > 0 ? fullCommand.Substring(0, sp) : fullCommand;
                    args = sp > 0 ? fullCommand.Substring(sp + 1).Trim() : string.Empty;
                }

                if (!string.IsNullOrEmpty(extraArgs))
                    args = (args + " " + extraArgs).Trim();

                if (!File.Exists(exe)) return;

                var psi = new ProcessStartInfo(exe, args)
                {
                    CreateNoWindow  = true,
                    UseShellExecute = false,
                };
                using (Process p = Process.Start(psi))
                {
                    if (p != null) p.WaitForExit(timeoutSeconds * 1000);
                }
            }
            catch { }
        }
    }
}
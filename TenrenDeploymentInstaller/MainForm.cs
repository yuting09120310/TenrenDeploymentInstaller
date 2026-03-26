using System;
using System.IO;
using System.Net;
using System.Threading;
using System.Windows.Forms;

namespace TenrenDeploymentInstaller
{
    public partial class MainForm : Form
    {

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            var t = new Thread(InstallThread);
            t.IsBackground = true;
            t.Start();
        }

        private void UpdateUI(string status, int progress)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<string, int>(UpdateUI), status, progress);
                return;
            }
            labelStatus.Text = status;
            if (progress >= 0)
            {
                progressBar.Value = progress > 100 ? 100 : progress;
                labelPercent.Text = (progress > 100 ? 100 : progress) + "%";
            }
        }

        private void SetSubtitle(string text)
        {
            if (InvokeRequired) { Invoke(new Action<string>(SetSubtitle), text); return; }
            labelAppName.Text = text;
        }

        private void InstallThread()
        {
            string appDataZip = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "tenrendp.zip");

            try
            {
                // ── 0. OS Detection ──
                string[] sysInfo = Updater.GetSystemInfo();
                foreach (string info in sysInfo)
                {
                    UpdateUI(info, 0);
                    Thread.Sleep(2000);
                }
                string downloadUrl = Updater.GetDownloadUrl();
                UpdateUI("偵測完成，正在匯入憑證...", 2);

                // ── 1. Import Certificates ──
                Updater.ImportCertificates();
                UpdateUI("憑證匯入完成，準備下載...", 5);

                // ── 2. Download ──
                UpdateUI("正在下載安裝套件...", 0);
                Exception downloadError = null;
                var mre = new ManualResetEvent(false);

                using (var client = new WebClient())
                {
                    client.DownloadProgressChanged += (s, e) =>
                        UpdateUI("正在下載安裝套件... " + e.ProgressPercentage + "%",
                                 (int)(e.ProgressPercentage * 0.70));

                    client.DownloadFileCompleted += (s, e) =>
                    {
                        downloadError = e.Error;
                        mre.Set();
                    };

                    client.DownloadFileAsync(new Uri(downloadUrl), appDataZip);
                    mre.WaitOne();
                }

                if (downloadError != null) throw downloadError;

                // ── 3. Uninstall old browsers (先清後裝) ──
                UpdateUI("正在移除舊版瀏覽器...", 72);
                Updater.UninstallOldBrowsers();

                // ── 4. Extract ──
                UpdateUI("正在解壓縮...", 76);
                Updater.ExtractZip(appDataZip, Updater.InstallDir);

                // ── 5. Chrome Win7 compat ──
                UpdateUI("正在設定相容性模式...", 82);
                Updater.SetChromeWin7Compat();

                // ── 6. Set default browser ──
                UpdateUI("正在設定預設瀏覽器...", 86);
                Updater.SetAsDefaultBrowser();

                // ── 7. Shortcuts ──
                UpdateUI("正在複製捷徑到桌面...", 90);
                Updater.CopyShortcuts();

                // ── 8. Extend ──
                UpdateUI("正在執行延伸設定...", 95);
                Updater.RunExtendBat();

                // ── Done ──
                UpdateUI("安裝完成！", 100);
                SetSubtitle("部署完成，即將關閉...");
                Thread.Sleep(1500);
                if (InvokeRequired) Invoke(new Action(this.Close)); else this.Close();
            }
            catch (Exception ex)
            {
                UpdateUI("安裝失敗：" + ex.Message, 0);
                SetSubtitle("請確認網路連線後重新執行。");
            }
        }
    }
}
using System;
using System.IO;
using System.Net;
using System.Threading;
using System.Windows.Forms;

namespace TenrenDeploymentInstaller
{
    public partial class MainForm : Form
    {
        private const string DownloadUrl = "http://pos.tenren.com.tw:999/upload/tenrendp.zip";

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
                // ── 1. Download ──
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

                    client.DownloadFileAsync(new Uri(DownloadUrl), appDataZip);
                    mre.WaitOne();
                }

                if (downloadError != null) throw downloadError;

                // ── 2. Extract ──
                UpdateUI("正在解壓縮...", 72);
                Updater.ExtractZip(appDataZip, Updater.InstallDir);

                // ── 3. Chrome Win7 compat ──
                UpdateUI("正在設定相容性模式...", 80);
                Updater.SetChromeWin7Compat();

                // ── 4. Shortcuts ──
                UpdateUI("正在複製捷徑到桌面...", 85);
                Updater.CopyShortcuts();

                // ── 4. Extend ──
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
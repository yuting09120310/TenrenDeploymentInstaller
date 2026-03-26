using System;
using System.Security.Principal;
using System.Windows.Forms;

namespace TenrenDeploymentInstaller
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            // 檢查是否以系統管理員身分執行
            using (var identity = WindowsIdentity.GetCurrent())
            {
                var principal = new WindowsPrincipal(identity);
                if (!principal.IsInRole(WindowsBuiltInRole.Administrator))
                {
                    MessageBox.Show(
                        "請使用「系統管理員身分執行」此程式。\n\n" +
                        "請在程式圖示上按右鍵 → 以系統管理員身分執行",
                        "權限不足",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
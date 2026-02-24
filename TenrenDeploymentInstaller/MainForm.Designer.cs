namespace TenrenDeploymentInstaller
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

#region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.panelAccent = new System.Windows.Forms.Panel();
            this.panelLogo = new System.Windows.Forms.Panel();
            this.labelLogoChar = new System.Windows.Forms.Label();
            this.labelCompany = new System.Windows.Forms.Label();
            this.labelAppName = new System.Windows.Forms.Label();
            this.panelSeparator = new System.Windows.Forms.Panel();
            this.labelStatus = new System.Windows.Forms.Label();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.labelPercent = new System.Windows.Forms.Label();
            this.panelLogo.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelAccent
            // 
            this.panelAccent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.panelAccent.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelAccent.Location = new System.Drawing.Point(0, 0);
            this.panelAccent.Name = "panelAccent";
            this.panelAccent.Size = new System.Drawing.Size(500, 5);
            this.panelAccent.TabIndex = 7;
            // 
            // panelLogo
            // 
            this.panelLogo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(77)))), ((int)(((byte)(140)))));
            this.panelLogo.Controls.Add(this.labelLogoChar);
            this.panelLogo.Location = new System.Drawing.Point(22, 20);
            this.panelLogo.Name = "panelLogo";
            this.panelLogo.Size = new System.Drawing.Size(48, 48);
            this.panelLogo.TabIndex = 6;
            // 
            // labelLogoChar
            // 
            this.labelLogoChar.Font = new System.Drawing.Font("微軟正黑體", 22F, System.Drawing.FontStyle.Bold);
            this.labelLogoChar.ForeColor = System.Drawing.Color.White;
            this.labelLogoChar.Location = new System.Drawing.Point(0, 0);
            this.labelLogoChar.Name = "labelLogoChar";
            this.labelLogoChar.Size = new System.Drawing.Size(48, 48);
            this.labelLogoChar.TabIndex = 0;
            this.labelLogoChar.Text = "T";
            this.labelLogoChar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelCompany
            // 
            this.labelCompany.AutoSize = true;
            this.labelCompany.Font = new System.Drawing.Font("微軟正黑體", 14F, System.Drawing.FontStyle.Bold);
            this.labelCompany.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(92)))));
            this.labelCompany.Location = new System.Drawing.Point(84, 22);
            this.labelCompany.Name = "labelCompany";
            this.labelCompany.Size = new System.Drawing.Size(86, 24);
            this.labelCompany.TabIndex = 5;
            this.labelCompany.Text = "天仁資訊";
            // 
            // labelAppName
            // 
            this.labelAppName.AutoSize = true;
            this.labelAppName.Font = new System.Drawing.Font("微軟正黑體", 9F);
            this.labelAppName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.labelAppName.Location = new System.Drawing.Point(86, 50);
            this.labelAppName.Name = "labelAppName";
            this.labelAppName.Size = new System.Drawing.Size(79, 16);
            this.labelAppName.TabIndex = 4;
            this.labelAppName.Text = "部署安裝程式";
            // 
            // panelSeparator
            // 
            this.panelSeparator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.panelSeparator.Location = new System.Drawing.Point(0, 82);
            this.panelSeparator.Name = "panelSeparator";
            this.panelSeparator.Size = new System.Drawing.Size(500, 1);
            this.panelSeparator.TabIndex = 3;
            // 
            // labelStatus
            // 
            this.labelStatus.AutoSize = true;
            this.labelStatus.Font = new System.Drawing.Font("微軟正黑體", 9F);
            this.labelStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.labelStatus.Location = new System.Drawing.Point(22, 96);
            this.labelStatus.Name = "labelStatus";
            this.labelStatus.Size = new System.Drawing.Size(52, 16);
            this.labelStatus.TabIndex = 2;
            this.labelStatus.Text = "準備中...";
            // 
            // progressBar
            // 
            this.progressBar.Location = new System.Drawing.Point(22, 122);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(410, 16);
            this.progressBar.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.progressBar.TabIndex = 1;
            // 
            // labelPercent
            // 
            this.labelPercent.AutoSize = true;
            this.labelPercent.Font = new System.Drawing.Font("微軟正黑體", 9F);
            this.labelPercent.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.labelPercent.Location = new System.Drawing.Point(438, 124);
            this.labelPercent.Name = "labelPercent";
            this.labelPercent.Size = new System.Drawing.Size(25, 16);
            this.labelPercent.TabIndex = 0;
            this.labelPercent.Text = "0%";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(500, 158);
            this.Controls.Add(this.labelPercent);
            this.Controls.Add(this.progressBar);
            this.Controls.Add(this.labelStatus);
            this.Controls.Add(this.panelSeparator);
            this.Controls.Add(this.labelAppName);
            this.Controls.Add(this.labelCompany);
            this.Controls.Add(this.panelLogo);
            this.Controls.Add(this.panelAccent);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "天仁資訊 部署安裝程式";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.panelLogo.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

#endregion

        private System.Windows.Forms.Panel  panelAccent;
        private System.Windows.Forms.Panel  panelLogo;
        private System.Windows.Forms.Label  labelLogoChar;
        private System.Windows.Forms.Label  labelCompany;
        private System.Windows.Forms.Label  labelAppName;
        private System.Windows.Forms.Panel  panelSeparator;
        private System.Windows.Forms.Label  labelStatus;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Label  labelPercent;
    }
}
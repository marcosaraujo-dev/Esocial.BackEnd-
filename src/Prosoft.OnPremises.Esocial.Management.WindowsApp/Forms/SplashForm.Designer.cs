using System.Drawing;
using System.Windows.Forms;

namespace Prosoft.OnPremises.Esocial.Management.WindowsApp.Forms
{
    partial class SplashForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.logoBox = new System.Windows.Forms.PictureBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblPort = new System.Windows.Forms.Label();
            this.lblVersion = new System.Windows.Forms.Label();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            ((System.ComponentModel.ISupportInitialize)(this.logoBox)).BeginInit();
            this.SuspendLayout();

            // 
            // logoBox
            // 
            this.logoBox.Location = new Point(125, 20);
            this.logoBox.Name = "logoBox";
            this.logoBox.Size = new Size(100, 80);
            this.logoBox.TabIndex = 0;
            this.logoBox.TabStop = false;
            this.logoBox.Paint += new PaintEventHandler(this.LogoBox_Paint);

            // 
            // lblTitle
            // 
            this.lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.FromArgb(0, 120, 215);
            this.lblTitle.Location = new Point(12, 105);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new Size(326, 32);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Prosoft Gestão eSocial";
            this.lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            // 
            // lblStatus
            // 
            this.lblStatus.Font = new Font("Segoe UI", 10F);
            this.lblStatus.ForeColor = Color.FromArgb(68, 68, 68);
            this.lblStatus.Location = new Point(12, 150);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new Size(326, 20);
            this.lblStatus.TabIndex = 2;
            this.lblStatus.Text = "Inicializando aplicação...";
            this.lblStatus.TextAlign = ContentAlignment.MiddleCenter;

            // 
            // lblPort
            // 
            this.lblPort.Font = new Font("Segoe UI", 8.5F);
            this.lblPort.ForeColor = Color.FromArgb(100, 100, 100);
            this.lblPort.Location = new Point(12, 175);
            this.lblPort.Name = "lblPort";
            this.lblPort.Size = new Size(326, 16);
            this.lblPort.TabIndex = 3;
            this.lblPort.TextAlign = ContentAlignment.MiddleCenter;

            // 
            // lblVersion
            // 
            this.lblVersion.Font = new Font("Segoe UI", 7.5F);
            this.lblVersion.ForeColor = Color.FromArgb(120, 120, 120);
            this.lblVersion.Location = new Point(12, 220);
            this.lblVersion.Name = "lblVersion";
            this.lblVersion.Size = new Size(326, 14);
            this.lblVersion.TabIndex = 4;
            this.lblVersion.TextAlign = ContentAlignment.MiddleCenter;
            this.lblVersion.Visible = false;
            // 
            // progressBar
            // 
            this.progressBar.Location = new Point(25, 195);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new Size(300, 18);
            this.progressBar.Style = ProgressBarStyle.Continuous;
            this.progressBar.TabIndex = 5;
            this.progressBar.Value = 0;
            // 
            // SplashForm
            // 
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.White;
            this.ClientSize = new Size(350, 250);
            this.Controls.Add(this.progressBar);
            this.Controls.Add(this.lblVersion);
            this.Controls.Add(this.lblPort);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.logoBox);
            this.FormBorderStyle = FormBorderStyle.None;
            this.Name = "SplashForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.TopMost = true;
            this.ShowInTaskbar = false;
            this.Paint += new PaintEventHandler(this.SplashForm_Paint);

            ((System.ComponentModel.ISupportInitialize)(this.logoBox)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private PictureBox logoBox;
        private Label lblTitle;
        private Label lblStatus;
        private Label lblPort;
        private Label lblVersion;
        private ProgressBar progressBar;
    }
}
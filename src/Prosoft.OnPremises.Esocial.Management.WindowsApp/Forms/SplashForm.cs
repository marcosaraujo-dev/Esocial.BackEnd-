using System;
using System.Drawing;
using System.Windows.Forms;

namespace Prosoft.OnPremises.Esocial.Management.WindowsApp.Forms
{
    public partial class SplashForm : Form
    {
        private bool _allowClose = false;
        private Timer _animationTimer;
        private int _animationStep = 0;

        public SplashForm()
        {
            InitializeComponent();
            InitializeAnimation();
        }

        private void InitializeAnimation()
        {
            // Timer para animação do loading
            _animationTimer = new Timer();
            _animationTimer.Interval = 100;
            _animationTimer.Tick += AnimationTimer_Tick;
            _animationTimer.Start();
        }

        private void AnimationTimer_Tick(object sender, EventArgs e)
        {
            _animationStep = (_animationStep + 1) % 8;
            logoBox.Invalidate(); // Força redesenho do logo
        }

        private void LogoBox_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            var rect = logoBox.ClientRectangle;
            var centerX = rect.Width / 2;
            var centerY = rect.Height / 2;

            // Desenhar círculo de fundo
            using (var brush = new SolidBrush(Color.FromArgb(0, 120, 215)))
            {
                var circleRect = new Rectangle(centerX - 20, centerY - 20, 40, 40);
                g.FillEllipse(brush, circleRect);
            }

            // Desenhar ícone de documento
            using (var whiteBrush = new SolidBrush(Color.White))
            {
                var docRect = new Rectangle(centerX - 12, centerY - 15, 24, 30);
                g.FillRectangle(whiteBrush, docRect);

                // Cantos arredondados do documento
                using (var pen = new Pen(Color.FromArgb(0, 120, 215), 1))
                {
                    // Linhas do documento
                    for (int i = 0; i < 4; i++)
                    {
                        int y = centerY - 10 + (i * 5);
                        g.DrawLine(pen, centerX - 8, y, centerX + 8, y);
                    }
                }
            }

            // Animação de loading (pontos rotativos)
            DrawLoadingAnimation(g, centerX, centerY + 35);
        }

        private void DrawLoadingAnimation(Graphics g, int centerX, int centerY)
        {
            const int radius = 15;
            const int dotSize = 3;

            for (int i = 0; i < 8; i++)
            {
                double angle = (i * Math.PI * 2 / 8) + (_animationStep * Math.PI * 2 / 8);
                int x = centerX + (int)(Math.Cos(angle) * radius);
                int y = centerY + (int)(Math.Sin(angle) * radius);

                // Fazer alguns pontos mais brilhantes baseado na animação
                int alpha = i == _animationStep ? 255 :
                           (i == (_animationStep + 7) % 8) ? 180 : 100;

                using (var brush = new SolidBrush(Color.FromArgb(alpha, 0, 120, 215)))
                {
                    g.FillEllipse(brush, x - dotSize, y - dotSize, dotSize * 2, dotSize * 2);
                }
            }
        }


        private void SplashForm_Paint(object sender, PaintEventArgs e)
        {
            // Desenhar borda
            using (var pen = new Pen(Color.FromArgb(200, 200, 200), 1))
            {
                e.Graphics.DrawRectangle(pen, 0, 0, this.Width - 1, this.Height - 1);
            }

            // Linha
            using (var pen = new Pen(Color.FromArgb(0, 120, 215), 2))
            {
                e.Graphics.DrawLine(pen, 50, 140, this.Width - 50, 140);
            }
        }

        public void UpdateStatus(string status)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action<string>(UpdateStatus), status);
                return;
            }

            lblStatus.Text = status;
            lblStatus.ForeColor = Color.FromArgb(68, 68, 68);
            Application.DoEvents(); // Forçar atualização da interface
        }

        public void UpdatePort(int port)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action<int>(UpdatePort), port);
                return;
            }

            lblPort.Text = $"Servidor: http://localhost:{port}";
            lblPort.ForeColor = Color.FromArgb(100, 100, 100);
            Application.DoEvents();
        }

        public void SetProgress(int value)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action<int>(SetProgress), value);
                return;
            }

            progressBar.Value = Math.Min(Math.Max(value, 0), 100);

            if (value >= 100)
            {
                progressBar.ForeColor = Color.Green;
            }
            else if (value >= 50)
            {
                progressBar.ForeColor = Color.FromArgb(0, 120, 215);
            }

            Application.DoEvents();
        }

        public void ShowError(string errorMessage)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action<string>(ShowError), errorMessage);
                return;
            }

            lblStatus.ForeColor = Color.Red;
            lblStatus.Text = $"❌ Erro: {errorMessage}";
            progressBar.ForeColor = Color.Red;

            // Parar animação em caso de erro
            _animationTimer?.Stop();

            Application.DoEvents();
        }


        public void ShowSuccess()
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(ShowSuccess));
                return;
            }

            lblStatus.ForeColor = Color.Green;
            lblStatus.Text = "✅ Inicialização concluída!";
            progressBar.Value = 100;
            _animationTimer?.Stop();
            
            Application.DoEvents();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!_allowClose && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                return;
            }

            _animationTimer?.Stop();
            _animationTimer?.Dispose();
            base.OnFormClosing(e);
        }

        // Método para mostrar versão da aplicação
        public void ShowVersion(string version)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action<string>(ShowVersion), version);
                return;
            }

            lblVersion.Text = $"Versão: {version}";
            lblVersion.Visible = true;
            Application.DoEvents();
        }

        public void HideTemporarily()
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(HideTemporarily));
                return;
            }

            this.Hide();
            this.TopMost = false; // Garantir que não vai ficar por cima
        }

        public void ShowAgain()
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(ShowAgain));
                return;
            }

            this.Show();
            this.TopMost = false; // Manter sem TopMost
        }
        public void CloseDefinitively()
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(CloseDefinitively));
                return;
            }

            _allowClose = true;
            _animationTimer?.Stop();
            this.Close();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            // Centralizar na tela
            this.CenterToScreen();

            // Trazer para frente
            this.TopMost = true;
            this.BringToFront();
            this.Focus();
        }

        // Impedir redimensionamento
        protected override void WndProc(ref Message m)
        {
            const int WM_NCHITTEST = 0x84;
            const int HTCLIENT = 0x1;
            const int HTCAPTION = 0x2;

            if (m.Msg == WM_NCHITTEST)
            {
                base.WndProc(ref m);
                if ((int)m.Result == HTCLIENT)
                {
                    m.Result = (IntPtr)HTCAPTION; // Permite mover o form
                }
                return;
            }

            base.WndProc(ref m);
        }


    }
}

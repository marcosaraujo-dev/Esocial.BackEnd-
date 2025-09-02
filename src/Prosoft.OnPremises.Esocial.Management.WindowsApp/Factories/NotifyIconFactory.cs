    using System.Windows.Forms;
    using System;
    using System.Diagnostics.CodeAnalysis;
    using Prosoft.OnPremises.Esocial.Management.WindowsApp.Resources;
    using System.Drawing;

namespace Prosoft.OnPremises.Esocial.Management.WindowsApp.Factories
{

    [ExcludeFromCodeCoverage]
    public class NotifyIconFactory
    {
        private NotifyIcon _notifyIcon;

        private readonly ToolTip _toolTip;

        public NotifyIconFactory()
        {
            _toolTip = new ToolTip()
            {
                ReshowDelay = 500,
                ShowAlways = true,
                InitialDelay = 1,
                AutoPopDelay = 30000,
                ForeColor = Color.Red,
            };
        }
        public void Make()
        {
            var contextMenu = new ContextMenu();
            contextMenu.MenuItems.Add("Sair", new EventHandler(ExitApplication));

            _notifyIcon = new NotifyIcon
            {
                Icon = Api.Prosoft_ícone_32x32_1,
                ContextMenu = contextMenu,
                Text = "Gestão eSocial",
                Visible = true
            };
        }

        public void RequiredField(Label label)
        {
            _toolTip.SetToolTip(label, "Este campo é obrigatório");
        }

        public void RequiredField(params Label[] labels)
        {
            foreach (var label in labels)
            {
                RequiredField(label);
            }
        }

        public void SetToolTipInformation(Label label, string message, string title)
        {
            var toolTip = new ToolTip()
            {
                ToolTipIcon = ToolTipIcon.Info,
                IsBalloon = true,
                ShowAlways = true,
                ToolTipTitle = title,
                InitialDelay = 1,
                AutoPopDelay = 30000,
                OwnerDraw = true
            };

            toolTip.SetToolTip(label, message);
        }
        private void ExitApplication(object sender, EventArgs e)
        {
            if (MessageBox.Show("Ao fechar o aplicativo a funcionalidade 'Gestão eSocial' deixará de funcionar! \n\n" +
                                "Confirma o fechamento? ",
                               Api.TitleAtencao, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _notifyIcon.Visible = false;
                Application.Exit();
            }    
        }
    }
}

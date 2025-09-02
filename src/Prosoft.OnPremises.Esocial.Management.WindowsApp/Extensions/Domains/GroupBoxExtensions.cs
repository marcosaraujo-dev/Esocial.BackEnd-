namespace Prosoft.OnPremises.Esocial.Management.WindowsApp.Extensions.Domains
{
    using System.Diagnostics.CodeAnalysis;
    using System.Windows.Forms;

    [ExcludeFromCodeCoverage]
    internal static class GroupBoxExtensions
    {
        public static void AddUserControl(this GroupBox group, UserControl userControl)
        {
            userControl.Dock = DockStyle.Fill;
            group.SuspendLayout();
            group.Controls.Clear();
            group.Refresh();
            group.Controls.Add(userControl);
            group.Visible = true;
            group.ResumeLayout();
        }
    }
}

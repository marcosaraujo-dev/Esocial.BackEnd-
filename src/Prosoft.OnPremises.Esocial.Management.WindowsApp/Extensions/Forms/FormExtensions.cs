using Microsoft.Extensions.DependencyInjection;
using Prosoft.OnPremises.Esocial.Management.WindowsApp.Factories;
using Prosoft.OnPremises.Esocial.Management.WindowsApp.Forms;
using System;
using System.Configuration;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Prosoft.OnPremises.Esocial.Management.WindowsApp.Extensions.Forms
{


    [ExcludeFromCodeCoverage]
    internal static class FormExtensions
    {
        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);
        public static void DisplayForm(this Form form)
        {
            form.Top = 180;
            form.WindowState = FormWindowState.Normal;
            form.Visible = true;
            form.Activate();
            form.BringToFront();
            SetForegroundWindow(form.Handle);
        }

        public static void HideForm(this Form form)
        {
            form.Visible = false;
            form.TopMost = true;
        }

       
        public static void ModeReducedScreen(this Form form)
        {
            form.Height = 240;
        }

        public static void ModeFullScreen(this Form form)
        {
            form.Height = 540;
        }

        internal static IServiceCollection AddForm(this IServiceCollection services)
        {
            var program = new[] { typeof(Program).GetTypeInfo().Assembly };

            return services
                .AddSingleton<frmPrincipal>()
                .AddSingleton<Func<string, string>>(name => ConfigurationManager.AppSettings[name])
                .AddSingleton<NotifyIconFactory>();
        }
    }
}

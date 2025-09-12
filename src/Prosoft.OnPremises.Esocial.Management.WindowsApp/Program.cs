using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Prosoft.OnPremises.Esocial.Management.Domain.Domain.Contracts.Builders;
using Prosoft.OnPremises.Esocial.Management.WindowsApp.Extensions.Forms;
using Prosoft.OnPremises.Esocial.Management.WindowsApp.Forms;
using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Threading;
using System.Windows.Forms;

namespace Prosoft.OnPremises.Esocial.Management.WindowsApp
{
    internal static class Program
    {

        [STAThread]
        static void Main(string[] args)
        {


#if DEBUG
            args = new[] { $@"<command><OperadorCodigo>00001</OperadorCodigo><OperadorNome>Mauricio Chiaramonte</OperadorNome><Servidor>PATBMT5423</Servidor><DSN>CPROEMP43</DSN><DirP>C:\Prosoft.win</DirP><DirG>C:\PROEMP43</DirG><PermissaoFiscal>false</PermissaoFiscal><PermissaoContabil>false</PermissaoContabil><PermissaoFolha>true</PermissaoFolha><ServidorAplicacao>localhost</ServidorAplicacao><Porta>9190</Porta></command>", "9191" };
#endif


            var guid = Guid.NewGuid().ToString();

            using (var mutex = new Mutex(false, $"Global\\{guid}"))
            {
                if (!mutex.WaitOne(0, false))
                {
                    if (Environment.UserInteractive)
                    {
                        MessageBox.Show("Já existe uma instância do serviço em execução.");
                    }

                    return;
                }
                try
                {
                    if (!ServicePointManager.SecurityProtocol.HasFlag(SecurityProtocolType.Tls12))
                    {
                        ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
                    }
                    Application.EnableVisualStyles();
                    Application.SetCompatibleTextRenderingDefault(false);



                    Application.Run(new frmPrincipal());
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }

        }   
    }
}
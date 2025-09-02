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


            frmPrincipal mainForm = null;

            int porta = WebApplication.UsePport();

            using (var mutex = new Mutex(false, $"Global\\{porta}"))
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
                    IWebHost host = WebApplication.CreateBuilder(args, porta);

                    host.RunAsync();

                    Application.ApplicationExit += async (sender, e) => await host.StopAsync();
                    Application.ThreadException += (s, e) =>
                    {

                    };

                    var xmlBuilder = host.Services.GetService<IXmlBuilder>();
                    xmlBuilder.LogUserInfo(porta);

                    var frm = host.Services.GetService<frmPrincipal>();

                    Application.Run(frm);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }

            try
            {
                // Configurar protocolos de segurança
                ConfigureSecurityProtocols();

                // Configurar aplicação Windows Forms
                ConfigureWindowsFormsApplication();

                // Configurar tratamento de exceções globais
                ConfigureGlobalExceptionHandling();

                // ✅ CONFIGURAR CLEANUP AUTOMÁTICO
                AppDomain.CurrentDomain.ProcessExit += (sender, e) =>
                {
                    Debug.WriteLine("🚨 ProcessExit - Executando cleanup automático");
                    if (mainForm != null && mainForm.IsApiRunning)
                    {
                        mainForm.ShutdownController().Wait(TimeSpan.FromSeconds(5));
                    }
                };

                bool debugMode = IsDebugMode(args);

                if (debugMode)
                {
                    // ✅ MODO DEBUG: Pular verificações e splash para facilitar desenvolvimento
                    ShowDebugInfo();
                    CheckPrerequisites();
                }
                else
                {
                    // ✅ MODO NORMAL: Com verificações e splash
                    CheckPrerequisites();
                }

                // ✅ MANTER REFERÊNCIA DO FORM PRINCIPAL
                mainForm = new frmPrincipal();
                Application.Run(mainForm);
            }
            catch (Exception ex)
            {
                // Tentar fazer cleanup antes de mostrar erro fatal
                if (mainForm != null && mainForm.IsApiRunning)
                {
                    try
                    {
                        mainForm.ShutdownController().Wait(TimeSpan.FromSeconds(3));
                    }
                    catch { }
                }

                ShowFatalError("Erro crítico na inicialização", ex);
            }
            finally
            {
                Debug.WriteLine("🏁 Aplicação finalizada");
            }
        }

        private static void ConfigureSecurityProtocols()
        {
            try
            {
                // Mesma configuração do seu Program.cs da API
                if (!ServicePointManager.SecurityProtocol.HasFlag(SecurityProtocolType.Tls12))
                {
                    ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
                }

                try
                {
                    ServicePointManager.SecurityProtocol |= (SecurityProtocolType)12288; // TLS 1.3
                }
                catch
                {
                    Debug.WriteLine("TLS 1.3 não disponível neste sistema");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Erro ao configurar protocolos de segurança: {ex.Message}");
            }
        }

        private static void CheckPrerequisites()
        {
            // Verificar WebView2 Runtime
            try
            {
                var errors = new System.Collections.Generic.List<string>();

                // Verificar WebView2 Runtime
                if (!CheckWebView2Runtime())
                {
                    errors.Add("• Microsoft Edge WebView2 Runtime não encontrado");
                }

                // Verificar pasta wwwroot
                if (!CheckWwwrootFolder())
                {
                    errors.Add("• Pasta wwwroot não encontrada ou vazia");
                }

                // Verificar arquivos de configuração
                CheckConfigurationFiles();

                // Se houver erros críticos, mostrar e sair
                if (errors.Count > 0)
                {
                    var message = "Pré-requisitos não atendidos:\n\n" + string.Join("\n", errors) +
                                 "\n\nDeseja continuar mesmo assim?\n\n" +
                                 "A aplicação pode não funcionar corretamente.";

                    var result = MessageBox.Show(message, "Verificação de Pré-requisitos",
                                               MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                    if (result == DialogResult.No)
                    {
                        Environment.Exit(0);
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Erro na verificação de pré-requisitos: {ex.Message}");
                // Continuar mesmo com erro de verificação
            }
        }

        private static bool CheckWebView2Runtime()
        {
            try
            {
                string webView2Version = Microsoft.Web.WebView2.Core.CoreWebView2Environment
                    .GetAvailableBrowserVersionString();

                if (!string.IsNullOrEmpty(webView2Version))
                {
                    Debug.WriteLine($"WebView2 detectado: {webView2Version}");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"WebView2 não encontrado: {ex.Message}");
            }

            return false;
        }

        private static bool CheckWwwrootFolder()
        {
            try
            {
                var wwwrootPath = Path.Combine(Application.StartupPath, "wwwroot");

                if (!Directory.Exists(wwwrootPath))
                {
                    Debug.WriteLine($"Criando pasta wwwroot: {wwwrootPath}");
                    Directory.CreateDirectory(wwwrootPath);
                }

                // Verificar se tem arquivos
                var files = Directory.GetFiles(wwwrootPath, "*", SearchOption.AllDirectories);
                if (files.Length == 0)
                {
                    Debug.WriteLine("Pasta wwwroot está vazia, criando index.html de teste");
                   // CreateTestIndexHtml(wwwrootPath);
                }

                // Verificar se tem index.html
                var indexPath = Path.Combine(wwwrootPath, "index.html");
                if (!File.Exists(indexPath))
                {
                    Debug.WriteLine("index.html não encontrado, criando arquivo de teste");
                   // CreateTestIndexHtml(wwwrootPath);
                }

                // Recontar arquivos
                files = Directory.GetFiles(wwwrootPath, "*", SearchOption.AllDirectories);
                Debug.WriteLine($"Pasta wwwroot OK: {files.Length} arquivos encontrados");
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Erro ao verificar pasta wwwroot: {ex.Message}");
                return false;
            }
        }

//        private static void CreateTestIndexHtml(string wwwrootPath)
//        {
//            try
//            {
//                var indexPath = Path.Combine(wwwrootPath, "index.html");
//                var htmlContent = @"<!DOCTYPE html>
//<html lang=""pt-BR"">
//<head>
//    <meta charset=""UTF-8"">
//    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
//    <title>Prosoft Gestão eSocial - Teste</title>
//    <style>
//        * { margin: 0; padding: 0; box-sizing: border-box; }
//        body {
//            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
//            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
//            min-height: 100vh;
//            display: flex;
//            align-items: center;
//            justify-content: center;
//            color: white;
//        }
//        .container {
//            text-align: center;
//            background: rgba(255, 255, 255, 0.1);
//            backdrop-filter: blur(10px);
//            border-radius: 20px;
//            padding: 50px;
//            box-shadow: 0 15px 35px rgba(0, 0, 0, 0.1);
//            border: 1px solid rgba(255, 255, 255, 0.2);
//            max-width: 600px;
//            width: 90%;
//        }
//        .logo {
//            width: 80px; height: 80px; background: #fff; border-radius: 50%;
//            margin: 0 auto 30px; display: flex; align-items: center; justify-content: center;
//            font-size: 30px; color: #667eea; font-weight: bold;
//        }
//        h1 { font-size: 2.5em; margin-bottom: 20px; font-weight: 300; }
//        .subtitle { font-size: 1.2em; margin-bottom: 40px; opacity: 0.8; }
//        .status {
//            background: rgba(76, 175, 80, 0.2);
//            border: 1px solid rgba(76, 175, 80, 0.5);
//            border-radius: 10px; padding: 20px; margin: 30px 0;
//        }
//        .status h3 { color: #4CAF50; margin-bottom: 10px; }
//        .buttons {
//            display: flex; gap: 20px; justify-content: center;
//            flex-wrap: wrap; margin-top: 30px;
//        }
//        .btn {
//            background: rgba(255, 255, 255, 0.2);
//            border: 1px solid rgba(255, 255, 255, 0.3);
//            color: white; padding: 12px 25px; border-radius: 25px;
//            text-decoration: none; transition: all 0.3s ease;
//            backdrop-filter: blur(5px);
//        }
//        .btn:hover {
//            background: rgba(255, 255, 255, 0.3);
//            transform: translateY(-2px);
//            box-shadow: 0 5px 15px rgba(0, 0, 0, 0.2);
//        }
//        .api-info { margin-top: 40px; font-size: 0.9em; opacity: 0.7; }
//        .loading {
//            display: inline-block; width: 20px; height: 20px;
//            border: 3px solid rgba(255, 255, 255, 0.3);
//            border-radius: 50%; border-top-color: #fff;
//            animation: spin 1s ease-in-out infinite; margin-right: 10px;
//        }
//        @keyframes spin { to { transform: rotate(360deg); } }
//    </style>
//</head>
//<body>
//    <div class=""container"">
//        <div class=""logo"">PS</div>
//        <h1>Prosoft Gestão eSocial</h1>
//        <p class=""subtitle"">Aplicação Desktop Integrada</p>
        
//        <div class=""status"">
//            <h3>✅ Servidor Funcionando</h3>
//            <p>API carregada com sucesso!</p>
//            <div id=""api-status"">
//                <div class=""loading""></div>
//                Verificando endpoints...
//            </div>
//        </div>
        
//        <div class=""buttons"">
//            <a href=""/api/settings"" class=""btn"" target=""_blank"">⚙️ Configurações</a>
//            <a href=""/api/settings/health"" class=""btn"" target=""_blank"">💊 Health Check</a>
//            <a href=""/api/settings/info"" class=""btn"" target=""_blank"">📊 Informações</a>
//        </div>
        
//        <div class=""api-info"">
//            <p><strong>Máquina:</strong> <span id=""machine-name"">Carregando...</span></p>
//            <p><strong>Horário:</strong> <span id=""current-time"">Carregando...</span></p>
//            <p><strong>Versão:</strong> <span id=""app-version"">Carregando...</span></p>
//        </div>
//    </div>

//    <script>
//        async function loadApiInfo() {
//            try {
//                const response = await fetch('/api/settings');
//                const data = await response.json();
                
//                document.getElementById('machine-name').textContent = data.Machine || 'N/A';
//                document.getElementById('current-time').textContent = new Date(data.Timestamp).toLocaleString('pt-BR');
//                document.getElementById('app-version').textContent = data.Version || 'N/A';
                
//                document.getElementById('api-status').innerHTML = '✅ Todos os endpoints funcionando!';
//            } catch (error) {
//                document.getElementById('api-status').innerHTML = '❌ Erro: ' + error.message;
//                document.getElementById('machine-name').textContent = 'Erro';
//                document.getElementById('current-time').textContent = new Date().toLocaleString('pt-BR');
//                document.getElementById('app-version').textContent = 'N/A';
//            }
//        }
        
//        loadApiInfo();
//        setInterval(() => {
//            if (document.getElementById('current-time').textContent !== 'Carregando...' && 
//                document.getElementById('current-time').textContent !== 'Erro') {
//                document.getElementById('current-time').textContent = new Date().toLocaleString('pt-BR');
//            }
//        }, 1000);
//    </script>
//</body>
//</html>";

//                File.WriteAllText(indexPath, htmlContent);
//                Debug.WriteLine($"✅ Arquivo index.html criado: {indexPath}");
//            }
//            catch (Exception ex)
//            {
//                Debug.WriteLine($"❌ Erro ao criar index.html: {ex.Message}");
//            }
//        }

        private static void CheckConfigurationFiles()
        {
            var appSettingsPath = Path.Combine(Application.StartupPath, "appsettings.json");

            if (!File.Exists(appSettingsPath))
            {
                Debug.WriteLine("appsettings.json não encontrado, criando configuração padrão");

                // Criar arquivo de configuração básico
                try
                {
                    var defaultConfig = @"{
  ""Logging"": {
    ""LogLevel"": {
      ""Default"": ""Information"",
      ""Microsoft"": ""Warning"",
      ""Microsoft.Hosting.Lifetime"": ""Information"",
      ""Microsoft.AspNetCore"": ""Warning""
    }
  },
  ""AllowedHosts"": ""*"",
  ""ApplicationSettings"": {
    ""Title"": ""Prosoft Gestão eSocial"",
    ""Version"": ""1.0.0"",
    ""Environment"": ""Desktop"",
    ""CompanyName"": ""Prosoft"",
    ""ProductName"": ""Gestão eSocial"",
    ""DefaultPort"": 7200
  }
}";
                    File.WriteAllText(appSettingsPath, defaultConfig);
                    Debug.WriteLine("Arquivo appsettings.json criado com configurações padrão");
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Erro ao criar appsettings.json: {ex.Message}");
                }
            }
        }

        private static void ConfigureWindowsFormsApplication()
        {
            // Habilitar estilos visuais
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Configurar DPI awareness se disponível
            try
            {
                if (Environment.OSVersion.Version.Major >= 6)
                {
                    SetProcessDPIAware();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Erro ao configurar DPI: {ex.Message}");
            }
        }

        // Importar função do Windows API para DPI awareness no .NET Framework
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool SetProcessDPIAware();

        private static void ConfigureGlobalExceptionHandling()
        {
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);

            Application.ThreadException += (sender, e) =>
            {
                ShowError("Erro na Interface", e.Exception);
            };

            AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
            {
                if (e.ExceptionObject is Exception ex)
                {
                    ShowFatalError("Erro Fatal", ex);
                }
            };
        }

        private static void ShowError(string title, Exception ex)
        {
            MessageBox.Show($"{title}:\n\n{ex.Message}", title,
                           MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private static void ShowFatalError(string title, Exception ex)
        {
            MessageBox.Show($"{title}:\n\n{ex.Message}\n\nA aplicação será encerrada.",
                           title, MessageBoxButtons.OK, MessageBoxIcon.Error);
            Environment.Exit(1);
        }

        // ✅ VERIFICAR SE ESTÁ EM MODO DEBUG
        private static bool IsDebugMode(string[] args)
        {
            // Verificar argumentos de linha de comando
            if (args != null)
            {
                foreach (var arg in args)
                {
                    if (arg.Equals("--debug", StringComparison.OrdinalIgnoreCase) ||
                        arg.Equals("-d", StringComparison.OrdinalIgnoreCase) ||
                        arg.Equals("/debug", StringComparison.OrdinalIgnoreCase))
                    {
                        return true;
                    }
                }
            }

            // Verificar se está compilado em DEBUG
        #if DEBUG
            return true;
        #else
            return false;
        #endif
        }

        private static void ShowDebugInfo()
        {
            var debugInfo = $"🛠️ MODO DEBUG ATIVADO\n\n" +
                           $"• Verificações de pré-requisitos: EXECUTADAS\n" +
                           $"• Splash screen: ATIVADO\n" +
                           $"• Mensagens de erro: VISÍVEIS\n" +
                           $"• Logs detalhados: ATIVADOS\n\n" +
                           $"Para produção, compile em RELEASE.";

            MessageBox.Show(debugInfo, "Debug Mode", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
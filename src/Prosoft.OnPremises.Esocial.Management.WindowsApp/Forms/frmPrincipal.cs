using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Prosoft.OnPremises.Esocial.Management.WindowsApp.Forms
{
    public partial class frmPrincipal : Form
    {
        private string apiUrl;
        private int apiPort;
        private IWebHost webHost;
        private int backendPort = 7200; // Fallback caso não consiga ler do config
        private const int MAX_PORT_ATTEMPTS = 100;
        private bool apiStarted = false;
        private bool useWebView2 = true;
        private SplashForm splashForm;
        private IConfiguration configuration;

        // ✅ CONTROLE DE SHUTDOWN
        private System.Threading.CancellationTokenSource apiCancellationTokenSource;
        private Task apiTask;
        private bool isShuttingDown = false;

        // ✅ CONTROLE DE INICIALIZAÇÃO
        private bool isInitializing = false;
        private static int instanceCount = 0; // Contador de instâncias

        public frmPrincipal()
        {
            InitializeComponent();
            this.Load += frmPrincipal_Load;
            this.FormClosing += frmPrincipal_FormClosing;

            this.Text = "Prosoft Gestão eSocial";
            this.WindowState = FormWindowState.Normal;
            this.StartPosition = FormStartPosition.CenterScreen;

            var icon = LoadIcon();
            if (icon != null) this.Icon = icon;

           

            // Carregar configurações
            LoadConfiguration();

            // ✅ GARANTIR CLEANUP EM CASO DE FECHAMENTO INESPERADO
            AppDomain.CurrentDomain.ProcessExit += (s, e) => ForceCleanup();
            Application.ApplicationExit += (s, e) => ForceCleanup();
        }

        private void LoadConfiguration()
        {
            try
            {
                var builder = new ConfigurationBuilder()
                    .SetBasePath(Application.StartupPath)
                    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);

                configuration = builder.Build();

                // Ler porta padrão do appsettings
                if (int.TryParse(configuration["ApplicationSettings:Port"], out int configPort))
                {
                    backendPort = configPort;
                }

                Debug.WriteLine($"Porta padrão configurada: {backendPort}");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Erro ao carregar configuração: {ex.Message}");
               
            }
        }

        private System.Drawing.Icon LoadIcon()
        {
            try
            {
                var iconPath = Path.Combine(Application.StartupPath, "icon.ico");
                if (File.Exists(iconPath))
                {
                    return new System.Drawing.Icon(iconPath);
                }
            }
            catch
            {

            }
            return null;
        }


        private async void frmPrincipal_Load(object sender, EventArgs e)
        {
            // ✅ PREVENIR EXECUÇÃO DUPLA
            if (isInitializing)
            {
                Debug.WriteLine("⚠️ Load já está sendo executado, ignorando chamada duplicada");
                return;
            }

            instanceCount++;
            Debug.WriteLine($"🔢 Instância #{instanceCount} do frmPrincipal sendo carregada");

            isInitializing = true;

            try
            {
                Debug.WriteLine("🚀 Iniciando frmPrincipal_Load");
                await InitializeWithSplash();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"❌ Erro crítico em frmPrincipal_Load: {ex.Message}");
                await CloseSplash();
                ShowError("Erro crítico na inicialização", ex);
            }
            finally
            {
                isInitializing = false;
                Debug.WriteLine("🏁 frmPrincipal_Load finalizado");
            }
        }

        private async Task InitializeWithSplash()
        {
            DebugSplashState("INÍCIO InitializeWithSplash");

            // ✅ VERIFICAR SE JÁ ESTÁ INICIANDO PARA EVITAR EXECUÇÃO DUPLA
            if (isShuttingDown || splashForm != null)
            {
                Debug.WriteLine("⚠️ Inicialização já em andamento, ignorando chamada duplicada");
                Debug.WriteLine($"   isShuttingDown: {isShuttingDown}");
                Debug.WriteLine($"   splashForm: {(splashForm == null ? "null" : "existe")}");
                return;
            }

            Debug.WriteLine("🚀 Criando novo splash...");

            // Criar e mostrar splash
            splashForm = new SplashForm();
            splashForm.Show();
            this.Hide();

            Debug.WriteLine("✅ Splash criado e exibido");
            DebugSplashState("APÓS CRIAR SPLASH");

            try
            {
                // 1. Verificar pasta wwwroot
                await UpdateSplash("Verificando arquivos...", 10);
                VerifyWwwrootFolder();

                // 2. Buscar porta disponível COM RETRY
                await UpdateSplash("Procurando porta disponível...", 25);
                bool portFound = false;
                int attempts = 0;

                while (!portFound && attempts < 5)
                {
                    try
                    {
                        apiPort = FindAvailablePort(backendPort + attempts);
                        apiUrl = $"http://localhost:{apiPort}";
                        splashForm?.UpdatePort(apiPort);

                        Debug.WriteLine($"Tentativa {attempts + 1}: Testando porta {apiPort}");

                        // 3. Tentar iniciar API
                        await UpdateSplash($"Iniciando servidor na porta {apiPort}...", 35 + (attempts * 5));
                        await StartApiServer();

                        // 4. Aguardar API ficar pronta
                        await UpdateSplash("Aguardando API inicializar...", 50 + (attempts * 5));
                        await WaitForApiReady();

                        portFound = true;
                        Debug.WriteLine($"✅ API iniciada com sucesso na porta {apiPort}");
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"❌ Erro na tentativa {attempts + 1} (porta {apiPort}): {ex.Message}");

                        // Limpar webHost se existir
                        if (webHost != null)
                        {
                            try
                            {
                                await webHost.StopAsync(TimeSpan.FromSeconds(2));
                                webHost.Dispose();
                                webHost = null;
                            }
                            catch { }
                        }

                        attempts++;

                        if (attempts >= 5)
                        {
                            throw new Exception($"Não foi possível iniciar a API após {attempts} tentativas. Último erro: {ex.Message}");
                        }

                        await Task.Delay(1000); // Esperar antes da próxima tentativa
                    }
                }

                // 5. Inicializar navegador
                await UpdateSplash("Carregando interface...", 85);
                DebugSplashState("ANTES InitializeBrowser");
                await InitializeBrowser();
                DebugSplashState("APÓS InitializeBrowser");

                // 6. Finalizar
                await UpdateSplash("Concluído!", 100);
                await Task.Delay(500);

                // ✅ GARANTIR QUE O SPLASH SERÁ REMOVIDO
                Debug.WriteLine("🔄 Finalizando splash e mostrando form principal...");
                DebugSplashState("ANTES CloseSplash");
                await CloseSplash();
                DebugSplashState("APÓS CloseSplash");

                // Mostrar form principal na thread correta
                if (this.InvokeRequired)
                {
                    this.Invoke(new Action(() =>
                    {
                        this.Show();
                        this.WindowState = FormWindowState.Maximized;
                        this.BringToFront();
                        this.Focus();
                        this.Text = $"Prosoft Gestão eSocial - Porta: {apiPort}";
                        Debug.WriteLine("✅ Form principal exibido com sucesso");
                    }));
                }
                else
                {
                    this.Show();
                    this.WindowState = FormWindowState.Maximized;
                    this.BringToFront();
                    this.Focus();
                    this.Text = $"Prosoft Gestão eSocial - Porta: {apiPort}";
                    Debug.WriteLine("✅ Form principal exibido com sucesso");
                }

                DebugSplashState("FIM InitializeWithSplash");
            }
            catch (Exception ex)
            {
                Debug.WriteLine("❌ Erro durante inicialização, fechando splash...");
                DebugSplashState("ERRO - ANTES CloseSplash");
                await CloseSplash();
                DebugSplashState("ERRO - APÓS CloseSplash");
                throw; // Re-throw para ser capturado pelo método principal
            }
        }

        private void VerifyWwwrootFolder()
        {
            var wwwrootPath = Path.Combine(Application.StartupPath, "wwwroot");

            if (!Directory.Exists(wwwrootPath))
            {
                throw new DirectoryNotFoundException($"Pasta wwwroot não encontrada em: {wwwrootPath}");
            }

            // Verificar se tem algum arquivo na pasta
            var files = Directory.GetFiles(wwwrootPath, "*", SearchOption.AllDirectories);
            if (files.Length == 0)
            {
                Debug.WriteLine("Aviso: Pasta wwwroot está vazia. Certifique-se de ter os arquivos React.");
            }
            else
            {
                Debug.WriteLine($"✅ Pasta wwwroot OK: {files.Length} arquivos encontrados");
            }
        }

        private async Task UpdateSplash(string message, int progress)
        {
            try
            {
                if (splashForm != null && !splashForm.IsDisposed)
                {
                    splashForm.UpdateStatus(message);
                    splashForm.SetProgress(progress);
                    Debug.WriteLine($"📋 Splash: {message} ({progress}%)");
                }
                else
                {
                    Debug.WriteLine($"⚠️ Tentativa de atualizar splash, mas splash é null ou disposed");
                    Debug.WriteLine($"   splashForm: {(splashForm == null ? "null" : "exists")}");
                    Debug.WriteLine($"   isDisposed: {(splashForm?.IsDisposed ?? true)}");
                }
                await Task.Delay(100); // Dar tempo para a UI atualizar
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"❌ Erro ao atualizar splash: {ex.Message}");
            }
        }

        private async Task CloseSplash()
        {
            try
            {
                Debug.WriteLine("🔄 Iniciando fechamento do splash...");
                Debug.WriteLine($"   splashForm é null? {splashForm == null}");

                if (splashForm != null)
                {
                    Debug.WriteLine($"   splashForm.IsDisposed? {splashForm.IsDisposed}");

                    if (!splashForm.IsDisposed)
                    {
                        // ✅ FECHAR NA THREAD CORRETA
                        if (splashForm.InvokeRequired)
                        {
                            Debug.WriteLine("   Fechando splash via Invoke...");
                            splashForm.Invoke(new Action(() =>
                            {
                                try
                                {
                                    splashForm.CloseDefinitively();
                                    Debug.WriteLine("✅ Splash fechado via Invoke");
                                }
                                catch (Exception ex)
                                {
                                    Debug.WriteLine($"⚠️ Erro ao fechar splash via Invoke: {ex.Message}");
                                }
                            }));
                        }
                        else
                        {
                            Debug.WriteLine("   Fechando splash diretamente...");
                            splashForm.CloseDefinitively();
                            Debug.WriteLine("✅ Splash fechado diretamente");
                        }

                        await Task.Delay(300); // Dar mais tempo para fechar completamente
                    }
                    else
                    {
                        Debug.WriteLine("ℹ️ Splash já estava disposed");
                    }
                }
                else
                {
                    Debug.WriteLine("ℹ️ Splash já era null");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"❌ Erro ao fechar splash: {ex.Message}");
                Debug.WriteLine($"   StackTrace: {ex.StackTrace}");
            }
            finally
            {
                splashForm = null;
                Debug.WriteLine("✅ Referência do splash limpa");
            }
        }

        private int FindAvailablePort(int startPort)
        {
            for (int port = startPort; port < startPort + MAX_PORT_ATTEMPTS; port++)
            {
                if (IsPortAvailable(port))
                {
                    Debug.WriteLine($"✅ Porta disponível encontrada: {port}");
                    return port;
                }
                else
                {
                    Debug.WriteLine($"❌ Porta {port} em uso");
                }
            }

            throw new Exception($"Não foi possível encontrar uma porta disponível entre {startPort} e {startPort + MAX_PORT_ATTEMPTS}");
        }

        private bool IsPortAvailable(int port)
        {
            // ✅ CORREÇÃO: Testar especificamente no localhost (127.0.0.1)
            TcpListener tcpListener = null;
            try
            {
                tcpListener = new TcpListener(IPAddress.Loopback, port); // Usar Loopback em vez de Any
                tcpListener.Start();
                return true;
            }
            catch (SocketException)
            {
                return false;
            }
            finally
            {
                tcpListener?.Stop();
            }
        }

        private async Task StartApiServer()
        {
            try
            {
                // ✅ CRIAR CANCELLATION TOKEN PARA CONTROLAR SHUTDOWN
                apiCancellationTokenSource = new System.Threading.CancellationTokenSource();

                // Configurar protocolos de segurança igual o Program original
                if (!ServicePointManager.SecurityProtocol.HasFlag(SecurityProtocolType.Tls12))
                {
                    ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
                }

                var hostBuilder = new WebHostBuilder()
                    .UseKestrel(options =>
                    {
                        // ✅ CONFIGURAÇÃO ESPECÍFICA DO KESTREL
                        options.Listen(IPAddress.Loopback, apiPort); // Especificar localhost explicitamente
                    })
                    .UseContentRoot(Application.StartupPath)
                    .ConfigureAppConfiguration((context, config) =>
                    {
                        var appSettingsPath = Path.Combine(Application.StartupPath, "appsettings.json");
                        if (File.Exists(appSettingsPath))
                        {
                            config.AddJsonFile(appSettingsPath, optional: true, reloadOnChange: true);
                        }
                    })
                    .UseStartup<Startup>();

                webHost = hostBuilder.Build();


                var apiReadySource = new TaskCompletionSource<bool>();

                apiTask = Task.Run(async () =>
                {
                    try
                    {
                        Debug.WriteLine($"🚀 Iniciando API na URL: {apiUrl}");

                        // Sinalizar que a API foi iniciada (mas pode não estar respondendo ainda)
                        _ = Task.Delay(2000, apiCancellationTokenSource.Token).ContinueWith(t =>
                        {
                            if (!apiReadySource.Task.IsCompleted && !t.IsCanceled)
                                apiReadySource.TrySetResult(true);
                        }, TaskContinuationOptions.NotOnCanceled);

                        await webHost.RunAsync(apiCancellationTokenSource.Token);
                        Debug.WriteLine("🛑 API finalizada pelo CancellationToken");
                    }
                    catch (OperationCanceledException)
                    {
                        Debug.WriteLine("🛑 API cancelada (esperado durante shutdown)");
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"💥 Erro na execução da API: {ex.Message}");
                        apiReadySource.TrySetException(ex);
                        throw;
                    }
                }, apiCancellationTokenSource.Token);

                // Aguardar a API estar "iniciada" (não necessariamente respondendo)
                await apiReadySource.Task;

                // Verificar se houve erro na inicialização
                if (apiTask.IsFaulted)
                {
                    throw apiTask.Exception?.InnerException ?? new Exception("Erro desconhecido na API");
                }

                Debug.WriteLine("✅ API processo iniciado");
                apiStarted = true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"❌ Erro ao iniciar API: {ex.Message}");
                throw;
            }
        }

        private async Task WaitForApiReady()
        {
            const int maxAttempts = 15; // Reduzir tentativas
            const int delayMs = 800;    // Reduzir delay

            Debug.WriteLine("🔍 Iniciando verificação de saúde da API...");

            for (int i = 0; i < maxAttempts; i++)
            {
                try
                {
                    using (var client = new System.Net.Http.HttpClient())
                    {
                        client.Timeout = TimeSpan.FromSeconds(8);

                        // ✅ TESTAR PRIMEIRO A RAIZ (mais simples e confiável)
                        var testUrl = apiUrl;
                        Debug.WriteLine($"🔍 Tentativa {i + 1} - Testando: {testUrl}");

                        var response = await client.GetAsync(testUrl);

                        if (response.IsSuccessStatusCode)
                        {
                            var content = await response.Content.ReadAsStringAsync();
                            Debug.WriteLine($"✅ API pronta após {i + 1} tentativas!");
                            Debug.WriteLine($"📄 Status: {response.StatusCode}");
                            Debug.WriteLine($"📄 Content-Type: {response.Content.Headers.ContentType}");

                            // TESTAR ENDPOINTS ADICIONAIS (MAS NÃO FALHAR SE DER 404)
                            await TestEndpointsOptional(client);

                            return; // Sucesso!
                        }
                        else
                        {
                            Debug.WriteLine($"⚠️ API retornou: {response.StatusCode} - {response.ReasonPhrase}");
                        }
                    }
                }
                catch (TaskCanceledException ex)
                {
                    Debug.WriteLine($"⏱️ Tentativa {i + 1} timeout: {ex.Message}");
                }
                catch (System.Net.Http.HttpRequestException ex)
                {
                    Debug.WriteLine($"🌐 Tentativa {i + 1} erro de rede: {ex.Message}");
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"❌ Tentativa {i + 1} erro geral: {ex.Message}");
                }

                if (i < maxAttempts - 1)
                {
                    Debug.WriteLine($"⏳ Aguardando {delayMs}ms antes da próxima tentativa...");
                    await Task.Delay(delayMs);
                }
            }

            throw new Exception($"API não respondeu após {maxAttempts} tentativas de {delayMs}ms cada");
        }

        private async Task TestEndpointsOptional(System.Net.Http.HttpClient client)
        {
            var endpoints = new[] { "/api/settings", "/api/settings/health", "/api/settings/info", "/api/settings/ping" };

            Debug.WriteLine("🧪 Testando endpoints opcionais...");

            foreach (var endpoint in endpoints)
            {
                try
                {
                    var response = await client.GetAsync(apiUrl + endpoint);
                    Debug.WriteLine($"{(response.IsSuccessStatusCode ? "✅" : "❌")} {endpoint}: {response.StatusCode}");
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"❌ {endpoint}: {ex.GetType().Name} - {ex.Message}");
                }
            }
        }

        private async Task InitializeBrowser()
        {
            Debug.WriteLine("🌐 Iniciando inicialização do navegador...");

            // Tentar WebView2 primeiro
            if (useWebView2 && webView != null)
            {
                try
                {
                    Debug.WriteLine("🔷 Tentando inicializar WebView2...");
                    await InitializeWebView2();
                    webView.Visible = true;
                    if (legacyBrowser != null) legacyBrowser.Visible = false;
                    Debug.WriteLine("✅ WebView2 inicializado com sucesso");
                    return;
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"❌ WebView2 falhou: {ex.Message}");

                    //  NÃO FECHAR O SPLASH AQUI, SÓ PERGUNTAR AO USUÁRIO
                    var result = MessageBox.Show(
                        "⚠️ WebView2 não pôde ser inicializado.\n\n" +
                        "Deseja usar o navegador alternativo (funcionalidade limitada)?\n\n" +
                        $"Erro: {ex.Message}\n\n" +
                        "Recomenda-se instalar Microsoft Edge WebView2 Runtime.",
                        "Aviso WebView2",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (result == DialogResult.No)
                    {
                        Debug.WriteLine("🚪 Usuário escolheu sair devido ao erro do WebView2");
                        // Fechar splash antes de sair
                        await CloseSplash();
                        this.Close();
                        return;
                    }

                    // CONTINUAR COM NAVEGADOR LEGACY SEM CRIAR NOVO SPLASH
                    Debug.WriteLine("🔶 Usuário escolheu continuar com navegador legacy");
                    await UpdateSplash("Configurando navegador alternativo...", 90);
                }
            }

            // Usar WebBrowser tradicional como fallback
            Debug.WriteLine("🔶 Usando WebBrowser tradicional como fallback");
            InitializeLegacyBrowser();
            if (webView != null) webView.Visible = false;
            if (legacyBrowser != null) legacyBrowser.Visible = true;
        }

        private async Task InitializeWebView2()
        {
            try
            {
                Debug.WriteLine("🔧 Configurando WebView2...");
                await webView.EnsureCoreWebView2Async(null);

                // Configurar eventos
                webView.CoreWebView2.NewWindowRequested += (s, e) =>
                {
                    try
                    {
                        Process.Start(new ProcessStartInfo
                        {
                            FileName = e.Uri,
                            UseShellExecute = true
                        });
                        e.Handled = true;
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"Erro ao abrir link: {ex.Message}");
                    }
                };

                webView.CoreWebView2.NavigationCompleted += (s, e) =>
                {
                    if (!e.IsSuccess)
                    {
                        Debug.WriteLine($"❌ Navegação falhou: {e.WebErrorStatus}");
                        this.Invoke(new Action(() =>
                        {
                            this.Text = $"Prosoft Gestão eSocial - Erro ao carregar (Porta: {apiPort})";
                        }));
                    }
                    else
                    {
                        Debug.WriteLine("✅ Navegação concluída com sucesso");
                        this.Invoke(new Action(() =>
                        {
                            this.Text = $"Prosoft Gestão eSocial - Porta: {apiPort}";
                        }));
                    }
                };

                // ADICIONAR EVENTO DE ERRO
                webView.CoreWebView2.DOMContentLoaded += (s, e) =>
                {
                    Debug.WriteLine("📄 DOM carregado com sucesso");
                };

                // Configurar configurações de segurança
                webView.CoreWebView2.Settings.IsGeneralAutofillEnabled = false;
                webView.CoreWebView2.Settings.IsPasswordAutosaveEnabled = false;
                webView.CoreWebView2.Settings.AreDevToolsEnabled = true; // Habilitar durante desenvolvimento

                // Navegar para a aplicação
                Debug.WriteLine($"🎯 Navegando para: {apiUrl}");
                webView.CoreWebView2.Navigate(apiUrl);
            }
            catch (System.BadImageFormatException ex)
            {
                throw new Exception($"Incompatibilidade de arquitetura WebView2: {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro no WebView2: {ex.Message}", ex);
            }
        }

        private void InitializeLegacyBrowser()
        {
            try
            {
                if (legacyBrowser == null) return;

                legacyBrowser.ScriptErrorsSuppressed = true;
                legacyBrowser.DocumentCompleted += (s, e) =>
                {
                    this.Text = $"Prosoft Gestão eSocial - Navegador Legado - Porta: {apiPort}";
                    Debug.WriteLine("✅ Legacy Browser: Página carregada");
                };

                Debug.WriteLine($"🎯 Navegando (Legacy Browser) para: {apiUrl}");
                legacyBrowser.Navigate(apiUrl);
            }
            catch (Exception ex)
            {
                ShowError("Erro no navegador", ex);
            }
        }

        private async void frmPrincipal_FormClosing(object sender, FormClosingEventArgs e)
        {
            // ✅ PREVENIR MÚLTIPLAS CHAMADAS DE SHUTDOWN
            if (isShuttingDown)
            {
                Debug.WriteLine("⚠️ Shutdown já em andamento, aguardando...");
                return;
            }

            isShuttingDown = true;

            try
            {
                Debug.WriteLine("🛑 Iniciando shutdown da aplicação...");
                this.Cursor = Cursors.WaitCursor;

                // ✅ CANCELAR FECHAMENTO TEMPORARIAMENTE PARA FAZER CLEANUP ADEQUADO
                if (e.CloseReason == CloseReason.UserClosing && apiStarted)
                {
                    e.Cancel = true; // Cancelar o fechamento temporariamente

                    // Fazer shutdown em background e depois fechar
                    _ = Task.Run(async () =>
                    {
                        await PerformShutdown();

                        // Fechar o form na thread principal após cleanup
                        this.Invoke(new Action(() =>
                        {
                            isShuttingDown = false;
                            Application.Exit(); // Forçar saída
                        }));
                    });

                    return;
                }

                // Se chegou aqui, fazer shutdown síncrono
                await PerformShutdown();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"❌ Erro durante shutdown: {ex.Message}");
            }
            finally
            {
                this.Cursor = Cursors.Default;
                isShuttingDown = false;
            }
        }

        private async Task PerformShutdown()
        {
            try
            {
                Debug.WriteLine("🔄 Executando shutdown completo...");

                // 1. Fechar splash se ainda estiver aberto
                await CloseSplash();

                // 2. Parar requisições HTTP
                Debug.WriteLine("🌐 Parando requisições HTTP...");

                // 3. Cancelar a API primeiro
                if (apiCancellationTokenSource != null && !apiCancellationTokenSource.Token.IsCancellationRequested)
                {
                    Debug.WriteLine("🛑 Enviando sinal de cancelamento para API...");
                    apiCancellationTokenSource.Cancel();
                }

                // 4. Parar WebHost graciosamente
                if (webHost != null)
                {
                    Debug.WriteLine("⏳ Parando WebHost graciosamente...");

                    try
                    {
                        var stopTask = webHost.StopAsync(TimeSpan.FromSeconds(3));
                        await stopTask;
                        Debug.WriteLine("✅ WebHost parado com sucesso");
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"⚠️ Erro ao parar WebHost graciosamente: {ex.Message}");
                    }

                    try
                    {
                        webHost.Dispose();
                        webHost = null;
                        Debug.WriteLine("✅ WebHost disposed");
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"⚠️ Erro ao dispose WebHost: {ex.Message}");
                    }
                }

                // 5. Aguardar Task da API finalizar
                if (apiTask != null)
                {
                    Debug.WriteLine("⏳ Aguardando task da API finalizar...");

                    try
                    {
                        await Task.WhenAny(apiTask, Task.Delay(5000)); // Aguardar no máximo 5 segundos

                        if (apiTask.IsCompleted)
                        {
                            Debug.WriteLine("✅ Task da API finalizada");
                        }
                        else
                        {
                            Debug.WriteLine("⚠️ Task da API não finalizou em 5 segundos");
                        }
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"⚠️ Erro ao aguardar task da API: {ex.Message}");
                    }
                }

                // 6. Cleanup final
                if (apiCancellationTokenSource != null)
                {
                    apiCancellationTokenSource.Dispose();
                    apiCancellationTokenSource = null;
                }

                // 7. Limpar WebView2
                if (webView != null)
                {
                    try
                    {
                        webView.Dispose();
                        Debug.WriteLine("✅ WebView2 disposed");
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"⚠️ Erro ao dispose WebView2: {ex.Message}");
                    }
                }

                // 8. Verificar se a porta ainda está ocupada
                await VerifyPortReleased();

                apiStarted = false;
                Debug.WriteLine("✅ Shutdown completo finalizado");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"❌ Erro durante shutdown: {ex.Message}");
            }
        }

        private async Task VerifyPortReleased()
        {
            try
            {
                Debug.WriteLine($"🔍 Verificando se porta {apiPort} foi liberada...");

                // Aguardar um pouco para o SO liberar a porta
                await Task.Delay(1000);

                // Tentar fazer bind na porta para verificar se foi liberada
                if (IsPortAvailable(apiPort))
                {
                    Debug.WriteLine($"✅ Porta {apiPort} foi liberada com sucesso");
                }
                else
                {
                    Debug.WriteLine($"⚠️ Porta {apiPort} ainda está ocupada");

                    // Tentar novamente após mais um tempo
                    await Task.Delay(2000);

                    if (IsPortAvailable(apiPort))
                    {
                        Debug.WriteLine($"✅ Porta {apiPort} foi liberada (segunda verificação)");
                    }
                    else
                    {
                        Debug.WriteLine($"❌ Porta {apiPort} ainda está ocupada após 3 segundos");
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"⚠️ Erro ao verificar liberação da porta: {ex.Message}");
            }
        }

        // Métodos públicos para controle externo
        public void RecarregarPagina()
        {
            try
            {
                if (useWebView2 && webView?.CoreWebView2 != null)
                {
                    webView.CoreWebView2.Reload();
                }
                else if (legacyBrowser != null)
                {
                    legacyBrowser.Refresh();
                }
            }
            catch (Exception ex)
            {
                ShowError("Erro ao recarregar", ex);
            }
        }

        public void NavigateToUrl(string url)
        {
            try
            {
                var fullUrl = url.StartsWith("http") ? url : $"{apiUrl}{url}";

                if (webView?.CoreWebView2 != null)
                {
                    webView.CoreWebView2.Navigate(fullUrl);
                }
                else if (legacyBrowser != null)
                {
                    legacyBrowser.Navigate(fullUrl);
                }
            }
            catch (Exception ex)
            {
                ShowError("Erro ao navegar", ex);
            }
        }

        private void ForceCleanup()
        {
            try
            {
                Debug.WriteLine("🚨 FORCE CLEANUP - Limpeza forçada iniciada");

                if (apiCancellationTokenSource != null && !apiCancellationTokenSource.Token.IsCancellationRequested)
                {
                    apiCancellationTokenSource.Cancel();
                    Debug.WriteLine("🛑 CancellationToken enviado");
                }

                if (webHost != null)
                {
                    try
                    {
                        webHost.StopAsync(TimeSpan.FromSeconds(1)).Wait(TimeSpan.FromSeconds(2));
                        webHost.Dispose();
                        Debug.WriteLine("🛑 WebHost forçado a parar");
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"⚠️ Erro no force cleanup WebHost: {ex.Message}");
                    }
                }

                if (apiCancellationTokenSource != null)
                {
                    apiCancellationTokenSource.Dispose();
                    apiCancellationTokenSource = null;
                }

                Debug.WriteLine("✅ Force cleanup concluído");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"❌ Erro no force cleanup: {ex.Message}");
            }
        }

        // ✅ MÉTODO PÚBLICO PARA SHUTDOWN CONTROLADO
        public async Task ShutdownController()
        {
            Debug.WriteLine("🔄 Shutdown gracioso solicitado externamente");
            await PerformShutdown();
        }

        // ✅ VERIFICAR SE API ESTÁ RODANDO
        public bool IsApiRunning => apiStarted && webHost != null && !isShuttingDown;

        // ✅ MÉTODO DE DEBUG PARA VERIFICAR ESTADO DO SPLASH
        private void DebugSplashState(string context)
        {
            Debug.WriteLine($"🔍 DEBUG SPLASH ({context}):");
            Debug.WriteLine($"   splashForm: {(splashForm == null ? "null" : "exists")}");
            Debug.WriteLine($"   isDisposed: {(splashForm?.IsDisposed ?? true)}");
            Debug.WriteLine($"   isInitializing: {isInitializing}");
            Debug.WriteLine($"   isShuttingDown: {isShuttingDown}");
            Debug.WriteLine($"   form visible: {this.Visible}");
            Debug.WriteLine($"   instanceCount: {instanceCount}");
        }

        private void ShowError(string title, Exception ex, bool showDetails = true)
        {
            try
            {
                this.Show();
                this.BringToFront();

                var message = $"{title}:\n\n{ex?.Message ?? "Erro desconhecido"}";

                if (showDetails && ex?.InnerException != null)
                {
                    message += $"\n\nDetalhes: {ex.InnerException.Message}";
                }

                MessageBox.Show(
                    message,
                    "Erro - Prosoft eSocial",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception errorEx)
            {
                Debug.WriteLine($"Erro ao mostrar erro: {errorEx.Message}");

                try
                {
                    MessageBox.Show($"Erro crítico: {ex?.Message ?? "Erro desconhecido"}", "Erro Fatal");
                }
                catch { }
            }
        }
    }
}
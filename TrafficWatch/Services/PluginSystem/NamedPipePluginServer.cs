using System;
using System.IO;
using System.IO.Pipes;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace TrafficWatch.Services.PluginSystem
{
    /// <summary>
    /// مدیریت ارتباط Named Pipe برای ارتباط با افزونه‌های سرویس ویندوز
    /// </summary>
    public class NamedPipePluginServer
    {
        private const string PipeName = "TrafficWatchPluginPipe";
        private CancellationTokenSource _cancellationTokenSource;
        private Task _serverTask;
        private readonly Dashboard.DashboardAddonService _addonService;

        public NamedPipePluginServer()
        {
            _addonService = Dashboard.DashboardAddonService.Instance;
        }

        /// <summary>
        /// شروع سرور Named Pipe برای دریافت ارتباط از افزونه‌ها
        /// </summary>
        public void Start()
        {
            if (_serverTask != null && !_serverTask.IsCompleted)
            {
                System.Diagnostics.Debug.WriteLine("Named Pipe server is already running.");
                return;
            }

            _cancellationTokenSource = new CancellationTokenSource();
            var token = _cancellationTokenSource.Token;
            _serverTask = Task.Run(() => RunServerAsync(token));
            
            System.Diagnostics.Debug.WriteLine($"Named Pipe server started. Pipe Name: {PipeName}");
        }

        /// <summary>
        /// توقف سرور Named Pipe
        /// </summary>
        public void Stop()
        {
            if (_cancellationTokenSource != null)
            {
                _cancellationTokenSource.Cancel();
                
                _cancellationTokenSource.Dispose();
                _cancellationTokenSource = null;
            }

            System.Diagnostics.Debug.WriteLine("Named Pipe server stopped.");
        }

        /// <summary>
        /// حلقه اصلی سرور Named Pipe
        /// </summary>
        private async Task RunServerAsync(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    var pipeServer = new NamedPipeServerStream(
                        PipeName,
                        PipeDirection.InOut,
                        12,
                        PipeTransmissionMode.Message,
                        PipeOptions.Asynchronous | PipeOptions.CurrentUserOnly
                    );

                    // انتظار برای اتصال کلاینت
                    try { await pipeServer.WaitForConnectionAsync(cancellationToken).ConfigureAwait(false); }
                    catch { pipeServer.Dispose(); throw; }

                    // پردازش اتصال در یک تسک جداگانه
                    _ = Task.Run(() => HandleClientAsync(pipeServer, cancellationToken));
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error in Named Pipe server: {ex.Message}");
                    await Task.Delay(1000, cancellationToken).ConfigureAwait(false);
                }
            }
        }

        /// <summary>
        /// پردازش پیام‌های دریافتی از یک کلاینت (افزونه)
        /// </summary>
        private async Task HandleClientAsync(NamedPipeServerStream pipeServer, CancellationToken cancellationToken)
        {
            try
            {
                using (pipeServer)
                {
                    using var reader = new StreamReader(pipeServer, Encoding.UTF8, true, 1024, true);
                    var buffer = new char[1];
                    while (!cancellationToken.IsCancellationRequested)
                    {
                        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                        timeout.CancelAfter(TimeSpan.FromSeconds(45));
                        var line = new StringBuilder();
                        while (line.Length < 4096)
                        {
                            if (await reader.ReadAsync(buffer.AsMemory(), timeout.Token) == 0) return;
                            if (buffer[0] == '\n') break;
                            line.Append(buffer[0]);
                        }
                        if (line.Length >= 4096) return;
                        var response = await ProcessRequestAsync(line.ToString());
                        var bytes = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(response) + "\n");
                        await pipeServer.WriteAsync(bytes.AsMemory(), timeout.Token);
                        await Task.Delay(50, timeout.Token);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error handling client: {ex.Message}");
            }
        }

        /// <summary>
        /// پردازش درخواست دریافتی از افزونه
        /// </summary>
        private async Task<PluginResponse> ProcessRequestAsync(string requestJson)
        {
            try
            {
                var request = JsonConvert.DeserializeObject<PluginRequest>(requestJson, new JsonSerializerSettings { MaxDepth = 8, TypeNameHandling = TypeNameHandling.None });
                
                switch (request.Method?.ToLower())
                {
                    case "status":
                        return RecordStatus(request);
                    case "register":
                        return await HandleRegisterAsync(request);
                    
                    case "heartbeat":
                        return await HandleHeartbeatAsync(request);
                    
                    case "get_data":
                        return await HandleGetDataAsync(request);
                    
                    default:
                        return new PluginResponse
                        {
                            Success = false,
                            Error = $"Unknown method: {request.Method}"
                        };
                }
            }
            catch (Exception ex)
            {
                return new PluginResponse
                {
                    Success = false,
                    Error = $"Error processing request: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// ثبت نام افزونه جدید
        /// </summary>
        private readonly System.Collections.Concurrent.ConcurrentDictionary<string, (long time, int value)> live = new();

        internal static bool Enabled
        {
            get
            {
                try { return Microsoft.Win32.Registry.GetValue(@"HKEY_CURRENT_USER\Software\TrafficWatch", "CompanionStatus", 0) is int v && v == 1; }
                catch { return false; }
            }
        }

        public string Summary()
        {
            if (!Enabled) { live.Clear(); return "TrafficWatch"; }
            var sb = new StringBuilder("TrafficWatch");
            foreach (var item in live)
            {
                if (Environment.TickCount64 - item.Value.time > 16000) continue;
                string label = item.Key switch
                {
                    "music-player" => "Music Player H · progress (%) ",
                    "download-manager" => "DownloadManagerH · items ",
                    _ => "ToDoHWork2 · notebooks "
                };
                sb.AppendLine().Append(label).Append(item.Value.value);
            }
            return sb.ToString();
        }

        private PluginResponse RecordStatus(PluginRequest request)
        {
            var p = request.Parameters as Newtonsoft.Json.Linq.JObject;
            var id = (string?)p?["id"];
            int value = (int?)p?["value"] ?? -1;
            if (id is not ("music-player" or "download-manager" or "todo") ||
                value < 0 || value > (id == "music-player" ? 100 : 1000000))
                return new PluginResponse { Success = false };
            if (!Enabled)
                return new PluginResponse { Success = false };
            live[id] = (Environment.TickCount64, value);
            return new PluginResponse { Success = true };
        }

        private Task<PluginResponse> HandleRegisterAsync(PluginRequest request)
        {
            // Registration cannot change persisted endpoints or override user preferences.
            var p = request.Parameters as Newtonsoft.Json.Linq.JObject;
            var id = (string?)(p?["Id"] ?? p?["id"]);
            var addon = string.IsNullOrEmpty(id) ? null : _addonService.GetAddonById(id);
            return Task.FromResult(new PluginResponse
            {
                Success = addon != null && addon.IsEnabled,
                Data = new { AddonId = id }
            });
        }

        /// <summary>
        /// پردازش پیام Heartbeat از افزونه
        /// </summary>
        private async Task<PluginResponse> HandleHeartbeatAsync(PluginRequest request)
        {
            return new PluginResponse
            {
                Success = true,
                Data = new { Status = "OK", Timestamp = DateTime.Now }
            };
        }

        /// <summary>
        /// دریافت داده از افزونه
        /// </summary>
        private async Task<PluginResponse> HandleGetDataAsync(PluginRequest request)
        {
            // اینجا می‌توان داده‌های خاصی از افزونه دریافت کرد
            return new PluginResponse
            {
                Success = true,
                Data = new { Message = "Data received" }
            };
        }
    }

    /// <summary>
    /// مدل درخواست از افزونه
    /// </summary>
    public class PluginRequest
    {
        [JsonProperty("method")]
        public string Method { get; set; }
        
        [JsonProperty("parameters")]
        public Newtonsoft.Json.Linq.JObject Parameters { get; set; }
        
        [JsonProperty("id")]
        public string Id { get; set; } = Guid.NewGuid().ToString();
    }

    /// <summary>
    /// مدل پاسخ به افزونه
    /// </summary>
    public class PluginResponse
    {
        [JsonProperty("success")]
        public bool Success { get; set; }
        
        [JsonProperty("data")]
        public dynamic Data { get; set; }
        
        [JsonProperty("error")]
        public string Error { get; set; }
        
        [JsonProperty("id")]
        public string Id { get; set; }
    }
}

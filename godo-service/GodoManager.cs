
using Microsoft.VisualBasic.Devices;
using System.Net.Sockets;
using System.Reflection.Metadata;

namespace godo_service
{
    public class GodoManager : IDisposable
    {
        public const int PORT = 55667;

        private TcpListener _listener = null;

        public GodoManager()
        {
        }
        public void Dispose()
        {
            Stop();
        }

        public void Start()
        {
            if (_listener == null)
            {
                _listener = new TcpListener(System.Net.IPAddress.Loopback, PORT);
                _listener.Start();
                _listener.BeginAcceptTcpClient(new AsyncCallback(AcceptTcpClientCallback), _listener);
            }
        }
        private void AcceptTcpClientCallback(IAsyncResult ar)
        {
            try
            {
                TcpListener listener = (TcpListener)ar.AsyncState;
                TcpClient client = listener.EndAcceptTcpClient(ar);
                // Handle the client connection here
                // For example, you can read data from the client or send a response
                // Continue accepting new clients
                listener.BeginAcceptTcpClient(new AsyncCallback(AcceptTcpClientCallback), listener);
                HandleClient(client);
            }
            catch { }
        }

        private void HandleClient(TcpClient client)
        {
            using var stream = client.GetStream();
            using var reader = new System.IO.StreamReader(stream);
            string json = reader.ReadToEnd();
            GodoCommand command = System.Text.Json.JsonSerializer.Deserialize<GodoCommand>(json);
            // Process the command as needed
            new Thread(runcmd) { IsBackground = true }.Start(command);
        }

        private void runcmd(object cmdobj)
        {
            // run the command
            GodoCommand command = (GodoCommand)cmdobj;
            HandleCommand(command);
        }

        public delegate void CommandHandler(string instanceId, GodoCommand command);
        public event CommandHandler OnCommandStart;
        public delegate void CommandFinishedHandler(string instanceId, GodoCommand command, int exitCode);
        public event CommandFinishedHandler OnCommandFinished;
        public delegate void CommandErrorHandler(string instanceId, GodoCommand command, Exception ex);
        public event CommandErrorHandler OnCommandErrorHandler;

        private void HandleCommand(GodoCommand command)
        {
            var instanceId = Guid.NewGuid().ToString();
            try
            {
                OnCommandStart?.Invoke(instanceId, command);
                // Run command
                var args = string.Join(" ", command.Args.Select(a => a.Contains(' ') ? $"\"{a}\"" : a));
                using var process = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = command.Command,
                    Arguments = args,
                    UseShellExecute = false,
                    CreateNoWindow = command.CreateNoWindow,
                });
                process.WaitForExit();
                OnCommandFinished?.Invoke(instanceId, command, process.ExitCode);
            }
            catch (Exception ex)
            {
                OnCommandErrorHandler?.Invoke(instanceId, command, ex);
            }
        }

        public void Stop()
        {
            if (_listener != null)
            {
                _listener.Stop();
                _listener = null;
            }
        }

        public static void SendCommand(GodoCommand message)
        {
            // send to 127.0.0.1:PORT the JSON serialized message and close the connection
            using var client = new TcpClient("127.0.0.1", PORT);
            using var stream = client.GetStream();
            using var writer = new System.IO.StreamWriter(stream);
            string json = System.Text.Json.JsonSerializer.Serialize(message);
            writer.Write(json);
        }
    }

    public class GodoCommand
    {
        public string Command { get; set; }
        public List<string> Args { get; set; } = new List<string>();

        public bool CreateNoWindow { get; set; } = false;

        public void AddArg(object value)
        {
            Args.Add((value ?? "").ToString());
        }
    }
}
using System.Diagnostics;

namespace godo_service
{
    public partial class MainForm : Form
    {
        private GodoManager _manager;
        public MainForm()
        {
            CheckForIllegalCrossThreadCalls = false;
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            try
            {
                _manager = new GodoManager();
            }
            catch (Exception ex)
            {
                _manager = null;
                MessageBox.Show(this, "Another instance is already running!", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }

            _manager.OnCommandStart += _manager_OnCommandStart;
            _manager.OnCommandFinished += _manager_OnCommandFinished;
            _manager.OnCommandErrorHandler += _manager_OnCommandErrorHandler;

            try
            {
                _manager.Start();
            }
            catch (Exception ex)
            {
                _manager = null;
                MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }
        }

        public void Log(string fmt, params object[] args)
        {
            string msg = args != null && args.Length > 0 ? string.Format(fmt, args) : fmt;
            string logLine = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {msg}{Environment.NewLine}";
            lock (_log)
            {
                _log.AppendText(logLine);
                _log.SelectionStart = _log.Text.Length;
                _log.ScrollToCaret();
            }
        }

        private void _manager_OnCommandErrorHandler(string instanceId, GodoCommand command, Exception ex)
        {
            Log("Error executing command '{0}': {1}", command.Command, ex.Message);
        }

        private void _manager_OnCommandFinished(string instanceId, GodoCommand command, int exitCode)
        {
            Log("Command '{0}' finished with exit code {1}", command.Command, exitCode);
        }

        private void _manager_OnCommandStart(string instanceId, GodoCommand command)
        {
            Log("Starting command '{0}'", command.Command);
        }

        private void MainForm_Shown(object sender, EventArgs e)
        {
            _tray.Visible = true;
            if (!Debugger.IsAttached)
                Hide();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _tray.Visible = false;
            if (_manager != null)
            {
                _manager.Stop();
                _manager.Dispose();
                _manager = null;
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void _tray_DoubleClick(object sender, EventArgs e)
        {
            Visible = !Visible;
        }
    }
}

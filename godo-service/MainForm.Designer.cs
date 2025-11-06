namespace godo_service
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            _tray = new NotifyIcon(components);
            _menu = new ContextMenuStrip(components);
            exitToolStripMenuItem = new ToolStripMenuItem();
            _log = new TextBox();
            _menu.SuspendLayout();
            SuspendLayout();
            // 
            // _tray
            // 
            _tray.ContextMenuStrip = _menu;
            _tray.Icon = (Icon)resources.GetObject("_tray.Icon");
            _tray.Text = "GODO SERVICE";
            _tray.Visible = true;
            _tray.DoubleClick += _tray_DoubleClick;
            // 
            // _menu
            // 
            _menu.ImageScalingSize = new Size(24, 24);
            _menu.Items.AddRange(new ToolStripItem[] { exitToolStripMenuItem });
            _menu.Name = "_menu";
            _menu.Size = new Size(112, 36);
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(111, 32);
            exitToolStripMenuItem.Text = "Exit";
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            // 
            // _log
            // 
            _log.Dock = DockStyle.Fill;
            _log.Location = new Point(0, 0);
            _log.Multiline = true;
            _log.Name = "_log";
            _log.ReadOnly = true;
            _log.ScrollBars = ScrollBars.Both;
            _log.Size = new Size(1186, 734);
            _log.TabIndex = 1;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1186, 734);
            Controls.Add(_log);
            Font = new Font("Consolas", 8.25F);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 2, 3, 2);
            Name = "MainForm";
            StartPosition = FormStartPosition.Manual;
            Text = "GODO SERVICE";
            FormClosing += MainForm_FormClosing;
            Load += MainForm_Load;
            Shown += MainForm_Shown;
            _menu.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private NotifyIcon _tray;
        private ContextMenuStrip _menu;
        private ToolStripMenuItem exitToolStripMenuItem;
        private TextBox _log;
    }
}

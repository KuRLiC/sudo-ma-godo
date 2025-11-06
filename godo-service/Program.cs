namespace godo_service
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static int Main(string[] args)
        {
            if (args.Length > 0 && args[0] == "/run")
            {
                EnableConsole();
                try
                {
                    if (args.Length < 2)
                    {
                        Console.WriteLine("No command specified.");
                        return 1;
                    }
                    var command = new GodoCommand { Command = args[1] };
                    for (int i = 2; i < args.Length; i++)
                    {
                        command.AddArg(args[i]);
                    }
                    GodoManager.SendCommand(command);
                    return 0;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error sending command: " + ex.Message);
                    return 1;
                }
            }

            if (!IsElevated() && !args.Contains("/skipadmin"))
            {
                return RunAsAdmin() ? 0 : 1;
            }

            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
            return 0;
        }
        private static void EnableConsole()
        {
            ConsoleNativeMethods.AllocConsole();
            IntPtr stdHandle = ConsoleNativeMethods.GetStdHandle(ConsoleNativeMethods.STD_OUTPUT_HANDLE);
            var safeFileHandle = new Microsoft.Win32.SafeHandles.SafeFileHandle(stdHandle, true);
            var fileStream = new System.IO.FileStream(safeFileHandle, System.IO.FileAccess.Write);
            var standardOutput = new System.IO.StreamWriter(fileStream, System.Text.Encoding.UTF8);
            standardOutput.AutoFlush = true;
            Console.SetOut(standardOutput);
        }
        public static bool IsElevated()
        {
            using (var identity = System.Security.Principal.WindowsIdentity.GetCurrent())
            {
                var principal = new System.Security.Principal.WindowsPrincipal(identity);
                return principal.IsInRole(System.Security.Principal.WindowsBuiltInRole.Administrator);
            }
        }
        private static bool RunAsAdmin()
        {
            var processInfo = new System.Diagnostics.ProcessStartInfo
            {
                UseShellExecute = true,
                FileName = Application.ExecutablePath,
                Verb = "runas"
            };
            try
            {
                System.Diagnostics.Process.Start(processInfo);
                return true;
            }
            catch
            {
                // The user refused the elevation.
                return false;
            }
        }
    }

    public class ConsoleNativeMethods
    {
        public const int STD_OUTPUT_HANDLE = -11;
        [System.Runtime.InteropServices.DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool AllocConsole();
        [System.Runtime.InteropServices.DllImport("kernel32.dll", SetLastError = true)]
        public static extern IntPtr GetStdHandle(int nStdHandle);
    }
}
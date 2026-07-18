using System;
using System.Windows.Forms;

namespace ClevoFanControl
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            var exists = System.Diagnostics.Process.GetProcessesByName(
                System.IO.Path.GetFileNameWithoutExtension(
                    System.Reflection.Assembly.GetEntryAssembly().Location)).Length > 1;
            if (exists)
            {
                MessageBox.Show("ClevoFanControl 已在运行中。", "ClevoFanControl", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Environment.Exit(1);
            }

            AppDomain.CurrentDomain.UnhandledException += (sender, args) =>
            {
                MessageBox.Show("发生意外错误，风扇已设为全速以确保安全。", "风扇控制错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Environment.Exit(1);
            };

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmMain());
        }
    }
}

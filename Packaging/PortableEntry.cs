using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

[assembly: AssemblyTitle("SLauncher")]
[assembly: AssemblyProduct("SLauncher")]

internal static class PortableEntry
{
    // Keep the original argument quoting. The executable name may contain spaces.
    private static string Arguments()
    {
        string command = Environment.CommandLine.TrimStart();
        bool quoted = false;
        for (int i = 0; i < command.Length; i++)
        {
            if (command[i] == '"') quoted = !quoted;
            else if (!quoted && (command[i] == ' ' || command[i] == '\t'))
                return command.Substring(i + 1);
        }
        return "";
    }

    [STAThread]
    private static int Main()
    {
        string app = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "app");
        string exe = Path.Combine(app, "SLauncher.exe");
        try
        {
            using (Process.Start(new ProcessStartInfo(exe, Arguments())
            {
                WorkingDirectory = app,
                UseShellExecute = false
            })) { }
            return 0;
        }
        catch (Exception error)
        {
            MessageBox.Show(exe + Environment.NewLine + error.Message, "SLauncher",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return 1;
        }
    }
}

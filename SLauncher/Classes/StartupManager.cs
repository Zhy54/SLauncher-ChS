using Microsoft.Win32;
using System;
using System.IO;

namespace SLauncher.Classes
{
    public static class StartupManager
    {
        private const string AppName = "SLauncher";
        private const string RunKey = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run";

        // Compact builds have a public launcher one level above app\SLauncher.exe.
        private static string EntryPath
        {
            get
            {
                var directory = new DirectoryInfo(AppContext.BaseDirectory);
                if (directory.Name.Equals("app", StringComparison.OrdinalIgnoreCase) && directory.Parent != null)
                {
                    string entry = Path.Combine(directory.Parent.FullName, "SLauncher.exe");
                    if (File.Exists(entry)) return entry;
                }
                return Path.Combine(directory.FullName, "SLauncher.exe");
            }
        }

        private static bool MatchesThisCopy(RegistryKey key)
        {
            string path = (key?.GetValue(AppName) as string)?.Trim().Trim('"');
            return string.Equals(path, EntryPath, StringComparison.OrdinalIgnoreCase)
                || string.Equals(path, Environment.ProcessPath, StringComparison.OrdinalIgnoreCase) && path != null;
        }

        public static bool IsRegistered()
        {
            try
            {
                using var key = Registry.CurrentUser.OpenSubKey(RunKey);
                return MatchesThisCopy(key);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                return false;
            }
        }

        public static bool UpdateStartupRegistration(bool enabled)
        {
            try
            {
                using var key = enabled ? Registry.CurrentUser.CreateSubKey(RunKey)
                                        : Registry.CurrentUser.OpenSubKey(RunKey, true);
                if (enabled)
                    key.SetValue(AppName, $"\"{EntryPath}\"");
                else if (MatchesThisCopy(key))
                    key.DeleteValue(AppName, false);
                return MatchesThisCopy(key) == enabled;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                return false;
            }
        }
    }
}

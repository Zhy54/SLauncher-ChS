using SLauncher.Classes;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace SLauncher
{
    /// <summary>
    /// Settings toggle switches and controls partial class for SettingsWindow
/// </summary>
    public sealed partial class SettingsWindow
    {
        private void KeepOpenOnLaunchToggleSwitch_Toggled(object sender, RoutedEventArgs e)
        {
            UserSettingsClass.MinimizeOnItemLaunch = !KeepOpenOnLaunchToggleSwitch.IsOn;
            UserSettingsClass.WriteSettingsFile();
        }

        private void KeepInTaskbarToggleSwitch_Toggled(object sender, RoutedEventArgs e)
        {
            UserSettingsClass.KeepInTaskbar = KeepInTaskbarToggleSwitch.IsOn;
            UserSettingsClass.WriteSettingsFile();
        }

   /// <summary>
        /// Handle fullscreen toggle switch
   /// </summary>
        private void FullscreenToggleSwitch_Toggled(object sender, RoutedEventArgs e)
        {
            // Update UserSettingsClass
 UserSettingsClass.UseFullscreen = FullscreenToggleSwitch.IsOn;
    UserSettingsClass.WriteSettingsFile();
  }

        /// <summary>
        /// Handle grid alignment combo box selection change
      /// </summary>
        private void GridAlignComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
     {
    if (_updatingLocalizedSettings) return;
            if (GridAlignComboBox.SelectedIndex < 0) return;
            UserSettingsClass.GridPosition = GridAlignComboBox.SelectedIndex switch
            {
                1 => "Center",
                2 => "FixedColumns",
                _ => "Left"
            };
            UserSettingsClass.WriteSettingsFile();
            App.MainWindow.ApplyGridAlignment();
}

        /// <summary>
        /// Handle start with Windows toggle switch
   /// </summary>
        private void StartWithWindowsToggleSwitch_Toggled(object sender, RoutedEventArgs e)
        {
    UserSettingsClass.StartWithWindows = StartWithWindowsToggleSwitch.IsOn;
  UserSettingsClass.WriteSettingsFile();

       // Update Windows registry
       StartupManager.UpdateStartupRegistration(StartWithWindowsToggleSwitch.IsOn);
     }
  }
}

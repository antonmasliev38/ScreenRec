using System.Windows;

namespace ScreenRecorder
{
    public partial class CollapsedBar
    {
        public CollapsedBar()
        {
            InitializeComponent();
        }

        void OpenSettings(object Sender, RoutedEventArgs E)
        {
            SettingsWindow.ShowInstance();
        }
    }
}


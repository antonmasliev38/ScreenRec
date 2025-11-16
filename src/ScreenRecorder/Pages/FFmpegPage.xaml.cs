using System.Windows;
using System.Windows.Input;
using ScreenRecorder.ViewModels;
using ScreenRecorder.Views;

namespace ScreenRecorder
{
    public partial class FFmpegPage
    {
        void FFmpegDownload(object Sender, RoutedEventArgs E)
        {
            FFmpegDownloaderWindow.ShowInstance();
        }

        void SelectFFmpegFolder(object Sender, MouseButtonEventArgs E)
        {
            if (DataContext is MainViewModel vm)
            {
                vm.SelectFFmpegFolderCommand.ExecuteIfCan();
            }
        }
    }
}


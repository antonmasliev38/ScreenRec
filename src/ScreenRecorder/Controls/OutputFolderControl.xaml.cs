using System.Windows.Input;
using ScreenRecorder.ViewModels;

namespace ScreenRecorder
{
    public partial class OutputFolderControl
    {
        public OutputFolderControl()
        {
            InitializeComponent();
        }

        void SelectTargetFolder(object Sender, MouseButtonEventArgs E)
        {
            if (DataContext is MainViewModel vm)
            {
                vm.SelectOutputFolderCommand.ExecuteIfCan();
            }
        }
    }
}


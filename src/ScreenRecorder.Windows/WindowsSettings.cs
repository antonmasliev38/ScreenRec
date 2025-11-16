namespace ScreenRecorder.Windows
{
    public class WindowsSettings : PropertyStore
    {
        public bool UseGdi
        {
            get => Get(false);
            set => Set(value);
        }
    }
}

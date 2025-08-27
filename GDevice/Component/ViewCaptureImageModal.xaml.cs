using System.Diagnostics;
using System.Windows;
using System.Windows.Media.Imaging;

namespace GDevice.Component
{
    /// <summary>
    /// Interaction logic for ViewCaptureImageModal.xaml
    /// </summary>
    public partial class ViewCaptureImageModal : Window
    {
        public string filePath;
        private BitmapSource _bitmapSource;
        public ViewCaptureImageModal()
        {
            InitializeComponent();
        }
        private void HandleOpenFileInFolder(object sender, RoutedEventArgs e)
        {
            var downloadItemFilePath = filePath;
            if (!string.IsNullOrEmpty(downloadItemFilePath))
            {
                Process.Start(downloadItemFilePath);
            }
        }

        public void SetData(BitmapSource image, string filePath, string Name) {
            CaptureImage.Source = image;
            _bitmapSource = image;
            this.filePath = filePath;
            this.CaptureImageName.Text = Name;
            this.Show();
        }

        private void MetroWindow_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            e.Cancel = true;
            CaptureImage.Source = null;
            if (_bitmapSource != null)
            {
                _bitmapSource = null;
            }

            filePath = "";
            this.Hide();
        }

    }
}

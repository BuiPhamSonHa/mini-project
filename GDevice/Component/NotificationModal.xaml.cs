using System;
using System.Timers;
using System.Windows;
using Timer = System.Timers.Timer;

namespace GDevice.Component
{
    /// <summary>
    /// Interaction logic for NotificationModal.xaml
    /// </summary>
    public partial class NotificationModal : Window
    {
        private Timer _autoCloseTime { get; set; }
        private bool _isAutoClose { get; set; }
        public NotificationModal(bool isAutoClose = true)
        {
            InitializeComponent();
            _autoCloseTime = new Timer();
            _autoCloseTime.Interval = 7000;
            _autoCloseTime.Elapsed += _autoCloseTime_Elapsed;
            _isAutoClose = isAutoClose;
        }

        private void _autoCloseTime_Elapsed(object sender, ElapsedEventArgs e)
        {
            Dispatcher.BeginInvoke((Action)(() =>
            {
                this.Close();
            }));
        }

        public void SetMessage(string message)
        {
            Dispatcher.BeginInvoke((Action)(() =>
            {
                this.MessageText.Text = message;
                if(string.IsNullOrEmpty(message) == false)
                {
                    var isHasLink = message.ToLower().Contains("link nhóm");
                    if (isHasLink == false) return;
                    var messageArr = message.Split(new string[] { "Link nhóm " }, StringSplitOptions.None);
                    if(messageArr.Length > 1)
                    {
                        this.MessageText.Text = messageArr[0];
                        this.GroupHyperLink.Text = messageArr[1];
                        this.MessageTextLink.Visibility = Visibility.Visible;
                    }
                }
            }));
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (_isAutoClose)
            {
                _autoCloseTime.Start();
            }
        }

        private void Window_Unloaded(object sender, RoutedEventArgs e)
        {
            _autoCloseTime.Stop();
        }

        private void GroupHyperLink_Click(object sender, RoutedEventArgs e)
        {
          
        }

        private void GroupHyperLink_PreviewMouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            System.Diagnostics.Process.Start(this.GroupHyperLink.Text);
        }
    }
}

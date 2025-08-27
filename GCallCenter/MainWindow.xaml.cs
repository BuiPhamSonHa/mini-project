using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using GCallCenter.ViewModels;


namespace GCallCenter
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow
    {
        private MainWindowViewModel _vm;

        public MainWindow()
        {
            InitializeComponent();
            _vm = new MainWindowViewModel();
            this.DataContext = _vm;
        }

        private void MainWindow_OnLoaded(object sender, RoutedEventArgs e)
        {
            this.AppTitleTxt.Text = $"GCaller {App.AppVersion}";
        }


        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void DragArea_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                this.DragMove(); // Di chuyển cửa sổ
            }
        }

        /// <summary>
        /// Xử lý sự kiện khi user login thành công
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void AuthenticationModule_OnLoginSuccess(object sender, EventArgs e)
        {
            DoEnterMainScreen();
        }

        public void DoEnterMainScreen()
        {
            _vm.Screen = "main_screen";
            this.Height = 600;
            this.MainModule.Init(this);
        }

        private void MainWindow_OnClosing(object sender, CancelEventArgs e)
        {
            this.MainModule.Exit();
        }

        private void MainModule_OnExpand(object sender, EventArgs e)
        {
            Dispatcher.Invoke(DispatcherPriority.Input, () =>
            {
                this.Width = 1000;
            });
        }

        public void SetTitleBarBackground(SolidColorBrush solidColorBrush)
        {
            Dispatcher.Invoke(() =>
            {
                this.TitleBarBorder.Background = solidColorBrush;

            });
        }

        private void MainModule_OnCollapse(object sender, EventArgs e)
        {
            Dispatcher.Invoke(DispatcherPriority.Input, () =>
            {
                this.Width = 350;
            });
        }
    }
}
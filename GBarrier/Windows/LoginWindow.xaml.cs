using MahApps.Metro.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace GBarrier.Windows
{
    /// <summary>
    /// Interaction logic for LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : MetroWindow
    {
        MainWindow mainWindow = new MainWindow();
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            CheckLogin();
        }

        private void CheckLogin()
        {
            var username = "admin";
            var password = "admin@123";

            var requestUserName = AccountTextBox.Text;
            var requestPasword = PasswordTextBox.Password;
            if (string.IsNullOrEmpty(requestUserName) || string.IsNullOrEmpty(requestPasword)) return;
            if(requestUserName == username && requestPasword == password)
            {
                // Đăng nhập thành công
                this.Close();
                mainWindow.Show();
            }
        }

        private void PasswordTextBox_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.Enter) return;
            e.Handled = true;
            CheckLogin();
        }
    }
}

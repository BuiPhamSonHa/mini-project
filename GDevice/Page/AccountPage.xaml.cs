using GDevice.ViewModel;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace GDevice.Page
{
    /// <summary>
    /// Interaction logic for AccountPage.xaml
    /// </summary>
    public partial class AccountPage : UserControl
    {
        public AccountPageViewModel vm;
        public AccountPage()
        {
            InitializeComponent();
            DataContext = new AccountPageViewModel();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            vm = DataContext as AccountPageViewModel;
            if(MainWindow.user != null && MainWindow.user.info != null)
            {
                var userInfo = MainWindow.user.info;
                vm.FullName = userInfo.fullname;
                if(userInfo.image_profile != null)
                {
                    BitmapImage bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(userInfo.image_profile, UriKind.Absolute);
                    bitmap.EndInit();
                    vm.Avatar = bitmap;
                }
                
                vm.Phone = userInfo.primary_phone;
                vm.Email = userInfo.primary_email;
                vm.Gender = userInfo.gender == "male" ? "Nam" : "Nữ";
                vm.Dob = userInfo.birthdate;
                if (MainWindow.ListStationDict.ContainsKey(userInfo.station_id))
                {
                    vm.StationName = MainWindow.ListStationDict[userInfo.station_id].name;
                }
            }
            
        }

        private void SignOut_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.isSignOutFlag = true;
            MainWindow.Instance.Close();
            LoginWindow.Instance.logining = false;
            LoginWindow.Instance.AccountTextBox.Focus();
            if (!LoginWindow.Instance.SaveLoginInfoCheckbox.IsChecked.Value)
            {
                LoginWindow.Instance.PasswordTextBox.Password = "";
            }
            LoginWindow.Instance.Show();
        }
    }
}

using System.Windows;
using System.Windows.Controls;

namespace GDevice.Component
{
    /// <summary>
    /// Interaction logic for LoginSettingModal.xaml
    /// </summary>
    public partial class LoginSettingModal
    {
        private bool FormLoaded = false;
        public LoginSettingModal()
        {
            InitializeComponent();
        }

        private void MetroWindow_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            e.Cancel = true;
            this.Visibility = Visibility.Hidden;
        }

        private void MetroWindow_Loaded(object sender, RoutedEventArgs e)
        {
            FormLoaded = true;
        }

        private void EnvComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (FormLoaded)
            {
                var cbItem = (ComboBoxItem)EnvComboBox.SelectedItem;
                if (cbItem != null)
                {
                    var env = cbItem.Content.ToString();
                    if (string.IsNullOrEmpty(env)) return;
                    if (env == "Production")
                    {
                        App.MyEnv = App.ProductionEnv;
                    }
                    else if (env == "Lab")
                    {
                        App.MyEnv = App.LabEnv;
                    }
                }
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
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

namespace GEntrance.Views
{
    /// <summary>
    /// Interaction logic for CarManageWindow.xaml
    /// </summary>
    public partial class CarManageWindow
    {
        public CarManageWindow()
        {
            InitializeComponent();
        }

        private void CarManageWindow_OnClosing(object sender, CancelEventArgs e)
        {
            this.Hide();
            e.Cancel = true;
        }

        private void CarManageWindow_OnLoaded(object sender, RoutedEventArgs e)
        {
            
        }
    }
}

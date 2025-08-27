using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GalaSoft.MvvmLight;

namespace GCallCenter.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        private string _screen = "login_screen";

        public string Screen
        {
            get => _screen; 
            set
            {
                _screen = value;
                RaisePropertyChanged();
            }
        }
    }
}

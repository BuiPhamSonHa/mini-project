using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace GDevice.ViewModel
{
    public class AreaStationTagViewModel : INotifyPropertyChanged
    {
        public string Id { get; set; }
        private string _name;
        private bool _isSelected;

        public string Name
        {
            get => this._name;
            set
            {
                if (value == this._name) return;
                this._name = value;
                NotifyPropertyChanged("Name");
            }
        }

        public bool IsSelected
        {
            get => this._isSelected;
            set
            {
                if (value == this._isSelected) return;
                this._isSelected = value;
                NotifyPropertyChanged("IsSelected");
            }
        }


        public void NotifyPropertyChanged(string propName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
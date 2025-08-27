using GDevice.Common.BusinessModel;
using System.ComponentModel;

namespace GDevice.Common.UIModel
{
    public class BookMarkModel : INotifyPropertyChanged
    {
        public UserLayout Tag { get; set; }
        private string _name;
        public string Name
        {
            get { return this._name; }
            set
            {
                if (value != this._name)
                {
                    this._name = value;
                    NotifyPropertyChanged("Name");
                }
            }
        }
        public void NotifyPropertyChanged(string propName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }

        public event PropertyChangedEventHandler PropertyChanged;

    }
}

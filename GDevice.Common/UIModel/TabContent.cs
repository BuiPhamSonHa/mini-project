using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDevice.Common.UIModel
{
    public class TabContent : INotifyPropertyChanged
    {
        private string _header;
        private readonly object _content;

        public TabContent(string header, object content)
        {
            _header = header;
            _content = content;
        }

        public string Header
        {
            get { return _header; }
            set { _header = value; NotifyPropertyChanged("Header"); }
        }

        public object Content
        {
            get { return _content; }
        }
        public void NotifyPropertyChanged(string propName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}

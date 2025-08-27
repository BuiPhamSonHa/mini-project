using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GalaSoft.MvvmLight;
using DateTime = System.DateTime;

namespace GCallCenter.ViewModels
{
    public class CallHistoryByDayModel : ViewModelBase
    {
        private string _displayDateTime;
        private DateTime _historyDateTime;
        private ObservableCollection<ContactModel> _contacts;
        public DateTime HistoryDateTime
        {
            get => _historyDateTime;
            set
            {
                _historyDateTime = value;
                if (DateTime.Today == new DateTime(_historyDateTime.Year, _historyDateTime.Month, _historyDateTime.Day))
                {
                    DisplayDateTime = "Hôm nay";
                }
                else
                {
                    DisplayDateTime = _historyDateTime.ToString("dd/MM/yyyy");
                }
            }
        }

        public string DisplayDateTime
        {
            get => _displayDateTime;
            set
            {
                _displayDateTime = value;
                RaisePropertyChanged();
            }
        }

        public ObservableCollection<ContactModel> Contacts
        {
            get => _contacts;
            set
            {
                _contacts = value;
                RaisePropertyChanged();
            }
        }
    }
}

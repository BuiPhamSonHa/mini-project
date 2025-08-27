using GalaSoft.MvvmLight;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using MahApps.Metro.IconPacks;

namespace GCallCenter.ViewModels
{
    public class ContactModel : ViewModelBase
    {
        private string _destination;
        private string _destinationType;
        private bool _isContact;
        private ObservableCollection<ContactHistoryModel> _histories;
        private ContactHistoryModel _lastContactHistoryModel;
        private bool _isHover;
        private SolidColorBrush _hoverBackground = Brushes.Transparent;
        public string Destination
        {
            get => _destination;
            set
            {
                _destination = value;
                RaisePropertyChanged();
            }
        }

        public string DestinationType
        {
            get => _destinationType;
            set
            {
                _destinationType = value;
                RaisePropertyChanged();
            }
        }


        public bool IsContact
        {
            get => _isContact;
            set
            {
                _isContact = value;
                RaisePropertyChanged();
            }
        }

        public DateTime LastActiveDateTime { get; set; }

        public ObservableCollection<ContactHistoryModel> Histories
        {
            get => _histories;
            set
            {
                _histories = value;
                RaisePropertyChanged();
            }
        }
        
        public ContactHistoryModel LastContactHistoryModel
        {
            get => _lastContactHistoryModel;
            set
            {
                _lastContactHistoryModel = value;
                RaisePropertyChanged();
            }
        }


        public SolidColorBrush HoverBackground
        {
            get => _hoverBackground;
            set
            {
                _hoverBackground = value;
                RaisePropertyChanged();
            }
        }

        public bool IsHover
        {
            get => _isHover;
            set
            {
                _isHover = value;
                HoverBackground = _isHover ? Brushes.WhiteSmoke : Brushes.Transparent;
                RaisePropertyChanged();
            }
        }

    }

    public class CallType
    {
        public const string Outgoing = "out_going";
        public const string Ingoing = "in_going";
        public const string Missed = "missed";
    }
    public class CallStatus
    {
        public const string Accepted = "accepted";
        public const string Failed = "failed";
    }

    public class ContactHistoryModel : ViewModelBase
    {
        private string _destination;
        private string _from;
        private DateTime _createdDateTime;
        private string _status;
        private string _reason;
        private string _callType;
        private PackIconMaterialDesignKind _callTypeKind;
        private SolidColorBrush _callTypeForeground = Brushes.Black;
        

        public string Destination
        {
            get => _destination;
            set
            {
                _destination = value;
                RaisePropertyChanged();
            }
        }

        public string From
        {
            get => _from;
            set
            {
                _from = value;
                RaisePropertyChanged();
            }
        }

        public DateTime CreatedDateTime
        {
            get => _createdDateTime;
            set
            {
                _createdDateTime = value;
                RaisePropertyChanged();
            }
        }

        public string Status
        {
            get => _status;
            set
            {
                _status = value;
                if (_status == CallStatus.Accepted)
                {
                    CallTypeForeground = App.AppResources.AccentGreenBrush;
                }
                else
                {
                    CallTypeForeground = App.AppResources.AccentRedBrush;
                }
                RaisePropertyChanged();
            }
        }

        public string Reason
        {
            get => _reason;
            set
            {
                _reason = value;
                RaisePropertyChanged();
            }
        }

        public string CallType
        {
            get => _callType;
            set
            {
                _callType = value;
                if (_callType == ViewModels.CallType.Outgoing)
                {
                    CallTypeKind = PackIconMaterialDesignKind.CallMade;
                }
                else if (_callType == ViewModels.CallType.Ingoing)
                {
                    CallTypeKind = PackIconMaterialDesignKind.CallReceived;
                }
                else if (_callType == ViewModels.CallType.Missed)
                {
                    CallTypeKind = PackIconMaterialDesignKind.CallMissed;
                }
            }
        }
        public PackIconMaterialDesignKind CallTypeKind
        {
            get => _callTypeKind;
            set
            {
                _callTypeKind = value;
                RaisePropertyChanged();
            }
        }

        public SolidColorBrush CallTypeForeground
        {
            get => _callTypeForeground;
            set
            {
                _callTypeForeground = value;
                RaisePropertyChanged();
            }
        }

    }
}

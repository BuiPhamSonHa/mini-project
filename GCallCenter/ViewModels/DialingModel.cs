using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using GalaSoft.MvvmLight;
using SIPSorcery.SIP.App;

namespace GCallCenter.ViewModels
{
    public class DialingModel : ViewModelBase
    {
        public const string Calling = "calling";
        public const string CallEnded = "call_ended";
        public const string BusyHere = "busy_here";
        public const string Accepted = "accepted";
        public const string Incoming = "incoming";
        public const string Unauthorised = "unauthorised";

        private bool _isRemote = false;

        public bool IsRemote
        {
            get => _isRemote;
            set
            {
                _isRemote = value;
                RaisePropertyChanged();
            }
        }

        private MainModuleModel _mainModuleModel;

        public MainModuleModel MainModuleModel
        {
            get => _mainModuleModel;
            set
            {
                _mainModuleModel = value;
                RaisePropertyChanged();
            }
        }

        public SIPServerUserAgent SIPServerUserAgent { get; set; }
        public SIPUserAgent SipUserAgent { get; set; }
        public ContactHistoryModel CurrentContactHistory { get; set; }

        public DateTime InitDateTime {get; set;}

        public DateTime CreateDateTime { get; set; } 

        public DialingModel()
        {
            InitDateTime = DateTime.Now;
            CreateDateTime = DateTime.Now;
        }

        private string _stateReasonTxt;

        public string StateReasonTxt
        {
            get => _stateReasonTxt;
            set
            {
                _stateReasonTxt = value;
                RaisePropertyChanged();
            }
        }

        private string _state;

        public string State
        {
            get => _state;
            set
            {
                _state = value;
                if (_state == Calling)
                {
                    StateTxt = "Calling";
                    StateBackgroundColor = App.AppResources.SecondaryGreenBrush;
                }
                else if (_state == CallEnded)
                {
                    StateTxt = "Call Ended";
                    StateBackgroundColor = App.AppResources.AccentRedBrush;
                }
                else if (_state == Incoming)
                {
                    StateTxt = "Incoming";
                    StateBackgroundColor = App.AppResources.SecondaryGreenBrush;
                }
                else if (_state == BusyHere)
                {
                    StateTxt = "Busy Here";
                    StateBackgroundColor = App.AppResources.AccentRedBrush;
                }
                else if (_state == Accepted)
                {
                    StateTxt = "Accepted";
                    StateBackgroundColor = App.AppResources.AccentGreenBrush;
                }
                else if (_state == Unauthorised)
                {
                    StateTxt = "Not allow";
                    StateBackgroundColor = App.AppResources.AccentRedBrush;
                }
                RaisePropertyChanged();
            }
        }



        private SolidColorBrush _ringingTime;

        public SolidColorBrush RingingTime
        {
            get => _ringingTime;
            set
            {
                _ringingTime = value;
                RaisePropertyChanged();
            }
        }

        private string _stateTxt;

        public string StateTxt
        {
            get => _stateTxt;
            set
            {
                _stateTxt = value;
                RaisePropertyChanged();
            }
        }

        private SolidColorBrush _stateBackgroundColor;

        public SolidColorBrush StateBackgroundColor
        {
            get => _stateBackgroundColor;
            set
            {
                _stateBackgroundColor = value;
                RaisePropertyChanged();
            }
        }


        private string _destination = "0988289272";

        public string Destination
        {
            get => _destination;
            set
            {
                _destination = value;
                RaisePropertyChanged();
            }
        }

        private string _from = "va@ghtk.com";

        public string From
        {
            get => _from;
            set
            {
                _from = value;
                RaisePropertyChanged();
            }
        }

        private string _duration = "00:00";

        public string Duration
        {
            get => _duration;
            set
            {
                _duration = value;
                RaisePropertyChanged();
            }
        }
    }
}

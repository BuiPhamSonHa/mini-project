using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using GalaSoft.MvvmLight;
using GCallCenter.Dto;
using MahApps.Metro.IconPacks;

namespace GCallCenter.ViewModels
{
    public class MainModuleModel : ViewModelBase
    {

        private bool _isShowManageAccount;

        public bool IsShowManageAccount
        {
            get => _isShowManageAccount;
            set
            {
                _isShowManageAccount = value;

                RaisePropertyChanged();
            }
        }

        private bool _isShowDialPad;

        public bool IsShowDialPad
        {
            get => _isShowDialPad;
            set
            {
                _isShowDialPad = value;
                
                RaisePropertyChanged();
            }
        }

        private bool _isRegistered = true;

        public bool IsRegistered
        {
            get => _isRegistered;
            set
            {
                _isRegistered = value;
                if (_isRegistered)
                {
                    IsRegisteredForegroundColor = App.AppResources.AccentGreenBrush;
                    IsRegisteredIconKind = PackIconMaterialDesignKind.CheckCircle;
                }
                else
                {
                    IsRegisteredForegroundColor = App.AppResources.AccentRedBrush;
                    IsRegisteredIconKind = PackIconMaterialDesignKind.Cancel;
                }
                RaisePropertyChanged();
            }
        }

        private string _isRegisteredMessage = string.Empty;

        public string IsRegisteredMessage
        {
            get => _isRegisteredMessage;
            set
            {
                _isRegisteredMessage = value;
                RaisePropertyChanged();
            }
        }

        private SolidColorBrush _isRegisteredForegroundColor = App.AppResources.AccentRedBrush;

        public SolidColorBrush IsRegisteredForegroundColor
        {
            get => _isRegisteredForegroundColor;
            set
            {
                _isRegisteredForegroundColor = value;
                RaisePropertyChanged();
            }
        }

        private PackIconMaterialDesignKind _isRegisteredIconKind = PackIconMaterialDesignKind.Cancel;

        public PackIconMaterialDesignKind IsRegisteredIconKind
        {
            get => _isRegisteredIconKind;
            set
            {
                _isRegisteredIconKind = value;
                RaisePropertyChanged();
            }
        }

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

        private string _dialContact;

        public string DialContact
        {
            get => _dialContact;
            set
            {
                _dialContact = value;
                RaisePropertyChanged();
            }
        }

        private AccountModel _selectedAccountDataSource;
        public AccountModel SelectedAccountDataSource
        {
            get => _selectedAccountDataSource;
            set
            {
                _selectedAccountDataSource = value;
                RaisePropertyChanged();
            }
        }

        private ObservableCollection<AccountModel> _accountDataSource = new ObservableCollection<AccountModel>();

        public ObservableCollection<AccountModel> AccountDataSource
        {
            get => _accountDataSource;
            set
            {
                _accountDataSource = value;
                RaisePropertyChanged();
            }
        }


        private DialingModel _selectedDialDataSource;
        public DialingModel SelectedDialDataSource
        {
            get => _selectedDialDataSource;
            set
            {
                _selectedDialDataSource = value;
                RaisePropertyChanged();
            }
        }

        private ObservableCollection<DialingModel> _dialDataSource = new ObservableCollection<DialingModel>();

        public ObservableCollection<DialingModel> DialDataSource
        {
            get => _dialDataSource;
            set
            {
                _dialDataSource = value;
                RaisePropertyChanged();
            }
        }

        private ObservableCollection<CallHistoryByDayModel> _dialHistoryDataSource = new ObservableCollection<CallHistoryByDayModel>();

        public ObservableCollection<CallHistoryByDayModel> DialHistoryDataSource
        {
            get => _dialHistoryDataSource;
            set
            {
                _dialHistoryDataSource = value;
                RaisePropertyChanged();
            }
        }


        private GridLength _dialingRegionHeight = new GridLength(0);

        public GridLength DialingRegionHeight
        {
            get => _dialingRegionHeight;
            set
            {
                _dialingRegionHeight = value;
                RaisePropertyChanged();
            }
        }

        public void ShowDialingRegion(bool isShow)
        {
            if (this.DialDataSource.Count == 0 || isShow == false)
                DialingRegionHeight = new GridLength(0);
            else
            {

                DialingRegionHeight = new GridLength(DialDataSource.Count * 57 + 22);
            }
        }
    }
}

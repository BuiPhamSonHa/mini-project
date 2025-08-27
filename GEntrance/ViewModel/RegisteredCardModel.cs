using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GalaSoft.MvvmLight;

namespace GEntrance.ViewModel
{
    public class RegisteredCardModel : ViewModelBase
    {

        public bool  IsEdit { get; set; }

        private uint _cardNumber;

        public uint CardNumber
        {
            get => _cardNumber;
            set
            {
                _cardNumber = value;
                RaisePropertyChanged();
            }
        }

        private string _username;

        public string Username
        {
            get => _username;
            set
            {
                _username = value;
                RaisePropertyChanged();
            }
        }

        private uint _password = 04101994;

        public uint Password
        {
            get => _password;
            set
            {
                _password = value;
                RaisePropertyChanged();
            }
        }

        private string _fullname;

        public string Fullname
        {
            get => _fullname;
            set
            {
                _fullname = value;
                RaisePropertyChanged();
            }
        }

        private string _licensePlate;

        public string LicensePlate
        {
            get => _licensePlate;
            set
            {
                _licensePlate = value;
                RaisePropertyChanged();
            }
        }

        private string _department;

        public string Department
        {
            get => _department;
            set
            {
                _department = value;
                RaisePropertyChanged();
            }
        }

        private bool _checkCard = true;

        public bool CheckCard
        {
            get => _checkCard;
            set
            {
                _checkCard = value;
                RaisePropertyChanged();
            }
        }
    }
}

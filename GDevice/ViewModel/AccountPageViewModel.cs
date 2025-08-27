using System.ComponentModel;
using System.Windows.Media.Imaging;

namespace GDevice.ViewModel
{
    public class AccountPageViewModel : INotifyPropertyChanged
    {
        #region Private Property
        private string _fullName;
        private string _email;
        private string _phone;
        private string _dob;
        private string _gender;
        private string _stationName;
        private BitmapImage _avatar;


        #endregion


        public AccountPageViewModel()
        {

        }

        public BitmapImage Avatar
        {
            get { return this._avatar; }
            set
            {
                this._avatar = value;
                NotifyPropertyChanged("Avatar");
            }
        }
        public string FullName
        {
            get { return this._fullName; }
            set
            {
                if (value != this._fullName)
                {
                    this._fullName = value;
                    NotifyPropertyChanged("FullName");
                }
            }
        }

        public string Email
        {
            get { return this._email; }
            set
            {
                if (value != this._email)
                {
                    this._email = value;
                    NotifyPropertyChanged("Email");
                }
            }
        }

        public string Phone
        {
            get { return this._phone; }
            set
            {
                if (value != this._phone)
                {
                    this._phone = value;
                    NotifyPropertyChanged("Phone");
                }
            }
        }

        public string Dob
        {
            get { return this._dob; }
            set
            {
                if (value != this._dob)
                {
                    this._dob = value;
                    NotifyPropertyChanged("Dob");
                }
            }
        }
        public string Gender
        {
            get { return this._gender; }
            set
            {
                if (value != this._gender)
                {
                    this._gender = value;
                    NotifyPropertyChanged("Gender");
                }
            }
        }
        public string StationName
        {
            get { return this._stationName; }
            set
            {
                if (value != this._stationName)
                {
                    this._stationName = value;
                    NotifyPropertyChanged("StationName");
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

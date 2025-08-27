using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GalaSoft.MvvmLight;

namespace GEntrance.ViewModel
{
    public class CardManagementWindowViewModel : ViewModelBase
    {
        private ObservableCollection<RegisteredCardModel> _registeredCards;

        public ObservableCollection<RegisteredCardModel> RegisteredCards
        {
            get => _registeredCards;
            set
            {
                _registeredCards = value;
                RaisePropertyChanged();
            }
        }

        private RegisteredCardModel _selectedRegisteredCard = new RegisteredCardModel();

        public RegisteredCardModel SelectedRegisteredCard
        {
            get => _selectedRegisteredCard;
            set
            {
                _selectedRegisteredCard = value;
                RaisePropertyChanged();
            }
        }

        private string _modalHeader = "Tạo thẻ mới";

        public string ModalHeader
        {
            get => _modalHeader;
            set
            {
                _modalHeader = value;
                RaisePropertyChanged();
            }
        }
    }
}

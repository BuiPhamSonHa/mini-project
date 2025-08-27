using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GalaSoft.MvvmLight;

namespace GEntrance.ViewModel
{
    public class HumanWindowViewModel : ViewModelBase
    {
        private GateItem _gateItemOne = new GateItem();

        public GateItem GateItemOne
        {
            get => _gateItemOne;
            set
            {
                _gateItemOne = value;
                RaisePropertyChanged();
            }
        }

        private GateItem _gateItemTwo;

        public GateItem GateItemTwo
        {
            get => _gateItemTwo;
            set
            {
                _gateItemTwo = value;
                RaisePropertyChanged();
            }
        }
    }
}

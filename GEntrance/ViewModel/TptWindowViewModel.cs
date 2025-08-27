using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using GalaSoft.MvvmLight;

namespace GEntrance.ViewModel
{
    public class TptWindowViewModel : ViewModelBase
    {

        private string _gateName = "Cổng số 1";

        public string GateName
        {
            get => _gateName;
            set
            {
                _gateName = value;
                RaisePropertyChanged();
            }
        }


        private LineItem _lineOne = new LineItem();
        /// <summary>
        /// Line
        /// </summary>
        public LineItem LineOne
        {
            get => _lineOne;
            set
            {
                _lineOne = value;
                RaisePropertyChanged();
            }
        }

        private LineItem _lineTwo = new LineItem();

        public LineItem LineTwo
        {
            get => _lineTwo;
            set
            {
                _lineTwo = value;
                RaisePropertyChanged();
            }
        }



        private LineItem _lineThree = new LineItem();

        public LineItem LineThree
        {
            get => _lineThree;
            set
            {
                _lineThree = value;
                RaisePropertyChanged();
            }
        }

        private LineItem _lineFour = new LineItem();

        public LineItem LineFour
        {
            get => _lineFour;
            set
            {
                _lineFour = value;
                RaisePropertyChanged();
            }
        }
        private string _connectComportStatus = "Chưa kết nối";

        public string ConnectComportStatus
        {
            get => _connectComportStatus;
            set
            {
                _connectComportStatus = value;
                RaisePropertyChanged();
            }
        }

        private SolidColorBrush _connectComportStatusForeground = Brushes.Red;

        public SolidColorBrush ConnectComportStatusForeground
        {
            get => _connectComportStatusForeground;
            set
            {
                _connectComportStatusForeground = value;
                RaisePropertyChanged();
            }
        }
    }
}

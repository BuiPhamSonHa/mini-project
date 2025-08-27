using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using GalaSoft.MvvmLight;
using GEntrance.Dto;
using GEntrance.Utils;

namespace GEntrance.ViewModel
{
    /// <summary>
    /// Mỗi class tương ứng với 1 line của 1 cổng
    /// </summary>
    public class LineItem : ViewModelBase
    {
        /// <summary>
        /// Mã line
        /// </summary>
        public int Id { get; set; }

        public int DoorNo { get; set; }


        private Readertem _selectedReader;
        /// <summary>
        /// Reader đang hiển thị
        /// In/Out
        /// </summary>
        public Readertem SelectedReader
        {
            get => _selectedReader;
            set
            {
                _selectedReader = value;
                RaisePropertyChanged();
            }
        }

        public LineItem()
        {
            ReaderIn = new Readertem(this);
            ReaderOut = new Readertem(this);
        }

        private Readertem _readerIn;
        /// <summary>
        /// Reader In của line
        /// In/Out
        /// </summary>
        public Readertem ReaderIn
        {
            get => _readerIn;
            set
            {
                _readerIn = value;
                RaisePropertyChanged();
            }
        }


        private Readertem _readerOut;
        /// <summary>
        /// Reader Out của line
        /// In/Out
        /// </summary>
        public Readertem ReaderOut
        {
            get => _readerOut;
            set
            {
                _readerOut = value;
                RaisePropertyChanged();
            }
        }

        private string _detectOverviewMessage = "Không có hình ảnh";
        /// <summary>
        /// Ảnh toàn cảnh
        /// In/Out
        /// </summary>
        public string DetectOverviewMessage
        {
            get => _detectOverviewMessage;
            set
            {
                _detectOverviewMessage = value;
                RaisePropertyChanged();
            }
        }

        private string _detectLicenseMessage = "Không có hình ảnh";
        /// <summary>
        /// Ảnh toàn cảnh
        /// In/Out
        /// </summary>
        public string DetectLicenseMessage
        {
            get => _detectLicenseMessage;
            set
            {
                _detectLicenseMessage = value;
                RaisePropertyChanged();
            }
        }

        private string _detectCheckInOverviewMessage = "Không có hình ảnh";
        /// <summary>
        /// Ảnh toàn cảnh
        /// In/Out
        /// </summary>
        public string DetectCheckInOverviewMessage
        {
            get => _detectCheckInOverviewMessage;
            set
            {
                _detectCheckInOverviewMessage = value;
                RaisePropertyChanged();
            }
        }

        private string _detectCheckInLicenseMessage = "Không có hình ảnh";
        /// <summary>
        /// Ảnh toàn cảnh
        /// In/Out
        /// </summary>
        public string DetectCheckInLicenseMessage
        {
            get => _detectCheckInLicenseMessage;
            set
            {
                _detectCheckInLicenseMessage = value;
                RaisePropertyChanged();
            }
        }


        public void InitEvents()
        {
            ReaderIn.OnCardTrigger += Reader_OnCardTrigger;
            ReaderOut.OnCardTrigger += Reader_OnCardTrigger;
        }

        private void Reader_OnCardTrigger(Readertem item)
        {
            this.SelectedReader = item;
        }

        public void ResetCheckIn()
        {
            this.DetectCheckInLicenseMessage = Constants.NoImage;
            this.DetectCheckInOverviewMessage = Constants.NoImage;
        }
    }
}

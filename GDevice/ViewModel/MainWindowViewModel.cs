using Dragablz;
using GDevice.Common.UIModel;
using GDevice.Common.Utils;
using GDevice.Mvvm;
using GDevice.Page;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Input;

namespace GDevice.ViewModel
{
    public class MainWindowViewModel : INotifyPropertyChanged
    {
        #region Private Property
        private readonly IInterTabClient _interTabClient;
        private readonly ObservableCollection<TabContent> _tabContents = new ObservableCollection<TabContent>();
  
        /// <summary>
        /// Add new Tab Command
        /// </summary>
        private ICommand _addNewTabCommand;

        #endregion

        public static MainWindowViewModel instance;

        public MainWindowViewModel()
        {
            _interTabClient = new DefaultInterTabClient();
        }

        public ICommand AddNewTabCommand
        {
            get
            {
                return _addNewTabCommand ??= new CommandHandler(() => HandleClickAddNewTab(null), true);
            }
        }

        public void HandleClickAddNewTab(TabContent? tabContent)
        {
            if (tabContent != null) {
                var tabAdded = instance.TabContents.FirstOrDefault(x => x.Header == tabContent.Header);
                if(tabAdded != null)
                {
                    MainWindow.Instance.InitialTabablzControl.SelectedItem = tabAdded;
                }
                else
                {
                    if (tabContent.Header == Constants.LIVESTREAM_TAB_PAGE)
                    {
                        tabContent = new TabContent(Constants.LIVESTREAM_TAB_PAGE, new LiveStreamPage());
                        MainWindow.MainTabs[Constants.LIVESTREAM_TAB_PAGE] = tabContent;
                    } else if (tabContent.Header == Constants.PLAYBACK_TAB_PAGE)
                    {
                        tabContent = new TabContent(Constants.PLAYBACK_TAB_PAGE, new PlaybackPage());
                        MainWindow.MainTabs[Constants.PLAYBACK_TAB_PAGE] = tabContent;
                    }
                    else if (tabContent.Header == Constants.ORDER_TAB_PAGE)
                    {
                        tabContent = new TabContent(Constants.ORDER_TAB_PAGE, new VideoOrderPage());
                        MainWindow.MainTabs[Constants.ORDER_TAB_PAGE] = tabContent;
                    }
                    else if (tabContent.Header == Constants.ORDER_BAG_TAB_PAGE)
                    {
                        tabContent = new TabContent(Constants.ORDER_BAG_TAB_PAGE, new BagOrderPage());
                        MainWindow.MainTabs[Constants.ORDER_BAG_TAB_PAGE] = tabContent;
                    }
                    else if (tabContent.Header == Constants.GREEN_BOX_TAB_PAGE)
                    {
                        tabContent = new TabContent(Constants.GREEN_BOX_TAB_PAGE, new GreenBoxPage());
                        MainWindow.MainTabs[Constants.GREEN_BOX_TAB_PAGE] = tabContent;
                    }
                    else if (tabContent.Header == Constants.TRUCK_MONITORING_TAB_PAGE)
                    {
                        tabContent = new TabContent(Constants.TRUCK_MONITORING_TAB_PAGE, new TruckMonitoringPage());
                        MainWindow.MainTabs[Constants.TRUCK_MONITORING_TAB_PAGE] = tabContent;
                    }
                    else if (tabContent.Header == Constants.TRUCK_LIVESTREAM_TAB_PAGE)
                    {
                        tabContent = new TabContent(Constants.TRUCK_LIVESTREAM_TAB_PAGE, new TruckLiveStreamPage());
                        MainWindow.MainTabs[Constants.TRUCK_LIVESTREAM_TAB_PAGE] = tabContent;
                    }
                    else if (tabContent.Header == Constants.TRUCK_PLAYBACK_TAB_PAGE)
                    {
                        tabContent = new TabContent(Constants.TRUCK_PLAYBACK_TAB_PAGE, new TruckPlaybackPage());
                        MainWindow.MainTabs[Constants.TRUCK_PLAYBACK_TAB_PAGE] = tabContent;
                    }
                    else if (tabContent.Header == Constants.FIVES_TAB_PAGE)
                    {
                        tabContent = new TabContent(Constants.FIVES_TAB_PAGE, new FiveSPage());
                        MainWindow.MainTabs[Constants.FIVES_TAB_PAGE] = tabContent;
                    }
                    else if (tabContent.Header == Constants.HC_TAB_PAGE)
                    {
                        tabContent = new TabContent(Constants.HC_TAB_PAGE, new HcPage());
                        MainWindow.MainTabs[Constants.HC_TAB_PAGE] = tabContent;
                    }
                    instance.TabContents.Add(tabContent);
                    MainWindow.Instance.InitialTabablzControl.SelectedItem = tabContent;
                }
            }
            else {
                var tabAdded = instance.TabContents.FirstOrDefault(x => x.Header == Constants.DEFAULT_TAB_PAGE);
                if (tabAdded != null) {
                    MainWindow.Instance.InitialTabablzControl.SelectedItem = tabAdded;
                }
                else
                {
                    var newTab = (TabContent)NewItemFactory();
                    instance.TabContents.Add(newTab);
                    MainWindow.Instance.InitialTabablzControl.SelectedItem = newTab;
                }
            }
        }

        public static MainWindowViewModel CreateWithDefaultPage()
        {
            instance = new MainWindowViewModel();
            instance.TabContents.Add((TabContent)NewItemFactory());
            return instance;
        }

        public ObservableCollection<TabContent> TabContents
        {
            get { return _tabContents; }
        }

        public IInterTabClient InterTabClient
        {
            get { return _interTabClient; }
        }

        public static Func<object> NewItemFactory
        {
            get { return () => MainWindow.MainTabs[Constants.DEFAULT_TAB_PAGE]; }
        }


        private ObservableCollection<BookMarkModel> _bookmarks = new ObservableCollection<BookMarkModel>();

        public ObservableCollection<BookMarkModel> Bookmarks
        {
            get { return this._bookmarks; }
            set
            {
                if (value != this._bookmarks)
                {
                    this._bookmarks = value;
                    NotifyPropertyChanged("Bookmarks");
                }
            }
        }

        private string _bookmarkTitle = "Thêm Bookmark";

        public string BookmarkTitle
        {
            get { return this._bookmarkTitle; }
            set
            {
                if (value != this._bookmarkTitle)
                {
                    this._bookmarkTitle = value;
                    NotifyPropertyChanged("BookmarkTitle");
                }
            }
        }

        private string _bookmarkName;

        public string BookmarkName
        {
            get { return this._bookmarkName; }
            set
            {
                if (value != this._bookmarkName)
                {
                    this._bookmarkName = value;
                    NotifyPropertyChanged("BookmarkName");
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

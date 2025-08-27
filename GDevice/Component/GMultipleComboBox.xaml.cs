using GDevice.Common.Utils;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

namespace GDevice.Component
{

    public class DataSourceItemModel : INotifyPropertyChanged
    {
        public string Label { get; set; }
        public string Value { get; set; }

        private bool _isSelected;
        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                _isSelected = value;
                NotifyPropertyChanged("IsSelected");
            }
        }
        public void NotifyPropertyChanged(string propName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }

    /// <summary>
    /// Interaction logic for GMultipleComboBox.xaml
    /// </summary>
    public partial class GMultipleComboBox : UserControl, INotifyPropertyChanged
    {

        private static readonly RoutedEvent OnPopupClosedEvent = EventManager.RegisterRoutedEvent(
           "OnPopupClosed",
           RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(GMultipleComboBox));
        public event RoutedEventHandler OnPopupClosed
        {
            add => AddHandler(OnPopupClosedEvent, value);
            remove => RemoveHandler(OnPopupClosedEvent, value);
        }

        private static readonly RoutedEvent OnCheckedChangeEvent = EventManager.RegisterRoutedEvent(
            "OnCheckedChange",
            RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(GMultipleComboBox));
        public event RoutedEventHandler OnCheckedChange
        {
            add => AddHandler(OnCheckedChangeEvent, value);
            remove => RemoveHandler(OnCheckedChangeEvent, value);
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private ContentPresenter _selectedContentPresenter;

        public List<DataSourceItemModel> SelectedValues = new();

        public string SelectContentPlaceHolder { get; set; } = "";
        public string SelectContentPlaceHolderTip { get; set; } = "";

        public GMultipleComboBox()
        {
            InitializeComponent();
            _searchTimer.Interval = TimeSpan.FromMilliseconds(200);
            _searchTimer.Tick += _searchTimer_Tick;
        }

        private void _searchTimer_Tick(object sender, EventArgs e)
        {
            _searchTimer.Stop();
            Search();
        }


        private void Search()
        {
            Task.Run(() =>
            {
                // Execute search
                Dispatcher.Invoke(() =>
                {
                    if (string.IsNullOrEmpty(SearchText))
                    {
                        FItemsSource = _itemsSource;
                    }
                    else
                    {
                        var convertDest = Helpers.ConvertToUnSign(SearchText.ToLower().Trim());
                        FItemsSource = new ObservableCollection<DataSourceItemModel>(
                            _itemsSource
                                .Where(x => Helpers.ConvertToUnSign(x.Label.ToLower().Trim()).Contains(convertDest))
                                .Select(x=> {
                                    var finded = SelectedValues.FirstOrDefault(s => s.Value == x.Value);
                                    if(finded != null)
                                    {
                                        x.IsSelected = finded.IsSelected;
                                    }
                                    return x;
                        }).ToList());
                    }
                    GCombo.ItemsSource = FItemsSource;
                });
            });
        }

        private TextBox SearchBox { get; set; }
        private ItemsControl SelectedItemsControl { get; set; }
        private string SearchText { get; set; }
        private readonly DispatcherTimer _searchTimer = new();

        public ObservableCollection<DataSourceItemModel> FItemsSource { get; set; }

        private ObservableCollection<DataSourceItemModel> _itemsSource;
        public ObservableCollection<DataSourceItemModel> ItemsSource
        {
            get => _itemsSource;
            set
            {
                this._itemsSource = value;
                this.GCombo.ItemsSource = value;
                if (SearchBox != null)
                {
                    SearchBox.Text = "";
                }
            }
        }
        public bool IsSingle { get; set; }
        public bool IsTextSearchEnabled { get; set; }
        public string TextPath { get; set; }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            SearchBox = (sender as TextBox);
            if (SearchBox != null)
            {
                SearchText = SearchBox.Text.Trim();
            }
            _searchTimer.Stop();
            _searchTimer.Start();
        }

        private void SearchBox_FocusableChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            SearchBox = (sender as TextBox);
            SearchBox.Focus();
        }

        private void SearchBox_LostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            SearchBox = (sender as TextBox);
            SearchBox.Focus();
        }

        private void GCombo_DropDownOpened(object sender, EventArgs e)
        {
            var cb = (sender as ComboBox);
            var findSearchBox = cb.Template.FindName("SearchBox", cb);
            SelectedItemsControl = cb.Template.FindName("SelectedItemsControl", cb) as ItemsControl;
            if (_selectedContentPresenter == null) _selectedContentPresenter = cb.Template.FindName("ContentSite", cb) as ContentPresenter;
            if (findSearchBox != null)
            {
                SearchBox = findSearchBox as TextBox;
                Dispatcher.BeginInvoke(DispatcherPriority.Input,
                        new Action(delegate ()
                        {
                            SearchBox.Focus();
                            Keyboard.Focus(SearchBox);
                        })); ;
            }
            if (SelectedItemsControl != null)
            {
                SelectedItemsControl.ItemsSource = SelectedValues.Select(x => x.Label);
            }
        }

        private void CheckBox_Checked(object sender, RoutedEventArgs e)
        {
            if (sender is CheckBox { IsMouseOver: true } cb)
            {
                if(cb.DataContext is DataSourceItemModel item)
                {
                    item.IsSelected = true;
                    if (IsSingle)
                    {
                        // Chỉ cho select 1 option 1 lúc
                        if (SelectedValues.Count > 0)
                        {
                            SelectedValues[0].IsSelected = false;
                            SelectedValues.Clear();
                        }
                        SelectedValues.Add(item);
                    }
                    else
                    {
                        if (SelectedValues.Any(x => x.Value == item.Value)) return;
                        SelectedValues.Add(item);
                    }
                    SetSelectedContent();
                    if (OnCheckedChangeEvent == null) return;
                    var newEventArgs = new RoutedEventArgs(OnCheckedChangeEvent);
                    RaiseEvent(newEventArgs);
                }
            }
        }

        private void CheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            if (sender is CheckBox {IsMouseOver: true}  cb)
            {
                if (cb.DataContext is DataSourceItemModel item)
                {
                    item.IsSelected = false;
                    var findedIndex = SelectedValues.FindIndex(x => x.Value == item.Value);
                    if (findedIndex < 0) return;
                    SelectedValues.RemoveAt(findedIndex);
                    SetSelectedContent();
                    if (IsSingle) return;
                    if (OnCheckedChangeEvent == null) return;
                    var newEventArgs = new RoutedEventArgs(OnCheckedChangeEvent);
                    RaiseEvent(newEventArgs);
                }
            }
        }

        public void SetSelectedContent()
        {
            if (_selectedContentPresenter == null) _selectedContentPresenter = GCombo.Template.FindName("ContentSite", GCombo) as ContentPresenter;
            var numberOfValues = SelectedValues.Count();
            if (numberOfValues == 0)
            {
                if (_selectedContentPresenter != null) _selectedContentPresenter.Content = SelectContentPlaceHolder;
            }
            else if (numberOfValues is > 0 and < 2)
            {
                if (_selectedContentPresenter != null) _selectedContentPresenter.Content = $"{SelectedValues[0].Label}";
            }
            else
            {
                if (_selectedContentPresenter != null)
                    _selectedContentPresenter.Content = $"Chọn {numberOfValues} {SelectContentPlaceHolderTip}";
            }
            if(SelectedItemsControl != null)
            {
                SelectedItemsControl.ItemsSource = SelectedValues.Select(x => x.Label);
            }

            
        }

        private void GCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            e.Handled = true;
            GCombo.SelectedItem = null;
            GCombo.IsDropDownOpen = true;
        }

        private void ClearAllSelected_Click(object sender, RoutedEventArgs e)
        {
            ExecuteClearAll();
        }

        public void ExecuteClearAll()
        {
            this.SelectedValues.Clear();
            SetSelectedContent();
            if(SelectedItemsControl != null)
            {
                SelectedItemsControl.ItemsSource = new List<String>();
                foreach (var item in GCombo.ItemsSource)
                {
                    if (item is DataSourceItemModel sourceItemModel)
                    {
                        sourceItemModel.IsSelected = false;
                    }
                }
            }
            if (OnCheckedChangeEvent == null) return;
            var newEventArgs = new RoutedEventArgs(OnCheckedChangeEvent);
            RaiseEvent(newEventArgs);

        }

        private void ClearSearchBox_Click(object sender, RoutedEventArgs e)
        {
            if (SearchBox != null)
            {
                SearchBox.Text = "";
                SearchText = "";
                _searchTimer.Stop();
                _searchTimer.Start();
            }
            
        }

        private void RemoveSelectedItem_Click(object sender, RoutedEventArgs e)
        {
            if(sender is Button btn)
            {
                if(btn.DataContext is String stationName)
                {
                    var itemIndex = SelectedValues.FindIndex(x => x.Label == stationName);
                    if(itemIndex > -1)
                    {
                        var item = SelectedValues[itemIndex];
                        item.IsSelected = false;
                        var findedIndex = SelectedValues.FindIndex(x => x.Value == item.Value);
                        if (findedIndex < 0) return;
                        SelectedValues.RemoveAt(findedIndex);
                        SetSelectedContent();
                        if (OnCheckedChangeEvent == null) return;
                        var newEventArgs = new RoutedEventArgs(OnCheckedChangeEvent);
                        RaiseEvent(newEventArgs);
                    }
                    
                }
            }
            
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            if (_selectedContentPresenter == null) _selectedContentPresenter = GCombo.Template.FindName("ContentSite", GCombo) as ContentPresenter;
            if (_selectedContentPresenter != null)
            {
                _selectedContentPresenter.Content = SelectContentPlaceHolder;
            }

        }

        private void SearchBox_Loaded(object sender, RoutedEventArgs e)
        {
            if(sender is TextBox tb)
            {
                MahApps.Metro.Controls.TextBoxHelper.SetWatermark(tb, $"Tìm kiếm theo {SelectContentPlaceHolderTip}");
            }
        }

        private void GCombo_DropDownClosed(object sender, EventArgs e)
        {
            if (OnPopupClosedEvent == null) return;
            var newEventArgs = new RoutedEventArgs(OnPopupClosedEvent);
            RaiseEvent(newEventArgs);
        }

        private void ComboBoxItem_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            e.Handled = true;
            GCombo.IsDropDownOpen = true;
        }

        public void SetDefaultSelect(List<string> defaultValues)
        {
            foreach (var dataSourceItemModel in this.ItemsSource)
            {
                if (defaultValues.Contains(dataSourceItemModel.Value))
                {
                    dataSourceItemModel.IsSelected = true;
                    SelectedValues.Add(dataSourceItemModel);
                }
            }
            SetSelectedContent();
            var newEventArgs = new RoutedEventArgs(OnCheckedChangeEvent);
            RaiseEvent(newEventArgs);
        }
    }
}

using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using CCS.Core;
using CCS.Services;
namespace CCS.App
{
    public partial class SearchCoachWindow:Window
    {
        public SearchCoachWindow()
        {
            InitializeComponent();
        }
        private void TitleBar_MouseLeftButtonDown(object sender,MouseButtonEventArgs e)
        {
            if(e.ClickCount==2)WindowState=WindowState==WindowState.Maximized?WindowState.Normal:WindowState.Maximized;
            else if(e.LeftButton==MouseButtonState.Pressed)DragMove();
        }
        private void Minimize_Click(object sender,RoutedEventArgs e)=>WindowState=WindowState.Minimized;
        private void Maximize_Click(object sender,RoutedEventArgs e)=>WindowState=WindowState==WindowState.Maximized?WindowState.Normal:WindowState.Maximized;
        private void Close_Click(object sender,RoutedEventArgs e)=>Close();
        private void Window_StateChanged(object sender,EventArgs e)
        {
            if(MaximizeBtn!=null)MaximizeBtn.Content=WindowState==WindowState.Maximized?"❐":"□";
        }
        private void SearchButton_Click(object sender,RoutedEventArgs e)
        {
            var service=ServiceContainer.Get<CoachService>();
            ResultsGrid.ItemsSource=service.Search(FirstNameBox.Text.Trim(),LastNameBox.Text.Trim(),FatherNameBox.Text.Trim(),NationalCodeBox.Text.Trim());
        }
        private void EditButton_Click(object sender,RoutedEventArgs e)
        {
            var coach=(Coach)((FrameworkElement)sender).DataContext;
            var window=new CoachEditWindow(coach.Id){Owner=this};
            window.ShowDialog();
            SearchButton_Click(null,null);
        }
        private void DeleteButton_Click(object sender,RoutedEventArgs e)
        {
            var coach=(Coach)((FrameworkElement)sender).DataContext;
            if(MessageBox.Show("آیا از حذف این مربی و تمام اطلاعات مرتبط مطمئن هستید؟","تایید",MessageBoxButton.YesNo,MessageBoxImage.Warning)==MessageBoxResult.Yes)
            {
                ServiceContainer.Get<CoachService>().Delete(coach.Id);
                Session.NotifyDataChanged();
                SearchButton_Click(null,null);
            }
        }
    }
    public class FileTypeConverter:IValueConverter
    {
        public object Convert(object value,Type targetType,object parameter,CultureInfo culture)
        {
            var key=value as string;
            if(string.IsNullOrEmpty(key))return "";
            return FileTypes.PersianNames.ContainsKey(key)?FileTypes.PersianNames[key]:key;
        }
        public object ConvertBack(object value,Type targetType,object parameter,CultureInfo culture)=>throw new NotImplementedException();
    }
}
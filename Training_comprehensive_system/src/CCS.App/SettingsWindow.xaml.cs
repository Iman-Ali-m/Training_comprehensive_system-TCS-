using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Input;
using CCS.Core;
using CCS.Services;
namespace CCS.App
{
    public partial class SettingsWindow:Window
    {
        public SettingsWindow()
        {
            InitializeComponent();
            var service=ServiceContainer.Get<SettingsService>();
            var current=service.GetValue("AutoBackupDays");
            IntervalBox.Text=string.IsNullOrEmpty(current)?"7":current;
            
            DesignerNameBox.Text=service.GetValue("DesignerName");
            SupportPhoneBox.Text=service.GetValue("SupportPhone");
        }
        private void OpenLogsButton_Click(object sender,RoutedEventArgs e)=>Process.Start(new ProcessStartInfo(AppPaths.Logs){UseShellExecute=true});
        private void OpenBackupsButton_Click(object sender,RoutedEventArgs e)=>Process.Start(new ProcessStartInfo(AppPaths.Backups){UseShellExecute=true});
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
        private void SaveButton_Click(object sender,RoutedEventArgs e)
        {
            if(!int.TryParse(IntervalBox.Text,out var days)||days<1)
            {
                ErrorText.Text="بازه زمانی باید یک عدد صحیح بزرگتر از صفر باشد";
                return;
            }
            try
            {
                var service=ServiceContainer.Get<SettingsService>();
                service.SetValue("AutoBackupDays",days.ToString());
                service.SetValue("DesignerName",DesignerNameBox.Text.Trim());
                service.SetValue("SupportPhone",SupportPhoneBox.Text.Trim());
                MessageBox.Show("تنظیمات با موفقیت ذخیره شد","موفق",MessageBoxButton.OK,MessageBoxImage.Information);
                Close();
            }
            catch(Exception)
            {
                ErrorText.Text="خطا در ذخیره تنظیمات";
            }
        }
    }
}
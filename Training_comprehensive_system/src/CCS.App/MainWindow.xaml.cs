using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;
using Microsoft.Win32;
using CCS.Core;
using CCS.Services;
using System.Windows.Interop;
namespace CCS.App
{
    public partial class MainWindow:Window
    {
        private static readonly Dictionary<string,Window> OpenWindows=new Dictionary<string,Window>();
        public MainWindow()
        {
            InitializeComponent();
            Session.DataChanged+=LoadFooterStats;
            ApplyPermissions();
            LoadFooterStats();
        }
        private void ApplyPermissions()
        {
            bool isAdmin=Session.CurrentUser?.Role == "Admin" || Session.CurrentUser?.Username == "admin";
            BtnRegister.Visibility=(isAdmin || Session.HasPermission(PermissionKeys.RegisterCoach)) ? Visibility.Visible:Visibility.Collapsed;
            BtnSearch.Visibility=(isAdmin || Session.HasPermission(PermissionKeys.RegisterCoach)) ? Visibility.Visible:Visibility.Collapsed;
            BtnManageUsers.Visibility = (isAdmin || Session.HasPermission(PermissionKeys.ManageUsers)) ? Visibility.Visible:Visibility.Collapsed;
            BtnChess.Visibility=(isAdmin || Session.HasPermission(PermissionKeys.ManageChess)) ? Visibility.Visible:Visibility.Collapsed;
            BtnPayments.Visibility=(isAdmin || Session.HasPermission(PermissionKeys.ManagePayments)) ? Visibility.Visible:Visibility.Collapsed;
            BtnSettings.Visibility=(isAdmin || Session.HasPermission(PermissionKeys.Settings)) ? Visibility.Visible:Visibility.Collapsed;
            BtnBackup.Visibility=(isAdmin || Session.HasPermission(PermissionKeys.BackupRestore)) ? Visibility.Visible:Visibility.Collapsed;
            BtnRestore.Visibility=(isAdmin || Session.HasPermission(PermissionKeys.BackupRestore)) ? Visibility.Visible:Visibility.Collapsed;
            bool hasReportPerm=isAdmin || Session.HasPermission(PermissionKeys.ExportZip) || Session.HasPermission(PermissionKeys.ExportResume) || Session.HasPermission(PermissionKeys.ExportChess) || Session.HasPermission(PermissionKeys.ExportPayments);
            BtnReports.Visibility=hasReportPerm ? Visibility.Visible:Visibility.Collapsed;
        }
        private void LoadFooterStats()
        {
            var service=ServiceContainer.Get<StatsService>();
            FooterTotal.Text=service.GetTotalCoaches().ToString();
            var dict=service.GetCoachCountsByType();
            var parts=new List<string>();
            foreach(var kvp in dict)
            {
                var name=FileTypes.PersianNames.ContainsKey(kvp.Key)?FileTypes.PersianNames[kvp.Key]:kvp.Key;
                parts.Add($"{name}: {kvp.Value}");
            }
            FooterDetails.Text=string.Join("  |  ",parts);
        }
        private void OpenWindow(string key,Func<Window> creator)
        {
            if(OpenWindows.ContainsKey(key)&&OpenWindows[key]!=null&&OpenWindows[key].IsVisible)
            {
                if(OpenWindows[key].WindowState==WindowState.Minimized)OpenWindows[key].WindowState=WindowState.Normal;
                OpenWindows[key].Activate();
                return;
            }
            var window=creator();
            OpenWindows[key]=window;
            window.Closed+=(s,e)=>OpenWindows.Remove(key);
            window.Show();
        }
        private void Window_MouseDown(object sender,MouseButtonEventArgs e)
        {
            Activate();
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
            if(WindowState==WindowState.Maximized)
            {
                var workArea=System.Windows.Forms.Screen.FromHandle(new WindowInteropHelper(this).Handle).WorkingArea;
                MaxHeight=workArea.Height;
                MaxWidth=workArea.Width;
                MaximizeBtn.Content="❐";
            }
            else
            {
                MaxHeight=double.PositiveInfinity;
                MaxWidth=double.PositiveInfinity;
                MaximizeBtn.Content="□";
            }
        }

        private void ReportBtn_Click(object sender,RoutedEventArgs e)
        {
            OpenWindow("Reports",()=>new ReportsWindow());
        }
        private void ManageUsersButton_Click(object sender,RoutedEventArgs e)=>OpenWindow("Users",()=>new UserManagerWindow());
        private void RegisterCoachButton_Click(object sender,RoutedEventArgs e)
        {
            OpenWindow("Register",()=>new CoachEditWindow());
            LoadFooterStats();
        }
        private void SearchCoachButton_Click(object sender,RoutedEventArgs e)
        {
            OpenWindow("Search",()=>new SearchCoachWindow());
            LoadFooterStats();
        }
        private void ManageChessButton_Click(object sender,RoutedEventArgs e)=>OpenWindow("ChessManager",()=>new ChessManagerWindow());
        private void ManagePaymentsButton_Click(object sender,RoutedEventArgs e)=>OpenWindow("Payments",()=>new PaymentManagerWindow());
        private void SettingsButton_Click(object sender,RoutedEventArgs e)=>OpenWindow("Settings",()=>new SettingsWindow());
        private void RestoreButton_Click(object sender,RoutedEventArgs e)=>OpenWindow("Restore",()=>new RestoreWindow());
        private void ChangeCredentialsButton_Click(object sender,RoutedEventArgs e)=>OpenWindow("ChangeCred",()=>new ChangeCredentialsWindow());
        private void OpenReports_Click(object sender, RoutedEventArgs e)
        {
            OpenWindow("Reports",()=>new ReportsWindow());
        }
        private void BackupButton_Click(object sender,RoutedEventArgs e)
        {
            var dialog=new SaveFileDialog{Filter="Zip Files|*.zip",FileName="backup_"+DateTime.Now.ToString("yyyyMMdd_HHmmss")+".zip"};
            if(dialog.ShowDialog()==true)
            {
                try
                {
                    ServiceContainer.Get<FileService>().BackupAllData(dialog.FileName);
                    MessageBox.Show("پشتیبان‌گیری با موفقیت انجام شد","موفق",MessageBoxButton.OK,MessageBoxImage.Information);
                }
                catch(Exception)
                {
                    MessageBox.Show("خطا در پشتیبان‌گیری","خطا",MessageBoxButton.OK,MessageBoxImage.Error);
                }
            }
        }
        private void LogoutButton_Click(object sender,RoutedEventArgs e)
        {
            Session.CurrentUser=null;
            OpenWindows.Clear();
            new LoginWindow().Show();
            Close();
        }
    }
}
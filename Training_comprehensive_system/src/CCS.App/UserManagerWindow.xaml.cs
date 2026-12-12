using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using CCS.Core;
using CCS.Services;
namespace CCS.App
{
    public partial class UserManagerWindow:Window
    {
        private long? editingUserId=null;
        public UserManagerWindow()
        {
            InitializeComponent();
            LoadPermissions();
            LoadData();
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
        private void LoadPermissions()
        {
            var perms=new Dictionary<string,string>
            {
                {PermissionKeys.RegisterCoach,"ثبت نام مربی"},
                {PermissionKeys.ManageUsers,"مدیریت کاربران"},
                {PermissionKeys.ManageChess,"مدیریت شطرنج"},
                {PermissionKeys.ManagePayments,"مدیریت پرداخت‌ها"},
                {PermissionKeys.ExportZip,"خروجی ZIP"},
                {PermissionKeys.ExportResume,"خروجی رزومه"},
                {PermissionKeys.ExportChess,"خروجی شطرنج"},
                {PermissionKeys.ExportPayments,"خروجی پرداخت‌ها"},
                {PermissionKeys.Settings,"تنظیمات"},
                {PermissionKeys.BackupRestore,"پشتیبان/بازگردانی"}
            };
            foreach(var p in perms)
            {
                PermissionsPanel.Children.Add(new CheckBox{Content=p.Value,Tag=p.Key,Margin=new Thickness(0,0,10,0),VerticalAlignment=VerticalAlignment.Center});
            }
        }
        private void LoadData()
        {
            UsersGrid.ItemsSource=ServiceContainer.Get<UserService>().GetAllUsers();
        }
        private void SaveUser_Click(object sender,RoutedEventArgs e)
        {
            if(string.IsNullOrWhiteSpace(UsernameBox.Text))return;
            var role=RoleBox.Text.Trim();
            if(string.IsNullOrEmpty(role))role="Manager";
            
            var perms=new List<string>();
            foreach(var child in PermissionsPanel.Children)
            {
                if(child is CheckBox chk && chk.IsChecked==true)perms.Add(chk.Tag.ToString());
            }
            var permString=string.Join(",",perms);
            try
            {
                var service=ServiceContainer.Get<UserService>();
                if(editingUserId.HasValue)
                {
                    var existingUser=service.GetAllUsers().FirstOrDefault(x=>x.Id==editingUserId.Value);
                    if(existingUser!=null&&existingUser.Username=="admin")
                    {
                        MessageBox.Show("امکان ویرایش کاربر ادمین از داخل برنامه وجود ندارد","عدم دسترسی",MessageBoxButton.OK,MessageBoxImage.Warning);
                        return;
                    }
                    service.UpdateUser(editingUserId.Value,UsernameBox.Text.Trim(),string.IsNullOrEmpty(PasswordBox.Password)?null:PasswordBox.Password,role,permString);
                    MessageBox.Show("کاربر ویرایش شد","موفق",MessageBoxButton.OK,MessageBoxImage.Information);
                }
                else
                {
                    if(UsernameBox.Text.Trim().ToLower()=="admin")
                    {
                        MessageBox.Show("نام کاربری admin رزرو شده است","خطا",MessageBoxButton.OK,MessageBoxImage.Error);
                        return;
                    }
                    if(string.IsNullOrEmpty(PasswordBox.Password))return;
                    service.CreateUser(UsernameBox.Text.Trim(),PasswordBox.Password,role,permString);
                    MessageBox.Show("کاربر ایجاد شد","موفق",MessageBoxButton.OK,MessageBoxImage.Information);
                }
                ClearForm_Click(null,null);
                LoadData();
            }
            catch(Exception)
            {
                MessageBox.Show("خطا در ذخیره کاربر. احتمالا نام کاربری تکراری است.","خطا",MessageBoxButton.OK,MessageBoxImage.Error);
            }
        }
        private void UsersGrid_SelectionChanged(object sender,SelectionChangedEventArgs e)
        {
            var user=UsersGrid.SelectedItem as User;
            if(user==null)return;
            editingUserId=user.Id;
            UsernameBox.Text=user.Username;
            PasswordBox.Password="";
            RoleBox.Text=user.Role;
            
            var perms=string.IsNullOrEmpty(user.Permissions)?new string[0]:user.Permissions.Split(',');
            foreach(var child in PermissionsPanel.Children)
            {
                if(child is CheckBox chk)
                {
                    chk.IsChecked=perms.Contains(chk.Tag.ToString());
                }
            }
        }
        private void ClearForm_Click(object sender,RoutedEventArgs e)
        {
            editingUserId=null;
            UsernameBox.Text="";
            PasswordBox.Password="";
            RoleBox.Text="";
            foreach(var child in PermissionsPanel.Children)
            {
                if(child is CheckBox chk)chk.IsChecked=false;
            }
            UsersGrid.SelectedItem=null;
        }
        private void DeleteUser_Click(object sender,RoutedEventArgs e)
        {
            var user=(User)((FrameworkElement)sender).DataContext;
            if(user.Username=="admin")
            {
                MessageBox.Show("امکان حذف کاربر ادمین وجود ندارد","عدم دسترسی",MessageBoxButton.OK,MessageBoxImage.Warning);
                return;
            }
            if(user.Id==Session.CurrentUser.Id)
            {
                MessageBox.Show("نمی‌توانید خودتان را حذف کنید.","خطا",MessageBoxButton.OK,MessageBoxImage.Warning);
                return;
            }
            if(MessageBox.Show("آیا مطمئن هستید؟","تایید",MessageBoxButton.YesNo,MessageBoxImage.Warning)==MessageBoxResult.Yes)
            {
                try
                {
                    ServiceContainer.Get<UserService>().DeleteUser(user.Id);
                    ClearForm_Click(null,null);
                    LoadData();
                }
                catch(Exception)
                {
                    MessageBox.Show("خطا در حذف کاربر.","خطا",MessageBoxButton.OK,MessageBoxImage.Error);
                }
            }
        }
    }
}
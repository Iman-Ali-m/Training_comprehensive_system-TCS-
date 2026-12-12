using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Input;
using Microsoft.Win32;
using CCS.Core;
using CCS.Services;
using System.Windows.Controls;
using System.Globalization;
namespace CCS.App
{
    public partial class ChessManagerWindow:Window
    {
        public class ChessRecordViewModel
        {
            public ChessTrainingRecord Record{get;set;}
            public string ShamsiPlayDate{get;set;}
        }
        private Coach selectedCoach=null;
        private string currentFilePath=null;
        private long? editingRecordId=null;
        public ChessManagerWindow()
        {
            InitializeComponent();
            SearchButton_Click(null,null);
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
            CoachesGrid.ItemsSource=service.Search(FirstNameBox.Text.Trim(),LastNameBox.Text.Trim(),null,NationalCodeBox.Text.Trim());
        }
        private void CoachesGrid_SelectionChanged(object sender,SelectionChangedEventArgs e)
        {
            selectedCoach=CoachesGrid.SelectedItem as Coach;
            if(selectedCoach!=null)LoadChessData();
        }
        private void LoadChessData()
        {
            if(selectedCoach==null)return;
            var records=ServiceContainer.Get<ChessTrainingService>().GetByCoachId(selectedCoach.Id);
            var list=new List<ChessRecordViewModel>();
            var pc=new PersianCalendar();
            foreach(var r in records)
            {
                string shamsi="";
                if(!string.IsNullOrEmpty(r.PlayDate)&&DateTime.TryParse(r.PlayDate,out var dt))
                {
                    shamsi=$"{pc.GetYear(dt):0000}/{pc.GetMonth(dt):00}/{pc.GetDayOfMonth(dt):00}";
                }
                list.Add(new ChessRecordViewModel{Record=r,ShamsiPlayDate=shamsi});
            }
            ChessGrid.ItemsSource=list;
        }
        private void PickFileBtn_Click(object sender,RoutedEventArgs e)
        {
            var dialog=new OpenFileDialog{Filter="All Files|*.*"};
            if(dialog.ShowDialog()==true)
            {
                currentFilePath=dialog.FileName;
                FilePathText.Text=Path.GetFileName(dialog.FileName);
            }
        }
        private void AddChessBtn_Click(object sender,RoutedEventArgs e)
        {
            if(selectedCoach==null)
            {
                MessageBox.Show("ابتدا یک مربی را انتخاب کنید","خطا",MessageBoxButton.OK,MessageBoxImage.Warning);
                return;
            }
            var record=new ChessTrainingRecord
            {
                CoachId=selectedCoach.Id,
                Year=int.TryParse(ChessYearBox.Text,out var y)?y:null,
                ChessType=ChessTypeBox.Text.Trim(),
                PlayDate=ChessPlayDatePicker.SelectedDate?.ToString("yyyy-MM-dd"),
                Score=double.TryParse(ChessScoreBox.Text,out var s)?s:null,
                Description=ChessDescBox.Text.Trim()
            };
            var service=ServiceContainer.Get<ChessTrainingService>();
            if(editingRecordId.HasValue)
            {
                record.Id=editingRecordId.Value;
                service.Update(record);
                MessageBox.Show("رکورد با موفقیت ویرایش شد","موفق",MessageBoxButton.OK,MessageBoxImage.Information);
            }
            else
            {
                record.Id=service.Create(record);
                if(!string.IsNullOrEmpty(currentFilePath))
                {
                    var stored=ServiceContainer.Get<FileService>().SaveToDisk(currentFilePath);
                    service.AddFile(record.Id,Path.GetFileName(currentFilePath),stored,new FileInfo(currentFilePath).Length);
                }
            }
            ClearForm();
            LoadChessData();
        }
        private void EditChessBtn_Click(object sender,RoutedEventArgs e)
        {
            var item=(ChessRecordViewModel)((FrameworkElement)sender).DataContext;
            editingRecordId=item.Record.Id;
            ChessYearBox.Text=item.Record.Year?.ToString();
            ChessTypeBox.Text=item.Record.ChessType;
            ChessPlayDatePicker.SelectedDate=string.IsNullOrEmpty(item.Record.PlayDate)?(DateTime?)null:DateTime.Parse(item.Record.PlayDate);
            ChessScoreBox.Text=item.Record.Score?.ToString();
            ChessDescBox.Text=item.Record.Description;
            BtnSave.Content="تایید";
            BtnSave.Background=new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(31,111,235));
        }
        private void ClearForm()
        {
            editingRecordId=null;
            ChessYearBox.Text="";
            ChessTypeBox.Text="";
            ChessPlayDatePicker.SelectedDate=null;
            ChessScoreBox.Text="";
            ChessDescBox.Text="";
            currentFilePath=null;
            FilePathText.Text="";
            BtnSave.Content="افزودن";
            BtnSave.Background=new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(39,174,96));
        }
        private void DeleteChessBtn_Click(object sender,RoutedEventArgs e)
        {
            var item=(ChessRecordViewModel)((FrameworkElement)sender).DataContext;
            if(MessageBox.Show("مطمئن هستید؟","تایید",MessageBoxButton.YesNo,MessageBoxImage.Warning)==MessageBoxResult.Yes)
            {
                ServiceContainer.Get<ChessTrainingService>().Delete(item.Record.Id);
                LoadChessData();
            }
        }
    }
}
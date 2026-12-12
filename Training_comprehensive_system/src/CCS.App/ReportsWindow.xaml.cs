using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.Win32;
using CCS.Core;
using CCS.Services;
using System.Linq;
namespace CCS.App
{
    public partial class ReportsWindow:Window
    {
        public class ExportItem:System.ComponentModel.INotifyPropertyChanged
        {
            public Coach Coach{get;set;}
            public string FileTypePersian{get;set;}
            private bool _isSelected;
            public bool IsSelected
            {
                get{return _isSelected;}
                set{_isSelected=value;PropertyChanged?.Invoke(this,new System.ComponentModel.PropertyChangedEventArgs("IsSelected"));}
            }
            public event System.ComponentModel.PropertyChangedEventHandler PropertyChanged;
        }
        private List<ExportItem> zipItems=new List<ExportItem>();
        private List<ExportItem> resumeItems=new List<ExportItem>();
        public ReportsWindow()
        {
            InitializeComponent();
            foreach(var item in FileTypes.PersianNames)
            {
                ZipFileTypeCombo.Items.Add(new ComboBoxItem{Content=item.Value,Tag=item.Key});
                ResumeFileTypeCombo.Items.Add(new ComboBoxItem{Content=item.Value,Tag=item.Key});
            }
            ZipMode_Checked(null,null);
            ResumeMode_Checked(null,null);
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
        
        private void ZipMode_Checked(object sender,RoutedEventArgs e)
        {
            if(ZipSearchPanel==null)return;
            ZipSearchPanel.Visibility=ZipSingleRadio.IsChecked==true?Visibility.Visible:Visibility.Collapsed;
            ZipGroupPanel.Visibility=ZipGroupRadio.IsChecked==true?Visibility.Visible:Visibility.Collapsed;
            zipItems.Clear();
            ZipGrid.ItemsSource=null;
            
            if(ZipAllRadio.IsChecked==true)
            {
                ZipSearch_Click(null,null);
            }
        }
        private void ZipSearch_Click(object sender,RoutedEventArgs e)
        {
            var service=ServiceContainer.Get<CoachService>();
            var coaches=service.Search(ZipFirstName.Text.Trim(),ZipLastName.Text.Trim(),ZipFatherName.Text.Trim(),ZipNationalCode.Text.Trim());
            zipItems=new List<ExportItem>();
            bool isSingle=ZipSingleRadio.IsChecked==true;
            foreach(var c in coaches)
            {
                var p=string.IsNullOrEmpty(c.FileType)?"":(FileTypes.PersianNames.ContainsKey(c.FileType)?FileTypes.PersianNames[c.FileType]:"");
                zipItems.Add(new ExportItem{Coach=c,FileTypePersian=p,IsSelected=!isSingle});
            }
            ZipGrid.ItemsSource=null; ZipGrid.ItemsSource=zipItems;
        }
        private void ZipGroupSearch_Click(object sender,RoutedEventArgs e)
        {
            var ft=(ZipFileTypeCombo.SelectedItem as ComboBoxItem)?.Tag?.ToString();
            if(string.IsNullOrEmpty(ft)){ZipError.Text="نوع پرونده را انتخاب کنید";return;}
            var service=ServiceContainer.Get<CoachService>();
            var coaches=service.Search(null,null,null,null).Where(c=>c.FileType==ft).ToList();
            zipItems=new List<ExportItem>();
            foreach(var c in coaches)
            {
                var p=string.IsNullOrEmpty(c.FileType)?"":(FileTypes.PersianNames.ContainsKey(c.FileType)?FileTypes.PersianNames[c.FileType]:"");
                zipItems.Add(new ExportItem{Coach=c,FileTypePersian=p,IsSelected=true});
            }
            ZipGrid.ItemsSource=null; ZipGrid.ItemsSource=zipItems;
        }
        private void ResumeGroupSearch_Click(object sender,RoutedEventArgs e)
        {
            var ft=(ResumeFileTypeCombo.SelectedItem as ComboBoxItem)?.Tag?.ToString();
            if(string.IsNullOrEmpty(ft)){ResumeError.Text="نوع پرونده را انتخاب کنید";return;}
            var service=ServiceContainer.Get<CoachService>();
            var coaches=service.Search(null,null,null,null).Where(c=>c.FileType==ft).ToList();
            resumeItems=new List<ExportItem>();
            foreach(var c in coaches)
            {
                var p=string.IsNullOrEmpty(c.FileType)?"":(FileTypes.PersianNames.ContainsKey(c.FileType)?FileTypes.PersianNames[c.FileType]:"");
                resumeItems.Add(new ExportItem{Coach=c,FileTypePersian=p,IsSelected=true});
            }
            ResumeGrid.ItemsSource=null; ResumeGrid.ItemsSource=resumeItems;
        }
        private void ZipCheckBox_Click(object sender,RoutedEventArgs e)
        {
            var chk=sender as CheckBox;
            if(ZipSingleRadio.IsChecked==true&&chk.IsChecked==true)
            {
                foreach(var i in zipItems)if(i!=(ExportItem)chk.DataContext)i.IsSelected=false;
            }
        }
        private void ExportZip_Click(object sender,RoutedEventArgs e)
        {
            try
            {
                var service=ServiceContainer.Get<ExportService>();
                List<long> ids=new List<long>();
                foreach(var item in zipItems)
                {
                    if(item.IsSelected)ids.Add(item.Coach.Id);
                }
                if(ids.Count==0){ZipError.Text="هیچ مربی انتخاب نشده است";return;}
                var dialog=new SaveFileDialog{Filter="Zip Files|*.zip",FileName="zip_"+DateTime.Now.ToString("yyyyMMdd")+".zip"};
                if(dialog.ShowDialog()==true)
                {
                    service.ExportZip(ids,dialog.FileName);
                    MessageBox.Show("خروجی ساخته شد","موفق",MessageBoxButton.OK,MessageBoxImage.Information);
                }
            }
            catch(Exception ex)
            {
                ServiceContainer.Get<LoggerService>().LogError(ex,"ExportZip_Click");
                ZipError.Text="خطا: "+ex.Message;
            }
        }

        private void ResumeMode_Checked(object sender,RoutedEventArgs e)
        {
            if(ResumeSearchPanel==null)return;
            ResumeSearchPanel.Visibility=ResumeSingleRadio.IsChecked==true?Visibility.Visible:Visibility.Collapsed;
            ResumeGroupPanel.Visibility=ResumeGroupRadio.IsChecked==true?Visibility.Visible:Visibility.Collapsed;
            resumeItems.Clear();
            ResumeGrid.ItemsSource=null;
            if(ResumeAllRadio.IsChecked==true)
            {
                ResumeSearch_Click(null,null);
            }
        }
        private void ResumeSearch_Click(object sender,RoutedEventArgs e)
        {
            var service=ServiceContainer.Get<CoachService>();
            var coaches=service.Search(ResumeFirstName.Text.Trim(),ResumeLastName.Text.Trim(),ResumeFatherName.Text.Trim(),ResumeNationalCode.Text.Trim());
            resumeItems=new List<ExportItem>();
            bool isSingle=ResumeSingleRadio.IsChecked==true;
            foreach(var c in coaches)
            {
                var p=string.IsNullOrEmpty(c.FileType)?"":(FileTypes.PersianNames.ContainsKey(c.FileType)?FileTypes.PersianNames[c.FileType]:"");
                resumeItems.Add(new ExportItem{Coach=c,FileTypePersian=p,IsSelected=!isSingle});
            }
            ResumeGrid.ItemsSource=null; ResumeGrid.ItemsSource=resumeItems;
        }
        private void ResumeCheckBox_Click(object sender,RoutedEventArgs e)
        {
            var chk=sender as CheckBox;
            if(ResumeSingleRadio.IsChecked==true&&chk.IsChecked==true)
            {
                foreach(var i in resumeItems)if(i!=(ExportItem)chk.DataContext)i.IsSelected=false;
            }
        }
        private void ExportResume_Click(object sender,RoutedEventArgs e)
        {
            try
            {
                var service=ServiceContainer.Get<ResumeExportService>();
                List<long> ids=new List<long>();
                foreach(var item in resumeItems)
                {
                    if(item.IsSelected)ids.Add(item.Coach.Id);
                }
                if(ids.Count==0){ResumeError.Text="هیچ مربی انتخاب نشده است";return;}
                if(ResumeExcelRadio.IsChecked==true)
                {
                    var dialog=new SaveFileDialog{Filter="Excel Files|*.xlsx",FileName="resumes_"+DateTime.Now.ToString("yyyyMMdd")+".xlsx"};
                    if(dialog.ShowDialog()==true)
                    {
                        service.ExportExcelBulk(ids,dialog.FileName);
                        MessageBox.Show("خروجی اکسل ساخته شد","موفق",MessageBoxButton.OK,MessageBoxImage.Information);
                    }
                }
                else
                {
                    var dialog=new SaveFileDialog{Filter="PDF Files|*.pdf",FileName="resumes_"+DateTime.Now.ToString("yyyyMMdd_HHmmss")+".pdf"};
                    if(dialog.ShowDialog()==true)
                    {
                        service.ExportPdfBulk(ids,dialog.FileName);
                        MessageBox.Show("خروجی پی‌دی‌اف ساخته شد","موفق",MessageBoxButton.OK,MessageBoxImage.Information);
                    }
                }
            }
            catch(Exception ex)
            {
                ServiceContainer.Get<LoggerService>().LogError(ex,"ExportResume_Click");
                PayError.Text="خطا: "+ex.Message;
            }
        }

        private void ExportChess_Click(object sender,RoutedEventArgs e)
        {
            if(!ChessStartDate.SelectedDate.HasValue||!ChessEndDate.SelectedDate.HasValue){ChessError.Text="تاریخ را انتخاب کنید";return;}
            var isExcel=ChessExcelRadio.IsChecked==true;
            var dialog=new SaveFileDialog{Filter=isExcel?"Excel|*.xlsx":"PDF|*.pdf",FileName="chess_"+DateTime.Now.ToString("yyyyMMdd")+(isExcel?".xlsx":".pdf")};
            if(dialog.ShowDialog()==true)
            {
                try
                {
                    var service=ServiceContainer.Get<ExportChessService>();
                    var start=ChessStartDate.SelectedDate.Value.ToString("yyyy-MM-dd");
                    var end=ChessEndDate.SelectedDate.Value.ToString("yyyy-MM-dd");
                    if(isExcel)service.ExportExcelByDate(start,end,dialog.FileName);
                    else service.ExportPdfByDate(start,end,dialog.FileName);
                    MessageBox.Show("خروجی ساخته شد","موفق",MessageBoxButton.OK,MessageBoxImage.Information);
                }
                catch(Exception ex)
                {
                    ServiceContainer.Get<LoggerService>().LogError(ex,"ExportChess_Click");
                    PayError.Text="خطا: "+ex.Message;
                }
            }
        }

        private void ExportPayments_Click(object sender,RoutedEventArgs e)
        {
            if(!PayStartDate.SelectedDate.HasValue||!PayEndDate.SelectedDate.HasValue){PayError.Text="تاریخ را انتخاب کنید";return;}
            var isExcel=PayExcelRadio.IsChecked==true;
            var dialog=new SaveFileDialog{Filter=isExcel?"Excel|*.xlsx":"PDF|*.pdf",FileName="payments_"+DateTime.Now.ToString("yyyyMMdd")+(isExcel?".xlsx":".pdf")};
            if(dialog.ShowDialog()==true)
            {
                try
                {
                    var service=ServiceContainer.Get<ExportPaymentService>();
                    var start=PayStartDate.SelectedDate.Value.ToString("yyyy-MM-dd");
                    var end=PayEndDate.SelectedDate.Value.ToString("yyyy-MM-dd");
                    if(isExcel)service.ExportExcelByDate(start,end,dialog.FileName);
                    else service.ExportPdfByDate(start,end,dialog.FileName);
                    MessageBox.Show("خروجی ساخته شد","موفق",MessageBoxButton.OK,MessageBoxImage.Information);
                }
                catch(Exception ex)
                {
                    ServiceContainer.Get<LoggerService>().LogError(ex,"ExportPayments_Click");
                    PayError.Text="خطا: "+ex.Message;
                }
            }
        }
    }
}
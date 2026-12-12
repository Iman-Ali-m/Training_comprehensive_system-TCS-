using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.Win32;
using CCS.Core;
using CCS.Services;
namespace CCS.App
{
    public partial class PaymentManagerWindow:Window
    {
        private Coach selectedCoach=null;
        private string currentFilePath=null;
        public PaymentManagerWindow()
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
            if(selectedCoach!=null)LoadPaymentData();
        }
        private void LoadPaymentData()
        {
            if(selectedCoach==null)return;
            PaymentsGrid.ItemsSource=ServiceContainer.Get<PaymentService>().GetByCoachId(selectedCoach.Id);
        }
        private void FormatAmount(object sender,TextChangedEventArgs e)
        {
            var tb=(TextBox)sender;
            var text=tb.Text.Replace(",","");
            if(long.TryParse(text,out var val))
            {
                tb.Text=val.ToString("N0");
                tb.CaretIndex=tb.Text.Length;
            }
        }
        private void PickFileBtn_Click(object sender,RoutedEventArgs e)
        {
            var dialog=new OpenFileDialog{Filter="Image Files|*.jpg;*.jpeg;*.png;*.bmp"};
            if(dialog.ShowDialog()==true)
            {
                currentFilePath=dialog.FileName;
                FilePathText.Text=System.IO.Path.GetFileName(dialog.FileName);
            }
        }
        private void AddPaymentBtn_Click(object sender,RoutedEventArgs e)
        {
            if(selectedCoach==null)
            {
                MessageBox.Show("ابتدا یک مربی را انتخاب کنید","خطا",MessageBoxButton.OK,MessageBoxImage.Warning);
                return;
            }
            var payment=new Payment
            {
                CoachId=selectedCoach.Id,
                Subject=PaySubjectBox.Text.Trim(),
                PaymentDate=PayDatePicker.SelectedDate?.ToString("yyyy-MM-dd"),
                StartTime=PayStartBox.Text.Trim(),
                EndTime=PayEndBox.Text.Trim(),
                Location=PayLocationBox.Text.Trim(),
                DaysCount=int.TryParse(PayDaysBox.Text,out var d)?d:null,
                ClassesCount=int.TryParse(PayClassesBox.Text,out var c)?c:null,
                PaidAmount=long.TryParse(PayPaidBox.Text.Replace(",",""),out var pa)?pa:null,
                ReturnedAmount=long.TryParse(PayReturnedBox.Text.Replace(",",""),out var ra)?ra:null,
                PaidDate=PayPaidDatePicker.SelectedDate?.ToString("yyyy-MM-dd")
            };
            var service=ServiceContainer.Get<PaymentService>();
            payment.Id=service.Create(payment);
            if(!string.IsNullOrEmpty(currentFilePath))
            {
                var stored=ServiceContainer.Get<FileService>().SaveToDisk(currentFilePath);
                service.AddFile(payment.Id,System.IO.Path.GetFileName(currentFilePath),stored,new System.IO.FileInfo(currentFilePath).Length);
            }
            PaySubjectBox.Text="";
            PayDatePicker.SelectedDate=null;
            PayStartBox.Text="";
            PayEndBox.Text="";
            PayLocationBox.Text="";
            PayDaysBox.Text="";
            PayClassesBox.Text="";
            PayPaidBox.Text="";
            PayReturnedBox.Text="";
            PayPaidDatePicker.SelectedDate=null;
            currentFilePath=null;
            FilePathText.Text="";
            LoadPaymentData();
        }
        private void DeletePaymentBtn_Click(object sender,RoutedEventArgs e)
        {
            var payment=(Payment)((FrameworkElement)sender).DataContext;
            if(MessageBox.Show("مطمئن هستید؟","تایید",MessageBoxButton.YesNo,MessageBoxImage.Warning)==MessageBoxResult.Yes)
            {
                ServiceContainer.Get<PaymentService>().Delete(payment.Id);
                LoadPaymentData();
            }
        }
    }
}
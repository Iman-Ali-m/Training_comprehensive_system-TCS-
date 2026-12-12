using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
namespace CCS.App.Controls
{
    public partial class JalaliCalendarWindow:Window
    {
        public DateTime? SelectedDate{get;set;}
        private readonly PersianCalendar pc=new PersianCalendar();
        private readonly string[] monthNames={"فروردین","اردیبهشت","خرداد","تیر","مرداد","شهریور","مهر","آبان","آذر","دی","بهمن","اسفند"};
        public JalaliCalendarWindow()
        {
            InitializeComponent();
            for(int i=1300;i<=1500;i++)YearCombo.Items.Add(i);
            for(int i=1;i<=12;i++)MonthCombo.Items.Add(monthNames[i-1]);
            
            int currentYear=pc.GetYear(DateTime.Now);
            if(currentYear>=1300&&currentYear<=1500)YearCombo.SelectedItem=currentYear;
            else YearCombo.SelectedIndex=0;
            MonthCombo.SelectedIndex=pc.GetMonth(DateTime.Now)-1;
        }
        private void TitleBar_MouseLeftButtonDown(object sender,MouseButtonEventArgs e)
        {
            if(e.LeftButton==MouseButtonState.Pressed)DragMove();
        }
        private void Close_Click(object sender,RoutedEventArgs e)=>Close();
        private void DateChanged(object sender,SelectionChangedEventArgs e)
        {
            if(YearCombo.SelectedItem==null||MonthCombo.SelectedItem==null)return;
            int year=(int)YearCombo.SelectedItem;
            int month=MonthCombo.SelectedIndex+1;
            int days=pc.GetDaysInMonth(year,month);
            DaysGrid.Children.Clear();
            for(int i=1;i<=days;i++)
            {
                var btn=new Button{Content=i,Height=30,Margin=new Thickness(2),Background=Brushes.White,BorderBrush=new SolidColorBrush(Color.FromRgb(208,211,220)),Cursor=Cursors.Hand};
                btn.Click+=Day_Click;
                btn.Tag=new int[]{year,month,i};
                DaysGrid.Children.Add(btn);
            }
        }
        private void Day_Click(object sender,RoutedEventArgs e)
        {
            var btn=(Button)sender;
            var arr=(int[])btn.Tag;
            SelectedDate=pc.ToDateTime(arr[0],arr[1],arr[2],0,0,0,0);
            DialogResult=true;
            Close();
        }
    }
}
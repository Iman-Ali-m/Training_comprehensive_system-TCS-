using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;


namespace CCS.App.Controls
{
    public partial class ShamsiDatePicker:UserControl
    {
        public DateTime? SelectedDate{get;set;}
        public ShamsiDatePicker()
        {
            InitializeComponent();
        }
        private void OpenCalendar_Click(object sender,RoutedEventArgs e)
        {
            var window=new JalaliCalendarWindow{Owner=Window.GetWindow(this)};
            if(window.ShowDialog()==true)
            {
                SelectedDate=window.SelectedDate;
                if(SelectedDate.HasValue)
                {
                    var pc=new PersianCalendar();
                    DateTextBox.Text=$"{pc.GetYear(SelectedDate.Value):0000}/{pc.GetMonth(SelectedDate.Value):00}/{pc.GetDayOfMonth(SelectedDate.Value):00}";
                }
            }
        }
    }
}
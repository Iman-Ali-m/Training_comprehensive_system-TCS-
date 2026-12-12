using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.Win32;
using CCS.Core;
using CCS.Services;
namespace CCS.App
{
    public partial class CustomFieldManagerWindow:Window
    {
        public class FieldItem
        {
            public long Id{get;set;}
            public string SectionTitle{get;set;}
            public string Title{get;set;}
            public string TypePersian{get;set;}
            public CustomField Original{get;set;}
        }
        private long? editingFieldId=null;
        private readonly Dictionary<string,string> templates=new Dictionary<string,string>();
        public CustomFieldManagerWindow()
        {
            InitializeComponent();
            LoadComboBoxes();
            LoadFields();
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
        private void LoadComboBoxes()
        {
            var fields=ServiceContainer.Get<CustomFieldService>().GetAll().ToList();
            var sections=fields.Select(x=>x.SectionTitle).Where(x=>!string.IsNullOrEmpty(x)).Distinct().ToList();
            SectionCombo.Items.Clear();
            foreach(var s in sections)SectionCombo.Items.Add(s);
            if(SectionCombo.Items.Count>0)SectionCombo.SelectedIndex=0;
            else SectionCombo.Text="بخش جدید";
            
            var types=new List<ComboBox>{Type1,Type2,Type3};
            foreach(var cb in types)
            {
                cb.Items.Clear();
                foreach(var item in CustomFieldTypes.PersianNames)
                {
                    cb.Items.Add(new ComboBoxItem{Content=item.Value,Tag=item.Key});
                }
            }
        }
        private void SectionCombo_SelectionChanged(object sender,SelectionChangedEventArgs e)
        {
            LoadFields();
        }
        private void LoadFields_Click(object sender,RoutedEventArgs e)
        {
            LoadFields();
        }
        private void LoadFields()
        {
            var section=SectionCombo.Text.Trim();
            var allFields=ServiceContainer.Get<CustomFieldService>().GetAll();
            var filtered=allFields.Where(x=>x.SectionTitle==section).ToList();
            var items=new List<FieldItem>();
            foreach(var field in filtered)
            {
                var persian=CustomFieldTypes.PersianNames.ContainsKey(field.FieldType)?CustomFieldTypes.PersianNames[field.FieldType]:field.FieldType;
                items.Add(new FieldItem{Id=field.Id,SectionTitle=field.SectionTitle,Title=field.Title,TypePersian=persian,Original=field});
            }
            FieldsGrid.ItemsSource=items;
        }
        private void Type1_SelectionChanged(object sender,SelectionChangedEventArgs e)
        {
            var item=Type1.SelectedItem as ComboBoxItem;
            TemplateBtn1.Visibility=item?.Tag?.ToString()==CustomFieldTypes.TemplateRoundtrip?Visibility.Visible:Visibility.Collapsed;
        }
        private void Type2_SelectionChanged(object sender,SelectionChangedEventArgs e)
        {
            var item=Type2.SelectedItem as ComboBoxItem;
            TemplateBtn2.Visibility=item?.Tag?.ToString()==CustomFieldTypes.TemplateRoundtrip?Visibility.Visible:Visibility.Collapsed;
        }
        private void Type3_SelectionChanged(object sender,SelectionChangedEventArgs e)
        {
            var item=Type3.SelectedItem as ComboBoxItem;
            TemplateBtn3.Visibility=item?.Tag?.ToString()==CustomFieldTypes.TemplateRoundtrip?Visibility.Visible:Visibility.Collapsed;
        }
        private void PickTemplate1_Click(object sender,RoutedEventArgs e)
        {
            var dialog=new OpenFileDialog{Filter="All Files|*.*"};
            if(dialog.ShowDialog()==true)
            {
                templates["1"]=dialog.FileName;
                TemplateText1.Text=Path.GetFileName(dialog.FileName);
            }
        }
        private void PickTemplate2_Click(object sender,RoutedEventArgs e)
        {
            var dialog=new OpenFileDialog{Filter="All Files|*.*"};
            if(dialog.ShowDialog()==true)
            {
                templates["2"]=dialog.FileName;
                TemplateText2.Text=Path.GetFileName(dialog.FileName);
            }
        }
        private void PickTemplate3_Click(object sender,RoutedEventArgs e)
        {
            var dialog=new OpenFileDialog{Filter="All Files|*.*"};
            if(dialog.ShowDialog()==true)
            {
                templates["3"]=dialog.FileName;
                TemplateText3.Text=Path.GetFileName(dialog.FileName);
            }
        }
        private void SaveFields_Click(object sender,RoutedEventArgs e)
        {
            var sectionTitle=SectionCombo.Text.Trim();
            if(string.IsNullOrEmpty(sectionTitle))
            {
                MessageBox.Show("عنوان بخش الزامی است","خطا",MessageBoxButton.OK,MessageBoxImage.Error);
                return;
            }
            string type1=(Type1.SelectedItem as ComboBoxItem)?.Tag?.ToString();
            if((type1==CustomFieldTypes.Checkbox||type1==CustomFieldTypes.Radio)&&!string.IsNullOrEmpty(Options1.Text))
            {
                if(Options1.Text.Split(',').Where(x=>!string.IsNullOrWhiteSpace(x)).Count()>6)
                {
                    MessageBox.Show("حداکثر ۶ گزینه برای چک باکس و رادیو مجاز است","خطا",MessageBoxButton.OK,MessageBoxImage.Error);
                    return;
                }
            }
            try
            {
                var service=ServiceContainer.Get<CustomFieldService>();
                var fileService=ServiceContainer.Get<FileService>();
                
                if(editingFieldId.HasValue)
                {
                    var field=service.GetAll().FirstOrDefault(x=>x.Id==editingFieldId.Value);
                    if(field!=null)
                    {
                        field.SectionTitle=sectionTitle;
                        field.Title=Title1.Text.Trim();
                        field.FieldType=(Type1.SelectedItem as ComboBoxItem)?.Tag?.ToString();
                        field.Options=Options1.Text.Trim();
                        if(field.FieldType==CustomFieldTypes.TemplateRoundtrip&&templates.ContainsKey("1"))
                        {
                            var stored=fileService.SaveToDisk(templates["1"]);
                            field.TemplateOriginalFileName=Path.GetFileName(templates["1"]);
                            field.TemplateStoredFileName=stored;
                            field.TemplateFileSize=new FileInfo(templates["1"]).Length;
                        }
                        service.Update(field);
                        MessageBox.Show("فیلد با موفقیت ویرایش شد","موفق",MessageBoxButton.OK,MessageBoxImage.Information);
                    }
                }
                else
                {
                    int maxOrder=service.GetAll().Where(x=>x.SectionTitle==sectionTitle).Max(x=>(int?)x.DisplayOrder)??0;
                    var fieldsToCreate=new List<CustomField>();
                    if(!string.IsNullOrWhiteSpace(Title1.Text))fieldsToCreate.Add(new CustomField{SectionTitle=sectionTitle,Title=Title1.Text.Trim(),FieldType=(Type1.SelectedItem as ComboBoxItem)?.Tag?.ToString(),Options=Options1.Text.Trim(),DisplayOrder=maxOrder+1});
                    if(!string.IsNullOrWhiteSpace(Title2.Text))fieldsToCreate.Add(new CustomField{SectionTitle=sectionTitle,Title=Title2.Text.Trim(),FieldType=(Type2.SelectedItem as ComboBoxItem)?.Tag?.ToString(),Options=Options2.Text.Trim(),DisplayOrder=maxOrder+2});
                    if(!string.IsNullOrWhiteSpace(Title3.Text))fieldsToCreate.Add(new CustomField{SectionTitle=sectionTitle,Title=Title3.Text.Trim(),FieldType=(Type3.SelectedItem as ComboBoxItem)?.Tag?.ToString(),Options=Options3.Text.Trim(),DisplayOrder=maxOrder+3});
                    
                    foreach(var field in fieldsToCreate)
                    {
                        string tKey=field.DisplayOrder==maxOrder+1?"1":field.DisplayOrder==maxOrder+2?"2":"3";
                        if(field.FieldType==CustomFieldTypes.TemplateRoundtrip&&templates.ContainsKey(tKey))
                        {
                            var stored=fileService.SaveToDisk(templates[tKey]);
                            field.TemplateOriginalFileName=Path.GetFileName(templates[tKey]);
                            field.TemplateStoredFileName=stored;
                            field.TemplateFileSize=new FileInfo(templates[tKey]).Length;
                        }
                        service.Create(field);
                    }
                    MessageBox.Show("فیلدها با موفقیت ذخیره شدند","موفق",MessageBoxButton.OK,MessageBoxImage.Information);
                }
                ClearForm_Click(null,null);
                LoadComboBoxes();
                LoadFields();
            }
            catch(Exception ex)
            {
                MessageBox.Show("خطا در ذخیره‌سازی: "+ex.Message,"خطا",MessageBoxButton.OK,MessageBoxImage.Error);
            }
        }
        private void EditField_Click(object sender,RoutedEventArgs e)
        {
            var item=(FieldItem)((FrameworkElement)sender).DataContext;
            var field=item.Original;
            editingFieldId=field.Id;
            
            SectionCombo.Text=field.SectionTitle;
            Title1.Text=field.Title;
            Options1.Text=field.Options;
            
            foreach(ComboBoxItem cbItem in Type1.Items)
            {
                if(cbItem.Tag?.ToString()==field.FieldType)
                {
                    Type1.SelectedItem=cbItem;
                    break;
                }
            }
            Title2.Text="";
            Title3.Text="";
            Options2.Text="";
            Options3.Text="";
            Type2.SelectedIndex=-1;
            Type3.SelectedIndex=-1;
            MessageBox.Show("فیلد برای ویرایش بارگذاری شد. پس از تغییرات دکمه ذخیره را بزنید.","توجه",MessageBoxButton.OK,MessageBoxImage.Information);
        }
        private void ClearForm_Click(object sender,RoutedEventArgs e)
        {
            editingFieldId=null;
            Title1.Text="";
            Title2.Text="";
            Title3.Text="";
            Options1.Text="";
            Options2.Text="";
            Options3.Text="";
            Type1.SelectedIndex=-1;
            Type2.SelectedIndex=-1;
            Type3.SelectedIndex=-1;
            TemplateBtn1.Visibility=Visibility.Collapsed;
            TemplateBtn2.Visibility=Visibility.Collapsed;
            TemplateBtn3.Visibility=Visibility.Collapsed;
            TemplateText1.Text="";
            TemplateText2.Text="";
            TemplateText3.Text="";
            templates.Clear();
        }
        private void DeleteField_Click(object sender,RoutedEventArgs e)
        {
            var item=(FieldItem)((FrameworkElement)sender).DataContext;
            if(MessageBox.Show("با حذف این فیلد، مقادیر ثبت‌شده برای تمام مربیان در این فیلد نیز حذف می‌شود. مطمئن هستید؟","تایید",MessageBoxButton.YesNo,MessageBoxImage.Warning)==MessageBoxResult.Yes)
            {
                ServiceContainer.Get<CustomFieldService>().Delete(item.Id);
                LoadFields();
            }
        }
    }
}
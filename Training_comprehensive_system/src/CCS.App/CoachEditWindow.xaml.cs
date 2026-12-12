using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using Microsoft.Win32;
using CCS.App.Controls;
using CCS.Core;
using CCS.Services;
using System.Windows.Input;
namespace CCS.App
{
    public partial class CoachEditWindow:Window
    {
        private long? currentCoachId;
        private readonly Dictionary<string,List<string>> selectedFiles=new Dictionary<string,List<string>>();
        private readonly List<string> selectedPhotos=new List<string>();
        private readonly List<CourseViewItem> pendingCourses=new List<CourseViewItem>();
        private readonly List<BankAccount> pendingBanks=new List<BankAccount>();
        private readonly Dictionary<FrameworkElement,CustomField> dynamicControls=new Dictionary<FrameworkElement,CustomField>();
        private readonly Dictionary<long,string> dynamicFilePaths=new Dictionary<long,string>();
        private string currentCourseFilePath;
        private const string CartexTemplateFileName="tensor.docx";
        public class CourseViewItem
        {
            public CoachingCourse Course{get;set;}
            public string FilePath{get;set;}
            public bool HasFile=>!string.IsNullOrEmpty(FilePath);
        }
        public CoachEditWindow(long? coachId=null)
        {
            InitializeComponent();
            currentCoachId=coachId;
            if(currentCoachId.HasValue)
            {
                HeaderTitle.Text="ویرایش مربی";
            }
            else
            {
                HeaderTitle.Text="ثبت نام مربی";
            }
            foreach(var item in FileTypes.PersianNames)FileTypeCombo.Items.Add(new ComboBoxItem{Content=item.Value,Tag=item.Key});
            foreach(var item in CollaborationStatus.PersianNames)CollaborationStatusCombo.Items.Add(new ComboBoxItem{Content=item.Value,Tag=item.Key});
            foreach(var item in CourseTypes.PersianNames)CourseTypeCombo.Items.Add(new ComboBoxItem{Content=item.Value,Tag=item.Key});
            if(currentCoachId.HasValue)LoadData();
            LoadDynamicFields();
        }
        private void LoadData()
        {
            var coach=ServiceContainer.Get<CoachService>().GetById(currentCoachId.Value);
            if(coach==null)return;
            
            FirstNameBox.Text=coach.FirstName;
            LastNameBox.Text=coach.LastName;
            FatherNameBox.Text=coach.FatherName;
            NationalCodeBox.Text=coach.NationalCode;
            BirthCertificateNumberBox.Text=coach.BirthCertificateNumber;
            PersonnelCodeBox.Text=coach.PersonnelCode;
            if(!string.IsNullOrEmpty(coach.BirthDate))BirthDatePicker.SelectedDate=DateTime.Parse(coach.BirthDate);
            foreach(ComboBoxItem item in GenderCombo.Items)if(item.Content.ToString()==coach.Gender)GenderCombo.SelectedItem=item;
            foreach(ComboBoxItem item in MaritalStatusCombo.Items)if(item.Content.ToString()==coach.MaritalStatus)MaritalStatusCombo.SelectedItem=item;
            ChildrenCountBox.Text=coach.ChildrenCount?.ToString();
            FieldOfStudyBox.Text=coach.FieldOfStudy;
            EducationBox.Text=coach.Education;
            MembershipTypeBox.Text=coach.MembershipType;
            if(!string.IsNullOrEmpty(coach.EntryDate))EntryDatePicker.SelectedDate=DateTime.Parse(coach.EntryDate);
            LastPositionBox.Text=coach.LastPosition;
            foreach(ComboBoxItem item in FileTypeCombo.Items)if(item.Tag?.ToString()==coach.FileType)FileTypeCombo.SelectedItem=item;
            DistrictNameBox.Text=coach.DistrictName;
            foreach(ComboBoxItem item in MilitaryStatusCombo.Items)if(item.Content.ToString()==coach.MilitaryStatus)MilitaryStatusCombo.SelectedItem=item;
            if(coach.SacrificeStatus=="دارد")SacrificeYesRadio.IsChecked=true;
            else if(coach.SacrificeStatus=="ندارد")SacrificeNoRadio.IsChecked=true;
            PhysicalStatusBox.Text=coach.PhysicalStatus;
            WeightBox.Text=coach.Weight?.ToString();
            HeightBox.Text=coach.Height?.ToString();
            BloodTypeBox.Text=coach.BloodType;
            JobBox.Text=coach.Job;
            WorkAddressBox.Text=coach.WorkAddress;
            HomeAddressBox.Text=coach.HomeAddress;
            Phone1Box.Text=coach.Phone1;
            Phone2Box.Text=coach.Phone2;
            
            var form=ServiceContainer.Get<CoachFormService>().GetByCoachId(currentCoachId.Value);
            if(form!=null)
            {
                CoachLevelBox.Text=form.CoachLevel?.ToString();
                CoachBaseBox.Text=form.CoachBase?.ToString();
                PhysicalFileNumberBox.Text=form.PhysicalFileNumber?.ToString();
                foreach(ComboBoxItem item in CollaborationStatusCombo.Items)if(item.Tag?.ToString()==form.CollaborationStatus)CollaborationStatusCombo.SelectedItem=item;
            }
            
            var docs=ServiceContainer.Get<FileService>().GetDocumentsByCoachId(currentCoachId.Value);
            var groupedDocs=docs.GroupBy(x=>x.Category).ToDictionary(x=>x.Key,x=>x.Select(d=>d.OriginalFileName).ToList());
            
            if(groupedDocs.ContainsKey(DocumentCategories.NationalCardFrontBack))NationalCardText.Text=string.Join(", ",groupedDocs[DocumentCategories.NationalCardFrontBack]);
            if(groupedDocs.ContainsKey(DocumentCategories.BirthCertificateAllPages))BirthCertText.Text=string.Join(", ",groupedDocs[DocumentCategories.BirthCertificateAllPages]);
            if(groupedDocs.ContainsKey(DocumentCategories.PersonalPhoto))PhotoText.Text=string.Join(", ",groupedDocs[DocumentCategories.PersonalPhoto]);
            if(groupedDocs.ContainsKey(DocumentCategories.MilitaryServiceCard))MilitaryText.Text=string.Join(", ",groupedDocs[DocumentCategories.MilitaryServiceCard]);
            if(groupedDocs.ContainsKey(DocumentCategories.LastDegreeCertificate))DegreeText.Text=string.Join(", ",groupedDocs[DocumentCategories.LastDegreeCertificate]);
            if(groupedDocs.ContainsKey(DocumentCategories.PublicOfficial))PublicOfficialText.Text=string.Join(", ",groupedDocs[DocumentCategories.PublicOfficial]);
            if(groupedDocs.ContainsKey(DocumentCategories.MembershipConversion))MembershipConversionText.Text=string.Join(", ",groupedDocs[DocumentCategories.MembershipConversion]);
            if(groupedDocs.ContainsKey(DocumentCategories.PreliminaryRank))PreliminaryRankText.Text=string.Join(", ",groupedDocs[DocumentCategories.PreliminaryRank]);
            if(groupedDocs.ContainsKey(DocumentCategories.AdvancedRank))AdvancedRankText.Text=string.Join(", ",groupedDocs[DocumentCategories.AdvancedRank]);
            if(groupedDocs.ContainsKey(DocumentCategories.LastPositionOrder))LastPositionOrderText.Text=string.Join(", ",groupedDocs[DocumentCategories.LastPositionOrder]);
            if(groupedDocs.ContainsKey(DocumentCategories.LastRankDelegation))LastRankDelegationText.Text=string.Join(", ",groupedDocs[DocumentCategories.LastRankDelegation]);
            if(groupedDocs.ContainsKey(DocumentCategories.LastRankCategoryDelegation))LastRankCategoryDelegationText.Text=string.Join(", ",groupedDocs[DocumentCategories.LastRankCategoryDelegation]);
            if(groupedDocs.ContainsKey(DocumentCategories.MedicalExemptionDocuments))MedicalExemptionDocumentsText.Text=string.Join(", ",groupedDocs[DocumentCategories.MedicalExemptionDocuments]);
            if(groupedDocs.ContainsKey(DocumentCategories.Cartex))CartexText.Text=string.Join(", ",groupedDocs[DocumentCategories.Cartex]);

            foreach(var course in ServiceContainer.Get<CoachingCourseService>().GetByCoachId(currentCoachId.Value))
            {
                var file=ServiceContainer.Get<CoachingCourseService>().GetFirstFileByCourseId(course.Id);
                pendingCourses.Add(new CourseViewItem{Course=course,FilePath=file?.StoredFileName});
            }
            CoursesGrid.ItemsSource=null;
            CoursesGrid.ItemsSource=pendingCourses;
            
            pendingBanks.AddRange(ServiceContainer.Get<BankAccountService>().GetByCoachId(currentCoachId.Value));
            BankGrid.ItemsSource=null;
            BankGrid.ItemsSource=pendingBanks;
            UpdateLiveHeader(null,null);
        }
        private void UpdateLiveHeader(object sender,TextChangedEventArgs e)
        {
            LiveNameText.Text=$"{FirstNameBox.Text} {LastNameBox.Text}".Trim();
            LiveNationalCodeText.Text=NationalCodeBox.Text;
        }
        private void PickCourseFileBtn_Click(object sender,RoutedEventArgs e)
        {
            var dialog=new OpenFileDialog{Filter="All Files|*.*"};
            if(dialog.ShowDialog()==true)
            {
                currentCourseFilePath=dialog.FileName;
                CourseFileText.Text=Path.GetFileName(dialog.FileName);
            }
        }
        private void ViewCourseFileBtn_Click(object sender,RoutedEventArgs e)
        {
            var item=(CourseViewItem)((FrameworkElement)sender).DataContext;
            if(item.HasFile)ServiceContainer.Get<FileService>().OpenDocument(item.FilePath);
        }
        private void PickSingleFile(string category,TextBlock target,string filter)
        {
            var dialog=new OpenFileDialog{Filter=filter,Multiselect=true};
            if(dialog.ShowDialog()==true)
            {
                if(!selectedFiles.ContainsKey(category))selectedFiles[category]=new List<string>();
                foreach(var file in dialog.FileNames)
                {
                    selectedFiles[category].Add(file);
                }
                var existing=target.Text;
                var newFiles=string.Join(", ",selectedFiles[category].Select(System.IO.Path.GetFileName));
                target.Text=string.IsNullOrEmpty(existing)?newFiles:$"{existing}, {newFiles}";
            }
        }
        private void UploadNationalCardBtn_Click(object sender,RoutedEventArgs e)=>PickSingleFile(DocumentCategories.NationalCardFrontBack,NationalCardText,"All Files|*.*");
        private void UploadBirthCertBtn_Click(object sender,RoutedEventArgs e)=>PickSingleFile(DocumentCategories.BirthCertificateAllPages,BirthCertText,"All Files|*.*");
        private void UploadPhotoBtn_Click(object sender,RoutedEventArgs e)=>PickSingleFile(DocumentCategories.PersonalPhoto,PhotoText,"All Files|*.*");
        private void UploadMilitaryBtn_Click(object sender,RoutedEventArgs e)=>PickSingleFile(DocumentCategories.MilitaryServiceCard,MilitaryText,"All Files|*.*");
        private void UploadDegreeBtn_Click(object sender,RoutedEventArgs e)=>PickSingleFile(DocumentCategories.LastDegreeCertificate,DegreeText,"All Files|*.*");
        private void UploadPublicOfficialBtn_Click(object sender,RoutedEventArgs e)=>PickSingleFile(DocumentCategories.PublicOfficial,PublicOfficialText,"All Files|*.*");
        private void UploadMembershipConversionBtn_Click(object sender,RoutedEventArgs e)=>PickSingleFile(DocumentCategories.MembershipConversion,MembershipConversionText,"All Files|*.*");
        private void UploadPreliminaryRankBtn_Click(object sender,RoutedEventArgs e)=>PickSingleFile(DocumentCategories.PreliminaryRank,PreliminaryRankText,"All Files|*.*");
        private void UploadAdvancedRankBtn_Click(object sender,RoutedEventArgs e)=>PickSingleFile(DocumentCategories.AdvancedRank,AdvancedRankText,"All Files|*.*");
        private void UploadLastPositionOrderBtn_Click(object sender,RoutedEventArgs e)=>PickSingleFile(DocumentCategories.LastPositionOrder,LastPositionOrderText,"All Files|*.*");
        private void UploadLastRankDelegationBtn_Click(object sender,RoutedEventArgs e)=>PickSingleFile(DocumentCategories.LastRankDelegation,LastRankDelegationText,"All Files|*.*");
        private void UploadLastRankCategoryDelegationBtn_Click(object sender,RoutedEventArgs e)=>PickSingleFile(DocumentCategories.LastRankCategoryDelegation,LastRankCategoryDelegationText,"All Files|*.*");
        private void UploadMedicalExemptionDocumentsBtn_Click(object sender,RoutedEventArgs e)=>PickSingleFile(DocumentCategories.MedicalExemptionDocuments,MedicalExemptionDocumentsText,"All Files|*.*");
        private void UploadCartexBtn_Click(object sender,RoutedEventArgs e)=>PickSingleFile(DocumentCategories.Cartex,CartexText,"Word Files|*.doc;*.docx");
        
        private void DownloadCartexTemplate_Click(object sender,RoutedEventArgs e)
        {
            string templatePath=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,CartexTemplateFileName);
            if(File.Exists(templatePath))
            {
                var dialog=new SaveFileDialog
                {
                    Filter="Word Document|*.docx",
                    FileName=CartexTemplateFileName,
                    Title="ذخیره فایل کارتکس خالی"
                };
                if(dialog.ShowDialog()==true)
                {
                    try
                    {
                        File.Copy(templatePath,dialog.FileName,true);
                        MessageBox.Show("فایل با موفقیت ذخیره شد. اکنون می‌توانید آن را پر کرده و در سیستم آپلود کنید.","موفق",MessageBoxButton.OK,MessageBoxImage.Information);
                    }
                    catch(Exception ex)
                    {
                        MessageBox.Show("خطا در ذخیره فایل: "+ex.Message,"خطا",MessageBoxButton.OK,MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show($"فایل قالب کارتکس ({CartexTemplateFileName}) در پوشه برنامه یافت نشد. لطفاً فایل را در مسیر {AppDomain.CurrentDomain.BaseDirectory} قرار دهید.","خطا",MessageBoxButton.OK,MessageBoxImage.Error);
            }
        }

        private void UploadCoachFormPhotoBtn_Click(object sender,RoutedEventArgs e)
        {
            var dialog=new OpenFileDialog{Filter="Image Files|*.jpg;*.jpeg;*.png;*.bmp",Multiselect=true};
            if(dialog.ShowDialog()==true)
            {
                foreach(var file in dialog.FileNames)
                {
                    selectedPhotos.Add(file);
                    CoachFormPhotosList.Items.Add(Path.GetFileName(file));
                }
            }
        }
        private void AddCourseBtn_Click(object sender,RoutedEventArgs e)
        {
            var course=new CoachingCourse
            {
                CourseType=(CourseTypeCombo.SelectedItem as ComboBoxItem)?.Tag?.ToString(),
                CourseName=CourseNameBox.Text.Trim(),
                Location=CourseLocationBox.Text.Trim(),
                StartDate=CourseStartPicker.SelectedDate?.ToString("yyyy-MM-dd"),
                EndDate=CourseEndPicker.SelectedDate?.ToString("yyyy-MM-dd"),
                DaysCount=int.TryParse(CourseDaysBox.Text,out var cd)?cd:null,
                Description=CourseDescBox.Text.Trim()
            };
            pendingCourses.Add(new CourseViewItem{Course=course,FilePath=currentCourseFilePath});
            CoursesGrid.ItemsSource=null;
            CoursesGrid.ItemsSource=pendingCourses;
            CourseNameBox.Text="";
            CourseLocationBox.Text="";
            CourseStartPicker.SelectedDate=null;
            CourseEndPicker.SelectedDate=null;
            CourseDaysBox.Text="";
            CourseDescBox.Text="";
            currentCourseFilePath=null;
            CourseFileText.Text="";
        }
        private void DeleteCourseBtn_Click(object sender,RoutedEventArgs e)
        {
            var item=(CourseViewItem)((FrameworkElement)sender).DataContext;
            if(item.Course.Id>0)ServiceContainer.Get<CoachingCourseService>().Delete(item.Course.Id);
            pendingCourses.Remove(item);
            CoursesGrid.ItemsSource=null;
            CoursesGrid.ItemsSource=pendingCourses;
        }
        private void AddBankBtn_Click(object sender,RoutedEventArgs e)
        {
            var bank=new BankAccount
            {
                BankName=BankNameBox.Text.Trim(),
                AccountNumber=AccountNumberBox.Text.Trim(),
                IBAN=IBANBox.Text.Trim(),
                CardNumber=CardNumberBox.Text.Trim()
            };
            pendingBanks.Add(bank);
            BankGrid.ItemsSource=null;
            BankGrid.ItemsSource=pendingBanks;
            BankNameBox.Text="";
            AccountNumberBox.Text="";
            IBANBox.Text="";
            CardNumberBox.Text="";
        }
        private void DeleteBankBtn_Click(object sender,RoutedEventArgs e)
        {
            var bank=(BankAccount)((FrameworkElement)sender).DataContext;
            if(bank.Id>0)ServiceContainer.Get<BankAccountService>().Delete(bank.Id);
            pendingBanks.Remove(bank);
            BankGrid.ItemsSource=null;
            BankGrid.ItemsSource=pendingBanks;
        }
        private void SaveButton_Click(object sender,RoutedEventArgs e)
        {
            try
            {
                var coachService=ServiceContainer.Get<CoachService>();
                var fileService=ServiceContainer.Get<FileService>();
                
                var coach=new Coach
                {
                    Id=currentCoachId??0,
                    FirstName=FirstNameBox.Text.Trim(),
                    LastName=LastNameBox.Text.Trim(),
                    FatherName=FatherNameBox.Text.Trim(),
                    NationalCode=NationalCodeBox.Text.Trim(),
                    BirthCertificateNumber=BirthCertificateNumberBox.Text.Trim(),
                    PersonnelCode=PersonnelCodeBox.Text.Trim(),
                    BirthDate=BirthDatePicker.SelectedDate?.ToString("yyyy-MM-dd"),
                    Gender=(GenderCombo.SelectedItem as ComboBoxItem)?.Content?.ToString(),
                    MaritalStatus=(MaritalStatusCombo.SelectedItem as ComboBoxItem)?.Content?.ToString(),
                    ChildrenCount=int.TryParse(ChildrenCountBox.Text,out var cc)?cc:null,
                    FieldOfStudy=FieldOfStudyBox.Text.Trim(),
                    Education=EducationBox.Text.Trim(),
                    MembershipType=MembershipTypeBox.Text.Trim(),
                    EntryDate=EntryDatePicker.SelectedDate?.ToString("yyyy-MM-dd"),
                    LastPosition=LastPositionBox.Text.Trim(),
                    FileType=(FileTypeCombo.SelectedItem as ComboBoxItem)?.Tag?.ToString(),
                    DistrictName=DistrictNameBox.Text.Trim(),
                    MilitaryStatus=(MilitaryStatusCombo.SelectedItem as ComboBoxItem)?.Content?.ToString(),
                    SacrificeStatus=SacrificeYesRadio.IsChecked==true?"دارد":SacrificeNoRadio.IsChecked==true?"ندارد":"",
                    PhysicalStatus=PhysicalStatusBox.Text.Trim(),
                    Weight=double.TryParse(WeightBox.Text,out var w)?w:null,
                    Height=double.TryParse(HeightBox.Text,out var h)?h:null,
                    BloodType=BloodTypeBox.Text.Trim(),
                    Job=JobBox.Text.Trim(),
                    WorkAddress=WorkAddressBox.Text.Trim(),
                    HomeAddress=HomeAddressBox.Text.Trim(),
                    Phone1=Phone1Box.Text.Trim(),
                    Phone2=Phone2Box.Text.Trim()
                };
                if(coachService.IsNationalCodeExists(coach.NationalCode,currentCoachId))
                {
                    MessageBox.Show("کد ملی وارد شده تکراری است","خطا",MessageBoxButton.OK,MessageBoxImage.Warning);
                    return;
                }
                if(currentCoachId.HasValue)coachService.Update(coach);
                else currentCoachId=coachService.Create(coach);
                
                var formService=ServiceContainer.Get<CoachFormService>();
                formService.Save(currentCoachId.Value,new CoachForm{
                    CoachLevel=int.TryParse(CoachLevelBox.Text,out var cl)?cl:null,
                    CoachBase=int.TryParse(CoachBaseBox.Text,out var cb)?cb:null,
                    PhysicalFileNumber=int.TryParse(PhysicalFileNumberBox.Text,out var pfn)?pfn:null,
                    CollaborationStatus=(CollaborationStatusCombo.SelectedItem as ComboBoxItem)?.Tag?.ToString()
                });
                
                foreach(var kvp in selectedFiles)
                {
                    foreach(var file in kvp.Value)
                    {
                        var stored=fileService.SaveToDisk(file);
                        string originalName=System.IO.Path.GetFileName(file);
                        if(kvp.Key==DocumentCategories.Cartex)
                        {
                            string ext=System.IO.Path.GetExtension(file);
                            originalName=$"کارتکس_{coach.FirstName}_{coach.LastName}_{coach.NationalCode}{ext}";
                        }
                        fileService.RegisterDocument(currentCoachId.Value,kvp.Key,originalName,stored,new System.IO.FileInfo(file).Length);
                    }
                }
                
                foreach(var photo in selectedPhotos)
                {
                    var stored=fileService.SaveToDisk(photo);
                    fileService.RegisterDocument(currentCoachId.Value,DocumentCategories.CoachFormPhoto,Path.GetFileName(photo),stored,new FileInfo(photo).Length);
                }
                
                var courseService=ServiceContainer.Get<CoachingCourseService>();
                foreach(var item in pendingCourses)
                {
                    if(item.Course.Id==0)
                    {
                        item.Course.CoachId=currentCoachId.Value;
                        item.Course.Id=courseService.Create(item.Course);
                        if(!string.IsNullOrEmpty(item.FilePath))
                        {
                            var stored=fileService.SaveToDisk(item.FilePath);
                            courseService.AddFile(item.Course.Id,Path.GetFileName(item.FilePath),stored,new FileInfo(item.FilePath).Length);
                        }
                    }
                }
                
                foreach(var bank in pendingBanks)if(bank.Id==0){bank.CoachId=currentCoachId.Value;ServiceContainer.Get<BankAccountService>().Create(bank);}
                SaveDynamicFields();
                MessageBox.Show("اطلاعات با موفقیت ذخیره شد. فرم برای ثبت جدید آماده است.","موفق",MessageBoxButton.OK,MessageBoxImage.Information);
                Session.NotifyDataChanged();
                ClearForm();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString(), "خطای دقیق ذخیره‌سازی");
                ErrorText.Text="خطا در ذخیره اطلاعات، دوباره تلاش کنید";
            }
        }
        private void CancelButton_Click(object sender,RoutedEventArgs e)
        {
            Close();
        }
        private void ClearForm()
        {
            currentCoachId=null;
            FirstNameBox.Text=""; LastNameBox.Text=""; FatherNameBox.Text="";
            NationalCodeBox.Text=""; BirthCertificateNumberBox.Text=""; PersonnelCodeBox.Text="";
            BirthDatePicker.SelectedDate=null; GenderCombo.SelectedIndex=-1;
            MaritalStatusCombo.SelectedIndex=-1; ChildrenCountBox.Text="";
            FieldOfStudyBox.Text=""; EducationBox.Text=""; MembershipTypeBox.Text="";
            EntryDatePicker.SelectedDate=null; LastPositionBox.Text=""; FileTypeCombo.SelectedIndex=-1;
            DistrictNameBox.Text=""; MilitaryStatusCombo.SelectedIndex=-1; PhysicalStatusBox.Text="";CourseLocationBox.Text="";
            SacrificeYesRadio.IsChecked=false; SacrificeNoRadio.IsChecked=false;
            WeightBox.Text=""; HeightBox.Text=""; BloodTypeBox.Text="";
            JobBox.Text=""; WorkAddressBox.Text=""; HomeAddressBox.Text="";
            Phone1Box.Text=""; Phone2Box.Text="";
            CoachLevelBox.Text=""; CoachBaseBox.Text=""; PhysicalFileNumberBox.Text="";
            CollaborationStatusCombo.SelectedIndex=-1;
            CourseNameBox.Text=""; CourseStartPicker.SelectedDate=null; CourseEndPicker.SelectedDate=null;
            CourseDaysBox.Text=""; CourseDescBox.Text=""; CourseFileText.Text="";
            BankNameBox.Text=""; AccountNumberBox.Text=""; IBANBox.Text=""; CardNumberBox.Text="";
            selectedFiles.Clear(); selectedPhotos.Clear(); pendingCourses.Clear(); pendingBanks.Clear();
            CoursesGrid.ItemsSource=null; BankGrid.ItemsSource=null; CoachFormPhotosList.Items.Clear();
            dynamicControls.Clear(); dynamicFilePaths.Clear();
            DynamicFieldsContainer.Children.Clear();
            
            NationalCardText.Text=""; BirthCertText.Text=""; PhotoText.Text=""; MilitaryText.Text=""; DegreeText.Text="";
            PublicOfficialText.Text=""; MembershipConversionText.Text=""; PreliminaryRankText.Text=""; AdvancedRankText.Text="";
            LastPositionOrderText.Text=""; LastRankDelegationText.Text=""; LastRankCategoryDelegationText.Text="";
            MedicalExemptionDocumentsText.Text=""; CartexText.Text="";

            UpdateLiveHeader(null,null);
            ErrorText.Text="";
            HeaderTitle.Text="ثبت نام مربی";
            LoadDynamicFields();
        }
        private void ManageFilesButton_Click(object sender,RoutedEventArgs e)
        {
            if(currentCoachId.HasValue)
            {
                new DocumentManagerWindow(currentCoachId.Value){Owner=this}.ShowDialog();
            }
            else
            {
                MessageBox.Show("ابتدا اطلاعات مربی را ذخیره کنید","توجه",MessageBoxButton.OK,MessageBoxImage.Warning);
            }
        }
        private void AddNewTitleBtn_Click(object sender,RoutedEventArgs e)
        {
            var window=new CustomFieldManagerWindow{Owner=this};
            window.ShowDialog();
            LoadDynamicFields();
        }
        private void LoadDynamicFields()
        {
            DynamicFieldsContainer.Children.Clear();
            dynamicControls.Clear();
            var fields=ServiceContainer.Get<CustomFieldService>().GetAll();
            if(!fields.Any())return;
            var values=new Dictionary<long, CustomFieldValue>();
            if(currentCoachId.HasValue)
            {
                values=ServiceContainer.Get<CustomFieldService>().GetValuesByCoachId(currentCoachId.Value).ToDictionary(x=>x.FieldId);
            }
            var sectionGroups=fields.GroupBy(x=>string.IsNullOrWhiteSpace(x.SectionTitle)?"بخش جدید":x.SectionTitle);
            foreach(var sectionGroup in sectionGroups)
            {
                DynamicFieldsContainer.Children.Add(new Border
                {
                    Background=new SolidColorBrush(Color.FromRgb(31,111,235)),
                    Padding=new Thickness(10),
                    Margin=new Thickness(0,15,0,5),
                    Child=new TextBlock
                    {
                        Text=sectionGroup.Key,
                        Foreground=Brushes.White,
                        FontWeight=FontWeights.Bold,
                        FontSize=14
                    }
                });
                var grid=new UniformGrid{Columns=3,Margin=new Thickness(0,10,0,10)};
                foreach(var field in sectionGroup)
                {
                    var stack=new StackPanel{Margin=new Thickness(5)};
                    stack.Children.Add(new TextBlock{Text=field.Title,FontSize=12,Foreground=new SolidColorBrush(Color.FromRgb(44,62,80)),Margin=new Thickness(0,0,0,4)});
                    if(field.FieldType==CustomFieldTypes.Text||field.FieldType==CustomFieldTypes.Number)
                    {
                        var tb=new TextBox{Height=30,Tag=field};
                        if(values.ContainsKey(field.Id))tb.Text=values[field.Id].Value;
                        stack.Children.Add(tb);
                        dynamicControls.Add(tb,field);
                    }
                    else if(field.FieldType==CustomFieldTypes.Date)
                    {
                        var dp=new ShamsiDatePicker{Height=30,Tag=field};
                        if(values.ContainsKey(field.Id)&&!string.IsNullOrEmpty(values[field.Id].Value))dp.SelectedDate=DateTime.Parse(values[field.Id].Value);
                        stack.Children.Add(dp);
                        dynamicControls.Add(dp,field);
                    }
                    else if(field.FieldType==CustomFieldTypes.Select)
                    {
                        var cb=new ComboBox{Height=30,Tag=field};
                        if(!string.IsNullOrEmpty(field.Options))foreach(var opt in field.Options.Split(','))cb.Items.Add(opt.Trim());
                        if(values.ContainsKey(field.Id))cb.SelectedItem=values[field.Id].Value;
                        stack.Children.Add(cb);
                        dynamicControls.Add(cb,field);
                    }
                    else if(field.FieldType==CustomFieldTypes.Checkbox)
                    {
                        var wrap=new WrapPanel{Tag=field,Margin=new Thickness(0,4,0,0)};
                        if(!string.IsNullOrEmpty(field.Options))
                        {
                            var opts=field.Options.Split(',');
                            for(int i=0;i<opts.Length&&i<6;i++)
                            {
                                var chk=new CheckBox{Content=opts[i].Trim(),Margin=new Thickness(0,0,10,5),VerticalAlignment=VerticalAlignment.Center};
                                if(values.ContainsKey(field.Id)&&!string.IsNullOrEmpty(values[field.Id].Value)&&values[field.Id].Value.Split(',').Contains(opts[i].Trim()))chk.IsChecked=true;
                                wrap.Children.Add(chk);
                            }
                        }
                        stack.Children.Add(wrap);
                        dynamicControls.Add(wrap,field);
                    }
                    else if(field.FieldType==CustomFieldTypes.Radio)
                    {
                        var wrap=new WrapPanel{Tag=field,Margin=new Thickness(0,4,0,0)};
                        if(!string.IsNullOrEmpty(field.Options))
                        {
                            var opts=field.Options.Split(',');
                            var groupName="Radio_"+field.Id;
                            for(int i=0;i<opts.Length&&i<6;i++)
                            {
                                var rb=new RadioButton{Content=opts[i].Trim(),GroupName=groupName,Margin=new Thickness(0,0,10,5),VerticalAlignment=VerticalAlignment.Center};
                                if(values.ContainsKey(field.Id)&&values[field.Id].Value==opts[i].Trim())rb.IsChecked=true;
                                wrap.Children.Add(rb);
                            }
                        }
                        stack.Children.Add(wrap);
                        dynamicControls.Add(wrap,field);
                    }
                    else if(field.FieldType==CustomFieldTypes.MultiSelect)
                    {
                        var lb=new ListBox{Height=80,Tag=field};
                        lb.SelectionMode=SelectionMode.Multiple;
                        if(!string.IsNullOrEmpty(field.Options))foreach(var opt in field.Options.Split(','))lb.Items.Add(opt.Trim());
                        stack.Children.Add(lb);
                        dynamicControls.Add(lb,field);
                    }
                    else if(field.FieldType==CustomFieldTypes.File||field.FieldType==CustomFieldTypes.TemplateRoundtrip)
                    {
                        var sp=new StackPanel{Orientation=Orientation.Horizontal};
                        var btn=new Button{Content="انتخاب فایل",Height=30,Width=100,Tag=field};
                        btn.Click+=DynamicFileUpload_Click;
                        var lbl=new TextBlock{VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(10,0,0,0),Text="بدون فایل"};
                        if(values.ContainsKey(field.Id)&&!string.IsNullOrEmpty(values[field.Id].Value))lbl.Text=values[field.Id].Value;
                        sp.Children.Add(btn);
                        sp.Children.Add(lbl);
                        stack.Children.Add(sp);
                        dynamicControls.Add(btn,field);
                        dynamicControls.Add(lbl,field);
                        
                        if(field.FieldType==CustomFieldTypes.TemplateRoundtrip&&!string.IsNullOrEmpty(field.TemplateStoredFileName))
                        {
                            var dlBtn=new Button{Content="دانلود قالب",Height=24,Margin=new Thickness(0,4,0,0),Tag=field.TemplateStoredFileName,Background=new SolidColorBrush(Color.FromRgb(31,111,235)),Foreground=Brushes.White,BorderThickness=new Thickness(0)};
                            dlBtn.Click+=DownloadTemplate_Click;
                            stack.Children.Add(dlBtn);
                        }
                    }
                    grid.Children.Add(stack);
                }
                DynamicFieldsContainer.Children.Add(grid);
            }
        }
        private void DynamicFileUpload_Click(object sender,RoutedEventArgs e)
        {
            var btn=sender as Button;
            var field=btn.Tag as CustomField;
            var dialog=new OpenFileDialog{Filter="All Files|*.*"};
            if(dialog.ShowDialog()==true)
            {
                dynamicFilePaths[field.Id]=dialog.FileName;
                var sp=btn.Parent as StackPanel;
                var lbl=sp.Children[1] as TextBlock;
                lbl.Text=Path.GetFileName(dialog.FileName);
            }
        }
        private void DownloadTemplate_Click(object sender,RoutedEventArgs e)
        {
            var btn=sender as Button;
            var storedName=btn.Tag?.ToString();
            if(string.IsNullOrEmpty(storedName))return;
            try
            {
                var fullPath=Path.Combine(AppPaths.Files,storedName);
                if(File.Exists(fullPath))
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(fullPath){UseShellExecute=true});
                }
                else
                {
                    MessageBox.Show("فایل قالب یافت نشد","خطا",MessageBoxButton.OK,MessageBoxImage.Error);
                }
            }
            catch(Exception)
            {
                MessageBox.Show("خطا در باز کردن فایل قالب","خطا",MessageBoxButton.OK,MessageBoxImage.Error);
            }
        }
        private void SaveDynamicFields()
        {
            if(!currentCoachId.HasValue)return;
            var service=ServiceContainer.Get<CustomFieldService>();
            foreach(var kvp in dynamicControls)
            {
                var field=kvp.Value;
                if(kvp.Key is TextBox tb)service.SaveValue(currentCoachId.Value,field.Id,tb.Text.Trim());
                else if(kvp.Key is ShamsiDatePicker dp)service.SaveValue(currentCoachId.Value,field.Id,dp.SelectedDate?.ToString("yyyy-MM-dd"));
                else if(kvp.Key is ComboBox cb)service.SaveValue(currentCoachId.Value,field.Id,cb.SelectedItem?.ToString());
                else if(kvp.Key is WrapPanel wrap && kvp.Value.FieldType==CustomFieldTypes.Checkbox)
                {
                    var selected=new List<string>();
                    foreach(var child in wrap.Children)
                    {
                        if(child is CheckBox chk && chk.IsChecked==true)selected.Add(chk.Content.ToString());
                    }
                    service.SaveValue(currentCoachId.Value,field.Id,string.Join(",",selected));
                }
                else if(kvp.Key is WrapPanel wrapRadio && kvp.Value.FieldType==CustomFieldTypes.Radio)
                {
                    var selected="";
                    foreach(var child in wrapRadio.Children)
                    {
                        if(child is RadioButton rb && rb.IsChecked==true){selected=rb.Content.ToString();break;}
                    }
                    service.SaveValue(currentCoachId.Value,field.Id,selected);
                }
                else if(kvp.Key is ListBox lb)
                {
                    var selected=new List<string>();
                    foreach(var item in lb.SelectedItems)selected.Add(item.ToString());
                    service.SaveValue(currentCoachId.Value,field.Id,string.Join(",",selected));
                }
                else if(kvp.Key is Button btn && btn.Content.ToString()=="انتخاب فایل")
                {
                    var sp=btn.Parent as StackPanel;
                    var lbl=sp.Children[1] as TextBlock;
                    service.SaveValue(currentCoachId.Value,field.Id,lbl.Text);
                }
            }
            foreach(var kvp in dynamicFilePaths)
            {
                var stored=ServiceContainer.Get<FileService>().SaveToDisk(kvp.Value);
                service.SaveValue(currentCoachId.Value,kvp.Key,Path.GetFileName(kvp.Value));
                var valId=service.GetValueId(currentCoachId.Value,kvp.Key);
                if(valId>0)service.SaveFile(valId,Path.GetFileName(kvp.Value),stored,new FileInfo(kvp.Value).Length);
            }
            dynamicFilePaths.Clear();
        }
        private void TitleBar_MouseLeftButtonDown(object sender,MouseButtonEventArgs e)
        {
            if(e.ClickCount==2)WindowState=WindowState==WindowState.Maximized?WindowState.Normal:WindowState.Maximized;
            else if(e.LeftButton==MouseButtonState.Pressed)DragMove();
        }
        private void Minimize_Click(object sender,RoutedEventArgs e)=>WindowState=WindowState.Minimized;
        private void Maximize_Click(object sender,RoutedEventArgs e)=>WindowState=WindowState==WindowState.Maximized?WindowState.Normal:WindowState.Maximized;
        private void Close_Click(object sender,RoutedEventArgs e)=>Close();
        private void Window_StateChanged(object sender,System.EventArgs e)
        {
            if(MaximizeBtn!=null)MaximizeBtn.Content=WindowState==WindowState.Maximized?"❐":"□";
        }
        private void FormatIBAN(object sender,TextChangedEventArgs e)
        {
            var tb=(TextBox)sender;
            var text=tb.Text.Replace("_","").Replace(" ","").Replace("IR","").Replace("ir","");
            if(text.Length>24)text=text.Substring(0,24);
            var res="IR_";
            for(int i=0;i<text.Length;i++)
            {
                if(i>0&&i%4==0)res+="_";
                res+=text[i];
            }
            if(tb.Text!=res)
            {
                tb.Text=res;
                tb.CaretIndex=tb.Text.Length;
            }
        }
        private void FormatCard(object sender,TextChangedEventArgs e)
        {
            var tb=(TextBox)sender;
            var text=tb.Text.Replace("_","").Replace(" ","");
            if(text.Length>16)text=text.Substring(0,16);
            var res="";
            for(int i=0;i<text.Length;i++)
            {
                if(i>0&&i%4==0)res+="_";
                res+=text[i];
            }
            if(tb.Text!=res)
            {
                tb.Text=res;
                tb.CaretIndex=tb.Text.Length;
            }
        }
    }
}
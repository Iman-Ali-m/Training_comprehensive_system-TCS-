using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Dapper;
using ClosedXML.Excel;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using CCS.Core;
using CCS.Data;
using System.Globalization;
namespace CCS.Services
{
    public class ResumeExportService
    {
        private string GetShamsiDate(string dateStr)
        {
            if(string.IsNullOrEmpty(dateStr))return "";
            if(DateTime.TryParse(dateStr,out var dt))
            {
                var pc=new PersianCalendar();
                return $"{pc.GetYear(dt):0000}/{pc.GetMonth(dt):00}/{pc.GetDayOfMonth(dt):00}";
            }
            return dateStr;
        }
        private string FormatIBANString(string iban)
        {
            if(string.IsNullOrEmpty(iban))return "";
            var text=iban.Replace("_","").Replace(" ","").Replace("IR","").Replace("ir","");
            if(text.Length>24)text=text.Substring(0,24);
            var res="IR_";
            for(int i=0;i<text.Length;i++)
            {
                if(i>0&&i%4==0)res+="_";
                res+=text[i];
            }
            return res;
        }

        private string FormatCardString(string card)
        {
            if(string.IsNullOrEmpty(card))return "";
            var text=card.Replace("_","").Replace(" ","");
            if(text.Length>16)text=text.Substring(0,16);
            var res="";
            for(int i=0;i<text.Length;i++)
            {
                if(i>0&&i%4==0)res+="_";
                res+=text[i];
            }
            return res;
        }

        public void ExportExcelBulk(List<long> coachIds,string filePath)
        {
            using(var connection=Database.Open())
            {
                using(var workbook=new XLWorkbook())
                {
                    var worksheet=workbook.Worksheets.Add("خروجی جامع");
                    worksheet.RightToLeft=true;
                    var fields=connection.Query<CustomField>("SELECT * FROM CustomFields ORDER BY DisplayOrder").ToList();
                    var coaches=connection.Query<Coach>("SELECT * FROM Coaches WHERE Id IN @ids",new{ids=coachIds}).ToList();
                    var baseCols=new List<string>{"نام","نام خانوادگی","نام پدر","شماره ملی","شماره شناسنامه","کد پرسنلی","تاریخ تولد","جنسیت","وضعیت تاهل","تعداد فرزندان","رشته تحصیلی","تحصیلات","نوع عضویت","تاریخ ورود","آخرین مسئولیت","نوع پرونده","نام ناحیه","وضعیت خدمت","وضعیت جسمانی","وزن","قد","گروه خونی","وضعیت ایثارگری","شغل","آدرس محل کار","آدرس منزل","شماره تماس ۱","شماره تماس ۲","سطح مربی","پایه مربی","شماره پرونده فیزیکی","وضعیت همکاری","اطلاعات بانکی","دوره‌های مربیگری"};
                    int colIndex=1;
                    foreach(var col in baseCols)
                    {
                        worksheet.Cell(1,colIndex).Value=col;
                        worksheet.Cell(1,colIndex).Style.Font.Bold=true;
                        colIndex++;
                    }
                    foreach(var dc in DocumentCategories.PersianNames)
                    {
                        worksheet.Cell(1,colIndex).Value=dc.Value;
                        worksheet.Cell(1,colIndex).Style.Font.Bold=true;
                        colIndex++;
                    }
                    foreach(var f in fields)
                    {
                        worksheet.Cell(1,colIndex).Value=f.SectionTitle+" - "+f.Title;
                        worksheet.Cell(1,colIndex).Style.Font.Bold=true;
                        colIndex++;
                    }
                    int rowIndex=2;
                    var customValues=connection.Query<CustomFieldValue>("SELECT * FROM CustomFieldValues").ToLookup(x=>x.CoachId);
                    var forms=connection.Query<CoachForm>("SELECT * FROM CoachForms").ToDictionary(x=>x.CoachId);
                    var docs=connection.Query<CoachDocument>("SELECT * FROM CoachDocuments").ToLookup(x=>x.CoachId);
                    var banks=connection.Query<BankAccount>("SELECT * FROM BankAccounts").ToLookup(x=>x.CoachId);
                    var courses=connection.Query<CoachingCourse>("SELECT * FROM CoachingCourses").ToLookup(x=>x.CoachId);
                    
                    foreach(var coach in coaches)
                    {
                        var form=forms.ContainsKey(coach.Id)?forms[coach.Id]:null;
                        int c=1;
                        worksheet.Cell(rowIndex,c++).Value=coach.FirstName;
                        worksheet.Cell(rowIndex,c++).Value=coach.LastName;
                        worksheet.Cell(rowIndex,c++).Value=coach.FatherName;
                        worksheet.Cell(rowIndex,c++).Value=coach.NationalCode;
                        worksheet.Cell(rowIndex,c++).Value=coach.BirthCertificateNumber;
                        worksheet.Cell(rowIndex,c++).Value=coach.PersonnelCode;
                        worksheet.Cell(rowIndex,c++).Value=GetShamsiDate(coach.BirthDate);
                        worksheet.Cell(rowIndex,c++).Value=coach.Gender;
                        worksheet.Cell(rowIndex,c++).Value=coach.MaritalStatus;
                        worksheet.Cell(rowIndex,c++).Value=coach.ChildrenCount;
                        worksheet.Cell(rowIndex,c++).Value=coach.FieldOfStudy;
                        worksheet.Cell(rowIndex,c++).Value=coach.Education;
                        worksheet.Cell(rowIndex,c++).Value=coach.MembershipType;
                        worksheet.Cell(rowIndex,c++).Value=GetShamsiDate(coach.EntryDate);
                        worksheet.Cell(rowIndex,c++).Value=coach.LastPosition;
                        worksheet.Cell(rowIndex,c++).Value=GetPersianName(FileTypes.PersianNames,coach.FileType);
                        worksheet.Cell(rowIndex,c++).Value=coach.DistrictName;
                        worksheet.Cell(rowIndex,c++).Value=coach.MilitaryStatus;
                        worksheet.Cell(rowIndex,c++).Value=coach.PhysicalStatus;
                        worksheet.Cell(rowIndex,c++).Value=coach.Weight;
                        worksheet.Cell(rowIndex,c++).Value=coach.Height;
                        worksheet.Cell(rowIndex,c++).Value=coach.BloodType;
                        worksheet.Cell(rowIndex,c++).Value=coach.SacrificeStatus;
                        worksheet.Cell(rowIndex,c++).Value=coach.Job;
                        worksheet.Cell(rowIndex,c++).Value=coach.WorkAddress;
                        worksheet.Cell(rowIndex,c++).Value=coach.HomeAddress;
                        worksheet.Cell(rowIndex,c++).Value=coach.Phone1;
                        worksheet.Cell(rowIndex,c++).Value=coach.Phone2;
                        worksheet.Cell(rowIndex,c++).Value=form?.CoachLevel;
                        worksheet.Cell(rowIndex,c++).Value=form?.CoachBase;
                        worksheet.Cell(rowIndex,c++).Value=form?.PhysicalFileNumber;
                        worksheet.Cell(rowIndex,c++).Value=form!=null?GetPersianName(CollaborationStatus.PersianNames,form.CollaborationStatus):"";
                        
                        var coachBanks=banks[coach.Id].Select(b=>$"{b.BankName} | حساب: {b.AccountNumber} | شبا: {FormatIBANString(b.IBAN)} | کارت: {FormatCardString(b.CardNumber)}").ToList();
                        worksheet.Cell(rowIndex,c++).Value=string.Join(" // ",coachBanks);
                        
                        var coachCourses=courses[coach.Id].Select(cr=>$"{GetPersianName(CourseTypes.PersianNames,cr.CourseType)} | نام: {cr.CourseName} | شروع: {GetShamsiDate(cr.StartDate)} | پایان: {GetShamsiDate(cr.EndDate)} | محل: {cr.Location} | روز: {cr.DaysCount} | توضیحات: {cr.Description}").ToList();
                        worksheet.Cell(rowIndex,c++).Value=string.Join(" // ",coachCourses);
                        
                        var coachDocs=docs[coach.Id].ToList();
                        foreach(var dc in DocumentCategories.PersianNames)
                        {
                            var d=coachDocs.FirstOrDefault(x=>x.Category==dc.Key);
                            worksheet.Cell(rowIndex,c++).Value=d!=null?d.OriginalFileName:"ندارد";
                        }
                        var coachVals=customValues[coach.Id].ToDictionary(x=>x.FieldId);
                        foreach(var f in fields)
                        {
                            string val=coachVals.ContainsKey(f.Id)?coachVals[f.Id].Value:"";
                            if(f.FieldType==CustomFieldTypes.Date&&!string.IsNullOrEmpty(val))val=GetShamsiDate(val);
                            worksheet.Cell(rowIndex,c++).Value=val;
                        }
                        rowIndex++;
                    }
                    worksheet.Columns().AdjustToContents();
                    workbook.SaveAs(filePath);
                }
            }
        }

        private string GetPersianName(Dictionary<string,string> dict,string key)
        {
            if(string.IsNullOrEmpty(key))return "";
            return dict.ContainsKey(key)?dict[key]:key;
        }
        
        public void ExportExcel(long coachId,string destinationFolder)
        {
            using(var connection=Database.Open())
            {
                var coach=connection.QueryFirstOrDefault<Coach>("SELECT * FROM Coaches WHERE Id=@coachId",new{coachId});
                if(coach==null)return;
                using(var workbook=new XLWorkbook())
                {
                    var worksheet=workbook.Worksheets.Add("رزومه");
                    worksheet.RightToLeft=true;
                    var row=1;
                    void AddRow(string label,string value)
                    {
                        worksheet.Cell(row,1).Value=label;
                        worksheet.Cell(row,1).Style.Font.Bold=true;
                        worksheet.Cell(row,2).Value=value??"";
                        row++;
                    }
                    AddRow("نام",coach.FirstName);
                    AddRow("نام خانوادگی",coach.LastName);
                    AddRow("نام پدر",coach.FatherName);
                    AddRow("شماره ملی",coach.NationalCode);
                    AddRow("شماره شناسنامه",coach.BirthCertificateNumber);
                    AddRow("کد پرسنلی",coach.PersonnelCode);
                    AddRow("تاریخ تولد",GetShamsiDate(coach.BirthDate));
                    AddRow("جنسیت",coach.Gender);
                    AddRow("وضعیت تاهل",coach.MaritalStatus);
                    AddRow("تعداد فرزندان",coach.ChildrenCount?.ToString());
                    AddRow("رشته تحصیلی",coach.FieldOfStudy);
                    AddRow("تحصیلات",coach.Education);
                    AddRow("نوع عضویت",coach.MembershipType);
                    AddRow("تاریخ ورود",GetShamsiDate(coach.EntryDate));
                    AddRow("آخرین مسئولیت",coach.LastPosition);
                    AddRow("نوع پرونده",GetPersianName(FileTypes.PersianNames,coach.FileType));
                    AddRow("نام ناحیه",coach.DistrictName);
                    AddRow("وضعیت سربازی",coach.MilitaryStatus);
                    AddRow("وضعیت جسمانی",coach.PhysicalStatus);
                    AddRow("وزن",coach.Weight?.ToString());
                    AddRow("قد",coach.Height?.ToString());
                    AddRow("گروه خونی",coach.BloodType);
                    AddRow("وضعیت ایثارگری",coach.SacrificeStatus);
                    AddRow("شغل",coach.Job);
                    AddRow("آدرس محل کار",coach.WorkAddress);
                    AddRow("آدرس منزل",coach.HomeAddress);
                    AddRow("شماره تماس ۱",coach.Phone1);
                    AddRow("شماره تماس ۲",coach.Phone2);
                    
                    var form=connection.QueryFirstOrDefault<CoachForm>("SELECT * FROM CoachForms WHERE CoachId=@coachId",new{coachId});
                    if(form!=null)
                    {
                        row++;worksheet.Cell(row,1).Value="فرم سازمانی";worksheet.Cell(row,1).Style.Font.Bold=true;row++;
                        AddRow("سطح مربی",form.CoachLevel?.ToString());
                        AddRow("پایه مربی",form.CoachBase?.ToString());
                        AddRow("شماره پرونده فیزیکی",form.PhysicalFileNumber?.ToString());
                        AddRow("وضعیت همکاری",GetPersianName(CollaborationStatus.PersianNames,form.CollaborationStatus));
                    }
                    
                    var courses=connection.Query<CoachingCourse>("SELECT * FROM CoachingCourses WHERE CoachId=@coachId",new{coachId}).ToList();
                    if(courses.Count>0)
                    {
                        row++;worksheet.Cell(row,1).Value="دوره‌های مربیگری";worksheet.Cell(row,1).Style.Font.Bold=true;worksheet.Cell(row,1).Style.Fill.BackgroundColor=XLColor.LightGray;row++;
                        worksheet.Cell(row,1).Value="نوع";worksheet.Cell(row,2).Value="نام دوره";worksheet.Cell(row,3).Value="شروع";worksheet.Cell(row,4).Value="پایان";
                        worksheet.Row(row).Style.Font.Bold=true;row++;
                        foreach(var c in courses)
                        {
                            worksheet.Cell(row,1).Value=GetPersianName(CourseTypes.PersianNames,c.CourseType);
                            worksheet.Cell(row,2).Value=c.CourseName;
                            worksheet.Cell(row,3).Value=GetShamsiDate(c.StartDate);
                            worksheet.Cell(row,4).Value=GetShamsiDate(c.EndDate);
                            row++;
                        }
                    }
                    
                    var banks=connection.Query<BankAccount>("SELECT * FROM BankAccounts WHERE CoachId=@coachId",new{coachId}).ToList();
                    if(banks.Count>0)
                    {
                        row++;worksheet.Cell(row,1).Value="اطلاعات بانکی";worksheet.Cell(row,1).Style.Font.Bold=true;row++;
                        worksheet.Cell(row,1).Value="بانک";worksheet.Cell(row,2).Value="حساب";worksheet.Cell(row,3).Value="شبا";worksheet.Cell(row,4).Value="کارت";
                        worksheet.Row(row).Style.Font.Bold=true;row++;
                        foreach(var b in banks)
                        {
                            worksheet.Cell(row,1).Value=b.BankName;worksheet.Cell(row,2).Value=b.AccountNumber;worksheet.Cell(row,3).Value=b.IBAN;worksheet.Cell(row,4).Value=b.CardNumber;row++;
                        }
                    }
                    
                    var chess=connection.Query<ChessTrainingRecord>("SELECT * FROM ChessTrainingRecords WHERE CoachId=@coachId",new{coachId}).ToList();
                    if(chess.Count>0)
                    {
                        row++;worksheet.Cell(row,1).Value="تداوم آموزش شطرنج";worksheet.Cell(row,1).Style.Font.Bold=true;row++;
                        worksheet.Cell(row,1).Value="سال";worksheet.Cell(row,2).Value="نوع";worksheet.Cell(row,3).Value="تاریخ";worksheet.Cell(row,4).Value="نمره";
                        worksheet.Row(row).Style.Font.Bold=true;row++;
                        foreach(var ch in chess)
                        {
                            worksheet.Cell(row,1).Value=ch.Year;worksheet.Cell(row,2).Value=ch.ChessType;worksheet.Cell(row,3).Value=GetShamsiDate(ch.PlayDate);worksheet.Cell(row,4).Value=ch.Score;row++;
                        }
                    }
                    
                    var dynamicData=connection.Query<dynamic>("SELECT cf.TabName,cf.SectionTitle,cf.Title,cfv.Value FROM CustomFields cf INNER JOIN CustomFieldValues cfv ON cf.Id=cfv.FieldId WHERE cfv.CoachId=@coachId ORDER BY cf.DisplayOrder",new{coachId}).ToList();
                    if(dynamicData.Count>0)
                    {
                        var tabGroups=dynamicData.GroupBy(x=>(string)x.TabName);
                        foreach(var tab in tabGroups)
                        {
                            row++;worksheet.Cell(row,1).Value=tab.Key;worksheet.Cell(row,1).Style.Font.Bold=true;worksheet.Cell(row,1).Style.Font.FontColor=XLColor.White;worksheet.Cell(row,1).Style.Fill.BackgroundColor=XLColor.Blue;row++;
                            var sectionGroups=tab.GroupBy(x=>(string)x.SectionTitle);
                            foreach(var section in sectionGroups)
                            {
                                worksheet.Cell(row,1).Value=section.Key;worksheet.Cell(row,1).Style.Font.Bold=true;row++;
                                foreach(var field in section)
                                {
                                    worksheet.Cell(row,1).Value=(string)field.Title;
                                    worksheet.Cell(row,2).Value=(string)field.Value;
                                    row++;
                                }
                            }
                        }
                    }
                    
                    var docs=connection.Query<CoachDocument>("SELECT Category,OriginalFileName FROM CoachDocuments WHERE CoachId=@coachId",new{coachId}).ToList();
                    if(docs.Count>0)
                    {
                        row++;worksheet.Cell(row,1).Value="مدارک و فایل‌ها";worksheet.Cell(row,1).Style.Font.Bold=true;row++;
                        worksheet.Cell(row,1).Value="نوع مدرک";worksheet.Cell(row,2).Value="نام فایل";
                        worksheet.Row(row).Style.Font.Bold=true;row++;
                        foreach(var d in docs)
                        {
                            worksheet.Cell(row,1).Value=GetPersianName(DocumentCategories.PersianNames,d.Category);
                            worksheet.Cell(row,2).Value=d.OriginalFileName;
                            row++;
                        }
                    }
                    worksheet.Columns().AdjustToContents();
                    workbook.SaveAs(Path.Combine(destinationFolder,$"{coach.NationalCode}.xlsx"));
                }
            }
        }
        
        public void ExportPdfBulk(List<long> coachIds,string filePath)
        {
            QuestPDF.Settings.License=LicenseType.Community;
            using(var connection=Database.Open())
            {
                Document.Create(container =>
                {
                    foreach(var coachId in coachIds)
                    {
                        var coach=connection.QueryFirstOrDefault<Coach>("SELECT * FROM Coaches WHERE Id=@coachId",new{coachId});
                        if(coach==null)continue;
                        var form=connection.QueryFirstOrDefault<CoachForm>("SELECT * FROM CoachForms WHERE CoachId=@coachId",new{coachId});
                        var courses=connection.Query<CoachingCourse>("SELECT * FROM CoachingCourses WHERE CoachId=@coachId",new{coachId}).ToList();
                        var banks=connection.Query<BankAccount>("SELECT * FROM BankAccounts WHERE CoachId=@coachId",new{coachId}).ToList();
                        var chess=connection.Query<ChessTrainingRecord>("SELECT * FROM ChessTrainingRecords WHERE CoachId=@coachId",new{coachId}).ToList();
                        var dynamicData=connection.Query<dynamic>("SELECT cf.TabName,cf.SectionTitle,cf.Title,cf.FieldType,cfv.Value FROM CustomFields cf INNER JOIN CustomFieldValues cfv ON cf.Id=cfv.FieldId WHERE cfv.CoachId=@coachId ORDER BY cf.DisplayOrder",new{coachId}).ToList();
                        var docCounts=connection.Query("SELECT Category,COUNT(*) as Count FROM CoachDocuments WHERE CoachId=@coachId GROUP BY Category",new{coachId}).ToList();
                        
                        var photoDoc=connection.QueryFirstOrDefault<CoachDocument>("SELECT * FROM CoachDocuments WHERE CoachId=@coachId AND Category=@cat ORDER BY Id DESC LIMIT 1",new{coachId,cat=DocumentCategories.PersonalPhoto});
                        byte[] photoBytes=null;
                        if(photoDoc!=null)
                        {
                            var imgPath=Path.Combine(AppPaths.Files,photoDoc.StoredFileName);
                            if(File.Exists(imgPath))photoBytes=File.ReadAllBytes(imgPath);
                        }
                        
                        container.Page(page =>
                        {
                            page.Size(PageSizes.A4);
                            page.Margin(1.5f,Unit.Centimetre);
                            page.PageColor(Colors.White);
                            page.DefaultTextStyle(x => x.FontFamily("Tahoma").FontSize(10).DirectionFromRightToLeft());
                            page.Header().ShowOnce().Element(c => ComposeHeader(c,coach,photoBytes));
                            page.Content().Element(c => ComposeContent(c,coach,form,courses,banks,chess,dynamicData,docCounts));
                            page.Footer().AlignCenter().Text(x =>
                            {
                                x.CurrentPageNumber();
                                x.Span(" / ");
                                x.TotalPages();
                            });
                        });
                    }
                }).GeneratePdf(filePath);
            }
        }
        public void ExportPdf(long coachId,string destinationFolder)
        {
            QuestPDF.Settings.License=LicenseType.Community;
            using(var connection=Database.Open())
            {
                var coach=connection.QueryFirstOrDefault<Coach>("SELECT * FROM Coaches WHERE Id=@coachId",new{coachId});
                if(coach==null)return;
                var filePath=Path.Combine(destinationFolder,$"{coach.NationalCode}.pdf");
                var form=connection.QueryFirstOrDefault<CoachForm>("SELECT * FROM CoachForms WHERE CoachId=@coachId",new{coachId});
                var courses=connection.Query<CoachingCourse>("SELECT * FROM CoachingCourses WHERE CoachId=@coachId",new{coachId}).ToList();
                var banks=connection.Query<BankAccount>("SELECT * FROM BankAccounts WHERE CoachId=@coachId",new{coachId}).ToList();
                var chess=connection.Query<ChessTrainingRecord>("SELECT * FROM ChessTrainingRecords WHERE CoachId=@coachId",new{coachId}).ToList();
                var dynamicData=connection.Query<dynamic>("SELECT cf.TabName,cf.SectionTitle,cf.Title,cf.FieldType,cfv.Value FROM CustomFields cf INNER JOIN CustomFieldValues cfv ON cf.Id=cfv.FieldId WHERE cfv.CoachId=@coachId ORDER BY cf.DisplayOrder",new{coachId}).ToList();
                var docCounts=connection.Query("SELECT Category,COUNT(*) as Count FROM CoachDocuments WHERE CoachId=@coachId GROUP BY Category",new{coachId}).ToList();
                
                var photoDoc=connection.QueryFirstOrDefault<CoachDocument>("SELECT * FROM CoachDocuments WHERE CoachId=@coachId AND Category=@cat ORDER BY Id DESC LIMIT 1",new{coachId,cat=DocumentCategories.PersonalPhoto});
                byte[] photoBytes=null;
                if(photoDoc!=null)
                {
                    var imgPath=Path.Combine(AppPaths.Files,photoDoc.StoredFileName);
                    if(File.Exists(imgPath))photoBytes=File.ReadAllBytes(imgPath);
                }
                Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4);
                        page.Margin(1.5f,Unit.Centimetre);
                        page.PageColor(Colors.White);
                        page.DefaultTextStyle(x => x.FontFamily("Tahoma").FontSize(10).DirectionFromRightToLeft());
                        page.Header().ShowOnce().Element(c => ComposeHeader(c,coach,photoBytes));
                        page.Content().Element(c => ComposeContent(c,coach,form,courses,banks,chess,dynamicData,docCounts));
                        page.Footer().AlignCenter().Text(x =>
                        {
                            x.CurrentPageNumber();
                            x.Span(" / ");
                            x.TotalPages();
                        });
                    });
                }).GeneratePdf(filePath);
            }
        }
        
        private void ComposeHeader(IContainer container,Coach coach,byte[] photoBytes)
        {
            container.PaddingBottom(10).Column(col =>
            {
                col.Item().Row(row =>
                {
                    row.RelativeItem().Column(column =>
                    {
                        column.Item().AlignRight().Text($"{coach.FirstName} {coach.LastName}").FontSize(26).Bold().FontColor(Colors.Blue.Darken3);
                        column.Item().AlignRight().PaddingTop(10).Text($"کد ملی: {coach.NationalCode}").FontSize(12).FontColor(Colors.Grey.Darken2);
                        column.Item().AlignRight().PaddingTop(5).Text($"نوع پرونده: {GetPersianName(FileTypes.PersianNames,coach.FileType)}").FontSize(12).FontColor(Colors.Grey.Darken2);
                    });
                    row.ConstantItem(20);
                    row.ConstantItem(90).Height(120).Border(1).BorderColor(Colors.Grey.Medium).Element(c =>
                    {
                        if(photoBytes!=null)
                        {
                            c.Image(photoBytes).FitUnproportionally();
                        }
                        else
                        {
                            c.Background(Colors.Grey.Lighten4).AlignCenter().AlignMiddle().Text("بدون عکس").FontSize(10).FontColor(Colors.Grey.Medium);
                        }
                    });
                });
                col.Item().PaddingTop(15).LineHorizontal(2).LineColor(Colors.Blue.Medium);
            });
        }
        
        private void ComposeContent(IContainer container,Coach coach,CoachForm form,List<CoachingCourse> courses,List<BankAccount> banks,List<ChessTrainingRecord> chess,List<dynamic> dynamicData,List<dynamic> docCounts)
        {
            container.PaddingTop(15).Column(column =>
            {
                column.Spacing(15);
                void AddSectionTitle(string title)
                {
                    column.Item().PaddingTop(15).Background(Colors.Blue.Medium).PaddingVertical(8).PaddingHorizontal(15).AlignRight().Text(title).FontColor(Colors.White).Bold().FontSize(13);
                }
                void AddGrid(List<string[]> data)
                {
                    column.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(1.5f);
                            columns.RelativeColumn(1);
                            columns.RelativeColumn(1.5f);
                            columns.RelativeColumn(1);
                        });
                        for(int i=0;i<data.Count;i+=2)
                        {
                            var row1=data[i];
                            if(i+1<data.Count)
                            {
                                var row2=data[i+1];
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten4).Padding(8).AlignRight().Text(row2[1]??"");
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten4).Background(Colors.Grey.Lighten5).Padding(8).AlignRight().Text(row2[0]).Bold();
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten4).Padding(8).AlignRight().Text(row1[1]??"");
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten4).Background(Colors.Grey.Lighten5).Padding(8).AlignRight().Text(row1[0]).Bold();
                            }
                            else
                            {
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten4).Padding(8).AlignRight().Text("");
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten4).Background(Colors.Grey.Lighten5).Padding(8).AlignRight().Text("");
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten4).Padding(8).AlignRight().Text(row1[1]??"");
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten4).Background(Colors.Grey.Lighten5).Padding(8).AlignRight().Text(row1[0]).Bold();
                            }
                        }
                    });
                }
                
                AddSectionTitle("مشخصات فردی");
                AddGrid(new List<string[]>
                {
                    new[]{"نام پدر",coach.FatherName},
                    new[]{"شماره شناسنامه",coach.BirthCertificateNumber},
                    new[]{"کد پرسنلی",coach.PersonnelCode},
                    new[]{"تاریخ تولد",GetShamsiDate(coach.BirthDate)},
                    new[]{"جنسیت",coach.Gender},
                    new[]{"وضعیت تاهل",coach.MaritalStatus},
                    new[]{"تعداد فرزندان",coach.ChildrenCount?.ToString()??""},
                    new[]{"رشته تحصیلی",coach.FieldOfStudy},
                    new[]{"تحصیلات",coach.Education},
                    new[]{"نوع عضویت",coach.MembershipType},
                    new[]{"تاریخ ورود",GetShamsiDate(coach.EntryDate)},
                    new[]{"آخرین مسئولیت",coach.LastPosition},
                    new[]{"نام ناحیه",coach.DistrictName},
                    new[]{"وضعیت سربازی",coach.MilitaryStatus},
                    new[]{"وضعیت جسمانی",coach.PhysicalStatus},
                    new[]{"وزن",coach.Weight?.ToString()},
                    new[]{"قد",coach.Height?.ToString()},
                    new[]{"گروه خونی",coach.BloodType},
                    new[]{"وضعیت ایثارگری",coach.SacrificeStatus},
                    new[]{"شغل",coach.Job},
                    new[]{"آدرس محل کار",coach.WorkAddress},
                    new[]{"آدرس منزل",coach.HomeAddress},
                    new[]{"شماره تماس ۱",coach.Phone1},
                    new[]{"شماره تماس ۲",coach.Phone2}
                });
                
                if(form!=null)
                {
                    AddSectionTitle("اطلاعات سازمانی");
                    AddGrid(new List<string[]>
                    {
                        new[]{"سطح مربی",form.CoachLevel?.ToString()},
                        new[]{"پایه مربی",form.CoachBase?.ToString()},
                        new[]{"شماره پرونده فیزیکی",form.PhysicalFileNumber?.ToString()},
                        new[]{"وضعیت همکاری",GetPersianName(CollaborationStatus.PersianNames,form.CollaborationStatus)}
                    });
                }
                
                if(courses.Count>0)
                {
                    AddSectionTitle("دوره‌های مربیگری");
                    column.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(1);
                            columns.RelativeColumn(1.5f);
                            columns.RelativeColumn(1.5f);
                            columns.RelativeColumn(1.5f);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(1.5f);
                        });
                        table.Header(header =>
                        {
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(8).AlignRight().Text("توضیحات").Bold();
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(8).AlignRight().Text("روز").Bold();
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(8).AlignRight().Text("پایان").Bold();
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(8).AlignRight().Text("شروع").Bold();
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(8).AlignRight().Text("محل برگزاری").Bold();
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(8).AlignRight().Text("نام دوره").Bold();
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(8).AlignRight().Text("نوع").Bold();
                        });
                        foreach(var c in courses)
                        {
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten4).Padding(8).AlignRight().Text(c.Description??"");
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten4).Padding(8).AlignRight().Text(c.DaysCount?.ToString()??"");
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten4).Padding(8).AlignRight().Text(GetShamsiDate(c.EndDate));
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten4).Padding(8).AlignRight().Text(GetShamsiDate(c.StartDate));
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten4).Padding(8).AlignRight().Text(c.Location??"");
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten4).Padding(8).AlignRight().Text(c.CourseName??"");
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten4).Padding(8).AlignRight().Text(GetPersianName(CourseTypes.PersianNames,c.CourseType));
                        }
                    });
                }
                
                if(banks.Count>0)
                {
                    AddSectionTitle("اطلاعات بانکی");
                    column.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(3);
                            columns.RelativeColumn(2);
                        });
                        table.Header(header =>
                        {
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(8).AlignRight().Text("شماره کارت").Bold();
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(8).AlignRight().Text("شماره شبا").Bold();
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(8).AlignRight().Text("شماره حساب").Bold();
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(8).AlignRight().Text("نام بانک").Bold();
                        });
                        foreach(var b in banks)
                        {
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten4).Padding(8).AlignRight().Text(FormatCardString(b.CardNumber));
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten4).Padding(8).AlignRight().Text(FormatIBANString(b.IBAN));
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten4).Padding(8).AlignRight().Text(b.AccountNumber??"");
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten4).Padding(8).AlignRight().Text(b.BankName??"");
                        }
                    });
                }
                
                if(chess.Count>0)
                {
                    AddSectionTitle("تداوم آموزش شطرنج");
                    column.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(1);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(1);
                            columns.RelativeColumn(3);
                        });
                        table.Header(header =>
                        {
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(8).AlignRight().Text("توضیحات").Bold();
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(8).AlignRight().Text("نمره").Bold();
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(8).AlignRight().Text("تاریخ بازی").Bold();
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(8).AlignRight().Text("نوع شطرنج").Bold();
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(8).AlignRight().Text("سال").Bold();
                        });
                        foreach(var ch in chess)
                        {
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten4).Padding(8).AlignRight().Text(ch.Description??"");
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten4).Padding(8).AlignRight().Text(ch.Score?.ToString()??"");
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten4).Padding(8).AlignRight().Text(GetShamsiDate(ch.PlayDate));
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten4).Padding(8).AlignRight().Text(ch.ChessType??"");
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten4).Padding(8).AlignRight().Text(ch.Year?.ToString()??"");
                        }
                    });
                }

                if(dynamicData.Count>0)
                {
                    var tabGroups=dynamicData.GroupBy(x=>(string)x.TabName);
                    foreach(var tab in tabGroups)
                    {
                        if(!string.IsNullOrWhiteSpace(tab.Key))
                        {
                            AddSectionTitle(tab.Key);
                        }
                        var sectionGroups=tab.GroupBy(x=>(string)x.SectionTitle);
                        foreach(var section in sectionGroups)
                        {
                            if(!string.IsNullOrWhiteSpace(section.Key))
                            {
                                AddSectionTitle(section.Key);
                            }
                            var dynamicPairs=new List<string[]>();
                            foreach(var field in section)
                            {
                                string val=(string)field.Value;
                                if((string)field.FieldType==CustomFieldTypes.Date)val=GetShamsiDate(val);
                                dynamicPairs.Add(new[]{(string)field.Title,val});
                            }
                            AddGrid(dynamicPairs);
                        }
                    }
                }
                
                if(docCounts.Count>0)
                {
                    AddSectionTitle("خلاصه مدارک (تعداد فایل‌ها)");
                    column.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                        });
                        table.Header(header =>
                        {
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(8).AlignRight().Text("تعداد").Bold();
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(8).AlignRight().Text("نوع مدرک").Bold();
                        });
                        foreach(var d in docCounts)
                        {
                            string cat=(string)d.Category;
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten4).Padding(8).AlignRight().Text(((long)d.Count).ToString());
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten4).Padding(8).AlignRight().Text(GetPersianName(DocumentCategories.PersianNames,cat));
                        }
                    });
                }
            });
        }
    }
}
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
    public class ExportPaymentService
    {
        public void ExportExcelByDate(string startDate,string endDate,string filePath)
        {
            using(var connection=Database.Open())
            {
                var data=connection.Query<dynamic>("SELECT c.FirstName,c.LastName,c.NationalCode,p.Subject,p.PaymentDate,p.StartTime,p.EndTime,p.Location,p.DaysCount,p.ClassesCount,p.PaidAmount,p.ReturnedAmount,p.PaidDate FROM Payments p INNER JOIN Coaches c ON c.Id=p.CoachId WHERE p.PaymentDate >= @start AND p.PaymentDate <= @end",new{start=startDate,end=endDate}).ToList();
                using(var workbook=new XLWorkbook())
                {
                    var worksheet=workbook.Worksheets.Add("پرداخت ها");
                    worksheet.RightToLeft=true;
                    string[] headers={"نام","نام خانوادگی","شماره ملی","موضوع","تاریخ","ساعت شروع","ساعت پایان","مکان","تعداد روز","تعداد کلاس","مبلغ پرداختی","مبلغ برگشتی","تاریخ پرداخت"};
                    for(int i=0;i<headers.Length;i++)worksheet.Cell(1,i+1).Value=headers[i];
                    worksheet.Row(1).Style.Font.Bold=true;
                    for(int i=0;i<data.Count;i++)
                    {
                        var p=data[i];
                        worksheet.Cell(i+2,1).Value=(string)p.FirstName;
                        worksheet.Cell(i+2,2).Value=(string)p.LastName;
                        worksheet.Cell(i+2,3).Value=(string)p.NationalCode;
                        worksheet.Cell(i+2,4).Value=(string)p.Subject;
                        worksheet.Cell(i+2,5).Value=(string)p.PaymentDate;
                        worksheet.Cell(i+2,6).Value=(string)p.StartTime;
                        worksheet.Cell(i+2,7).Value=(string)p.EndTime;
                        worksheet.Cell(i+2,8).Value=(string)p.Location;
                        worksheet.Cell(i+2,9).Value=(long?)p.DaysCount;
                        worksheet.Cell(i+2,10).Value=(long?)p.ClassesCount;
                        worksheet.Cell(i+2,11).Value=(long?)p.PaidAmount;
                        worksheet.Cell(i+2,12).Value=(long?)p.ReturnedAmount;
                        worksheet.Cell(i+2,13).Value=(string)p.PaidDate;
                    }
                    worksheet.Columns().AdjustToContents();
                    workbook.SaveAs(filePath);
                }
            }
        }
        public void ExportPdfByDate(string startDate,string endDate,string filePath)
        {
            QuestPDF.Settings.License=LicenseType.Community;
            string shamsiStart=startDate;
            string shamsiEnd=endDate;
            var pc=new PersianCalendar();
            if(DateTime.TryParse(startDate,out var sdt))shamsiStart=$"{pc.GetYear(sdt):0000}/{pc.GetMonth(sdt):00}/{pc.GetDayOfMonth(sdt):00}";
            if(DateTime.TryParse(endDate,out var edt))shamsiEnd=$"{pc.GetYear(edt):0000}/{pc.GetMonth(edt):00}/{pc.GetDayOfMonth(edt):00}";

            using(var connection=Database.Open())
            {
                var data=connection.Query<dynamic>("SELECT c.FirstName,c.LastName,c.NationalCode,p.Subject,p.PaymentDate,p.StartTime,p.EndTime,p.Location,p.PaidAmount,p.PaidDate FROM Payments p INNER JOIN Coaches c ON c.Id=p.CoachId WHERE p.PaymentDate >= @start AND p.PaymentDate <= @end",new{start=startDate,end=endDate}).ToList();
                Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4.Landscape());
                        page.Margin(1,Unit.Centimetre);
                        page.PageColor(Colors.White);
                        page.DefaultTextStyle(x => x.FontFamily("Tahoma").FontSize(10).DirectionFromRightToLeft());
                        page.Content().Column(column =>
                        {
                            column.Item().AlignCenter().Text($"گزارش پرداخت‌ها از {shamsiStart} تا {shamsiEnd}").FontSize(16).Bold();
                            column.Item().PaddingTop(20).Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn();
                                    columns.RelativeColumn();
                                    columns.RelativeColumn();
                                    columns.RelativeColumn();
                                    columns.RelativeColumn();
                                    columns.RelativeColumn(2);
                                    columns.RelativeColumn();
                                    columns.RelativeColumn();
                                    columns.RelativeColumn();
                                    columns.RelativeColumn();
                                    columns.ConstantColumn(40);
                                });
                                table.Header(header =>
                                {
                                    header.Cell().Background(Colors.Grey.Lighten3).Padding(5).AlignCenter().Text("تاریخ پرداخت").Bold();
                                    header.Cell().Background(Colors.Grey.Lighten3).Padding(5).AlignCenter().Text("مبلغ پرداختی").Bold();
                                    header.Cell().Background(Colors.Grey.Lighten3).Padding(5).AlignCenter().Text("مکان").Bold();
                                    header.Cell().Background(Colors.Grey.Lighten3).Padding(5).AlignCenter().Text("ساعت پایان").Bold();
                                    header.Cell().Background(Colors.Grey.Lighten3).Padding(5).AlignCenter().Text("ساعت شروع").Bold();
                                    header.Cell().Background(Colors.Grey.Lighten3).Padding(5).AlignCenter().Text("تاریخ").Bold();
                                    header.Cell().Background(Colors.Grey.Lighten3).Padding(5).AlignCenter().Text("موضوع").Bold();
                                    header.Cell().Background(Colors.Grey.Lighten3).Padding(5).AlignCenter().Text("شماره ملی").Bold();
                                    header.Cell().Background(Colors.Grey.Lighten3).Padding(5).AlignCenter().Text("نام خانوادگی").Bold();
                                    header.Cell().Background(Colors.Grey.Lighten3).Padding(5).AlignCenter().Text("نام").Bold();
                                    header.Cell().Background(Colors.Grey.Lighten3).Padding(5).AlignCenter().Text("ردیف").Bold();
                                });
                                int rowNum=1;
                                foreach(var p in data)
                                {
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten4).Padding(5).AlignCenter().Text((string)p.PaidDate??"");
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten4).Padding(5).AlignCenter().Text(((long?)p.PaidAmount)?.ToString()??"");
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten4).Padding(5).AlignCenter().Text((string)p.Location??"");
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten4).Padding(5).AlignCenter().Text((string)p.EndTime??"");
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten4).Padding(5).AlignCenter().Text((string)p.StartTime??"");
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten4).Padding(5).AlignCenter().Text((string)p.PaymentDate??"");
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten4).Padding(5).AlignCenter().Text((string)p.Subject??"");
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten4).Padding(5).AlignCenter().Text((string)p.NationalCode??"");
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten4).Padding(5).AlignCenter().Text((string)p.LastName??"");
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten4).Padding(5).AlignCenter().Text((string)p.FirstName??"");
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten4).Padding(5).AlignCenter().Text(rowNum.ToString());
                                    rowNum++;
                                }
                            });
                        });
                    });
                }).GeneratePdf(filePath);
            }
        }
    }
}
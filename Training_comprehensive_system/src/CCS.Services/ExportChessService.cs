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
    public class ExportChessService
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
        public void ExportExcelByDate(string startDate,string endDate,string filePath)
        {
            using(var connection=Database.Open())
            {
                var data=connection.Query<dynamic>("SELECT c.FirstName,c.LastName,c.NationalCode,ctr.Year,ctr.ChessType,ctr.PlayDate,ctr.Score,ctr.Description FROM ChessTrainingRecords ctr INNER JOIN Coaches c ON c.Id=ctr.CoachId WHERE (ctr.PlayDate >= @start AND ctr.PlayDate <= @end) OR ctr.PlayDate IS NULL OR ctr.PlayDate = ''",new{start=startDate,end=endDate}).ToList();
                using(var workbook=new XLWorkbook())
                {
                    var worksheet=workbook.Worksheets.Add("شطرنج");
                    worksheet.RightToLeft=true;
                    string[] headers={"نام","نام خانوادگی","شماره ملی","سال","نوع شطرنج","تاریخ بازی","نمره","توضیحات"};
                    for(int i=0;i<headers.Length;i++)worksheet.Cell(1,i+1).Value=headers[i];
                    worksheet.Row(1).Style.Font.Bold=true;
                    for(int i=0;i<data.Count;i++)
                    {
                        var c=data[i];
                        worksheet.Cell(i+2,1).Value=(string)c.FirstName;
                        worksheet.Cell(i+2,2).Value=(string)c.LastName;
                        worksheet.Cell(i+2,3).Value=(string)c.NationalCode;
                        worksheet.Cell(i+2,4).Value=(long?)c.Year;
                        worksheet.Cell(i+2,5).Value=(string)c.ChessType;
                        worksheet.Cell(i+2,6).Value=GetShamsiDate((string)c.PlayDate);
                        worksheet.Cell(i+2,7).Value=(double?)c.Score;
                        worksheet.Cell(i+2,8).Value=(string)c.Description;
                    }
                    worksheet.Columns().AdjustToContents();
                    workbook.SaveAs(filePath);
                }
            }
        }
        public void ExportPdfByDate(string startDate,string endDate,string filePath)
        {
            QuestPDF.Settings.License=LicenseType.Community;
            string shamsiStart=GetShamsiDate(startDate);
            string shamsiEnd=GetShamsiDate(endDate);
            using(var connection=Database.Open())
            {
                var data=connection.Query<dynamic>("SELECT c.FirstName,c.LastName,c.NationalCode,ctr.Year,ctr.ChessType,ctr.PlayDate,ctr.Score,ctr.Description FROM ChessTrainingRecords ctr INNER JOIN Coaches c ON c.Id=ctr.CoachId WHERE (ctr.PlayDate >= @start AND ctr.PlayDate <= @end) OR ctr.PlayDate IS NULL OR ctr.PlayDate = ''",new{start=startDate,end=endDate}).ToList();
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
                            column.Item().AlignCenter().Text($"گزارش شطرنج از {shamsiStart} تا {shamsiEnd}").FontSize(16).Bold();
                            column.Item().PaddingTop(20).Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn(2);
                                    columns.ConstantColumn(50);
                                    columns.RelativeColumn();
                                    columns.RelativeColumn();
                                    columns.ConstantColumn(60);
                                    columns.RelativeColumn();
                                    columns.RelativeColumn();
                                    columns.RelativeColumn();
                                    columns.ConstantColumn(40);
                                });
                                table.Header(header =>
                                {
                                    header.Cell().Background(Colors.Grey.Lighten3).Padding(5).AlignCenter().Text("توضیحات").Bold();
                                    header.Cell().Background(Colors.Grey.Lighten3).Padding(5).AlignCenter().Text("نمره").Bold();
                                    header.Cell().Background(Colors.Grey.Lighten3).Padding(5).AlignCenter().Text("تاریخ بازی").Bold();
                                    header.Cell().Background(Colors.Grey.Lighten3).Padding(5).AlignCenter().Text("نوع شطرنج").Bold();
                                    header.Cell().Background(Colors.Grey.Lighten3).Padding(5).AlignCenter().Text("سال").Bold();
                                    header.Cell().Background(Colors.Grey.Lighten3).Padding(5).AlignCenter().Text("شماره ملی").Bold();
                                    header.Cell().Background(Colors.Grey.Lighten3).Padding(5).AlignCenter().Text("نام خانوادگی").Bold();
                                    header.Cell().Background(Colors.Grey.Lighten3).Padding(5).AlignCenter().Text("نام").Bold();
                                    header.Cell().Background(Colors.Grey.Lighten3).Padding(5).AlignCenter().Text("ردیف").Bold();
                                });
                                int rowNum=1;
                                foreach(var c in data)
                                {
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten4).Padding(5).AlignCenter().Text((string)c.Description??"");
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten4).Padding(5).AlignCenter().Text(((double?)c.Score)?.ToString()??"");
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten4).Padding(5).AlignCenter().Text(GetShamsiDate((string)c.PlayDate));
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten4).Padding(5).AlignCenter().Text((string)c.ChessType??"");
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten4).Padding(5).AlignCenter().Text(((long?)c.Year)?.ToString()??"");
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten4).Padding(5).AlignCenter().Text((string)c.NationalCode??"");
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten4).Padding(5).AlignCenter().Text((string)c.LastName??"");
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten4).Padding(5).AlignCenter().Text((string)c.FirstName??"");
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
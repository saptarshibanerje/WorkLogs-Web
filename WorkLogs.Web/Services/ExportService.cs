using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OfficeOpenXml;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Newtonsoft.Json;

namespace WorkLogs.Web.Services
{
    public interface IExportService
    {
        Task<byte[]> ExportToExcelAsync<T>(IEnumerable<T> data, string sheetName = "Sheet1");
        Task<byte[]> ExportToPdfAsync(string title, string content);
        Task<byte[]> ExportToCsvAsync<T>(IEnumerable<T> data);
        Task<string> ExportToJsonAsync<T>(IEnumerable<T> data);
        Task<string> ExportToMarkdownAsync(string title, string content);
    }

    public class ExportService : IExportService
    {
        public async Task<byte[]> ExportToExcelAsync<T>(IEnumerable<T> data, string sheetName = "Sheet1")
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            
            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add(sheetName);
            
            // Load data
            worksheet.Cells["A1"].LoadFromCollection(data, true);
            
            // Auto-fit columns
            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
            
            // Style header
            using var headerCells = worksheet.Cells[1, 1, 1, worksheet.Dimension.Columns];
            headerCells.Style.Font.Bold = true;
            headerCells.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
            headerCells.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
            
            return await Task.FromResult(package.GetAsByteArray());
        }

        public async Task<byte[]> ExportToPdfAsync(string title, string content)
        {
            using var memoryStream = new MemoryStream();
            var document = new Document(PageSize.A4, 50, 50, 25, 25);
            var writer = PdfWriter.GetInstance(document, memoryStream);
            
            document.Open();
            
            // Title
            var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18);
            var titleParagraph = new Paragraph(title, titleFont);
            titleParagraph.Alignment = Element.ALIGN_CENTER;
            document.Add(titleParagraph);
            document.Add(new Paragraph("\n"));
            
            // Content
            var contentFont = FontFactory.GetFont(FontFactory.HELVETICA, 12);
            var contentParagraph = new Paragraph(content, contentFont);
            document.Add(contentParagraph);
            
            document.Close();
            writer.Close();
            
            return await Task.FromResult(memoryStream.ToArray());
        }

        public async Task<byte[]> ExportToCsvAsync<T>(IEnumerable<T> data)
        {
            var csv = new StringBuilder();
            var properties = typeof(T).GetProperties();
            
            // Header
            csv.AppendLine(string.Join(",", properties.Select(p => p.Name)));
            
            // Data
            foreach (var item in data)
            {
                var values = properties.Select(p => 
                {
                    var value = p.GetValue(item)?.ToString() ?? "";
                    return value.Contains(",") ? $"\"{value}\"" : value;
                });
                csv.AppendLine(string.Join(",", values));
            }
            
            return await Task.FromResult(Encoding.UTF8.GetBytes(csv.ToString()));
        }

        public async Task<string> ExportToJsonAsync<T>(IEnumerable<T> data)
        {
            return await Task.FromResult(JsonConvert.SerializeObject(data, Formatting.Indented));
        }

        public async Task<string> ExportToMarkdownAsync(string title, string content)
        {
            var markdown = new StringBuilder();
            markdown.AppendLine($"# {title}");
            markdown.AppendLine();
            markdown.AppendLine(content);
            
            return await Task.FromResult(markdown.ToString());
        }
    }
}

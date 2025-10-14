using ClosedXML.Excel;
using CsvHelper;
using Employee_Management_System_Core.DTO.EmployeeDTO;
using Employee_Management_System_Core.ServiceContract;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Globalization;
using System.IO;
using System.Text;

namespace Employee_Management_System_Core.Service
{
    public class EmployeeExportService : IEmployeeExportService
    {
        public async Task<byte[]> ExportEmployeesToPdfAsync(IEnumerable<EmployeeResponse> employees)
        {
            using var stream = new MemoryStream();
            var document = new iTextSharp.text.Document(PageSize.A4.Rotate(), 10, 10, 10, 10);
            PdfWriter.GetInstance(document, stream);
            document.Open();

            var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16);
            var headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10);
            var cellFont = FontFactory.GetFont(FontFactory.HELVETICA, 9);

            document.Add(new Paragraph("Employees Report", titleFont));
            document.Add(new Paragraph($"Generated on: {DateTime.Now}", cellFont));
            document.Add(new Paragraph("\n"));

            var table = new PdfPTable(10) { WidthPercentage = 100 };
            table.SetWidths(new float[] { 10, 10, 10, 15, 8, 10, 10, 10, 10, 12 });

            string[] headers =
            {
                "Full Name", "Job Name", "File Number", "Address", "Salary",
                "Telephone", "Branch", "Department", "Town", "General Department"
            };

            foreach (var header in headers)
            {
                var cell = new PdfPCell(new Phrase(header, headerFont))
                {
                    BackgroundColor = BaseColor.LIGHT_GRAY,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                table.AddCell(cell);
            }

            foreach (var emp in employees)
            {
                table.AddCell(new Phrase(emp.FullName ?? "-", cellFont));
                table.AddCell(new Phrase(emp.JobName ?? "-", cellFont));
                table.AddCell(new Phrase(emp.FileNumber ?? "-", cellFont));
                table.AddCell(new Phrase(emp.Address ?? "-", cellFont));
                table.AddCell(new Phrase(emp.Salary?.ToString("C2") ?? "-", cellFont));
                table.AddCell(new Phrase(emp.Telephone ?? "-", cellFont));
                table.AddCell(new Phrase(emp.BranchName ?? "-", cellFont));
                table.AddCell(new Phrase(emp.DepartmentName ?? "-", cellFont));
                table.AddCell(new Phrase(emp.TownName ?? "-", cellFont));
                table.AddCell(new Phrase(emp.GeneralDepartmentName ?? "-", cellFont));
            }

            document.Add(table);
            document.Close();
            return await Task.FromResult(stream.ToArray());
        }

        public async Task<byte[]> ExportEmployeesToExcelAsync(IEnumerable<EmployeeResponse> employees)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Employees");

            var headers = new[]
            {
                "Full Name", "Job Name", "File Number", "Address", "Salary",
                "Telephone", "Branch", "Department", "Town", "General Department"
            };

            for (int i = 0; i < headers.Length; i++)
            {
                var cell = worksheet.Cell(1, i + 1);
                cell.Value = headers[i];
                cell.Style.Font.Bold = true;
                cell.Style.Fill.BackgroundColor = XLColor.LightGray;
                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            }

            int row = 2;
            foreach (var emp in employees)
            {
                worksheet.Cell(row, 1).Value = emp.FullName ?? "-";
                worksheet.Cell(row, 2).Value = emp.JobName ?? "-";
                worksheet.Cell(row, 3).Value = emp.FileNumber ?? "-";
                worksheet.Cell(row, 4).Value = emp.Address ?? "-";
                worksheet.Cell(row, 5).Value = emp.Salary ?? 0;
                worksheet.Cell(row, 6).Value = emp.Telephone ?? "-";
                worksheet.Cell(row, 7).Value = emp.BranchName ?? "-";
                worksheet.Cell(row, 8).Value = emp.DepartmentName ?? "-";
                worksheet.Cell(row, 9).Value = emp.TownName ?? "-";
                worksheet.Cell(row, 10).Value = emp.GeneralDepartmentName ?? "-";
                row++;
            }

            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return await Task.FromResult(stream.ToArray());
        }

        public async Task<byte[]> ExportEmployeesToCsvAsync(IEnumerable<EmployeeResponse> employees)
        {
            using var stream = new MemoryStream();
            using var writer = new StreamWriter(stream, Encoding.UTF8, leaveOpen: true);
            using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);

            csv.WriteRecords(employees);
            await writer.FlushAsync();
            stream.Position = 0;
            return stream.ToArray();
        }
    }
}

using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using SaksitTest.Server.Enum;
using SaksitTest.Server.Models;
using SaksitTest.Server.Services;
using System.Data;

namespace SaksitTest.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExcelController : ControllerBase
    {

        [HttpPost("excel-analysis")]
        public IActionResult ReadExcel([FromBody] ExcelReadRequest request)
        {
            var fileName = request.FileName;
            var sheetName = request.SheetName;

            // กำหนด path ไปยังโฟลเดอร์ Excel ในโปรเจกต์
            var excelFolder = Path.Combine(Directory.GetCurrentDirectory(), "METADATA", "excel");
            var filePath = Path.Combine(excelFolder, fileName);
            if (!System.IO.File.Exists(filePath))
                return NotFound($"File '{fileName}' not found.");

            using var stream = System.IO.File.OpenRead(filePath);
            using var workbook = new XLWorkbook(stream);
            if (!workbook.Worksheets.TryGetWorksheet(sheetName, out var worksheet))
                return BadRequest($"Sheet '{sheetName}' not found.");

            // แปลงข้อมูลเป็น List<Dictionary<string, object>>
            var rows = new List<Dictionary<string, object>>();
            List<string> headers = null;
            foreach (var row in worksheet.RowsUsed())
            {
                if (headers == null)
                {
                    headers = row.Cells().Select(c => c.Value.ToString()).ToList();
                }
                else
                {
                    var dict = new Dictionary<string, object>();
                    var cells = row.Cells(1, headers.Count).ToList();
                    for (int i = 0; i < headers.Count; i++)
                    {
                        dict[headers[i]] = i < cells.Count ? cells[i].Value : string.Empty;
                    }
                    rows.Add(dict);
                }
            }
            List<WorkHeader> workHeader = new();
            foreach (var kvp in rows[0])
            {
                var excelValue = (XLCellValue)kvp.Value;

                workHeader.Add(new WorkHeader
                {
                    Name = kvp.Key,
                    Type = convertExcelType(excelValue.Type),
                    ColumnName = Helpers.ToLower(kvp.Key),
                    IsBlank = excelValue.IsBlank ? "true" : "false",
                    IsBoolean = excelValue.IsBoolean ? "true" : "false",
                    IsNumber = excelValue.IsNumber ? "true" : "false",
                    IsText = excelValue.IsText ? "true" : "false",
                    IsError = excelValue.IsError ? "true" : "false",
                    IsDateTime = excelValue.IsDateTime ? "true" : "false",
                    IsTimeSpan = excelValue.IsTimeSpan ? "true" : "false",
                    IsUnifiedNumber = excelValue.IsUnifiedNumber ? "true" : "false"

                });

            }
            string worlkName = $"{Helpers.RemoveExtension(fileName)}_{sheetName}";
            Work work = new Work
            {
                Name = worlkName,
                TableName = Helpers.ToLower(worlkName),
                WorkHeaders = workHeader
            };

            Helpers.CreateFile(work, "METADATA/work", Path.GetFileNameWithoutExtension(fileName) + "_work.json");

            return Ok(work);
        }

        public WorkHeaderType convertExcelType(XLDataType xlDataType)
        {
            switch (xlDataType)
            {
                case XLDataType.Number:
                    return WorkHeaderType.Number;
                case XLDataType.Text:
                    return WorkHeaderType.Text;
                case XLDataType.DateTime:
                    return WorkHeaderType.DateTime;
                case XLDataType.Boolean:
                    return WorkHeaderType.Boolean;
                case XLDataType.TimeSpan:
                    return WorkHeaderType.TimeSpan;
                case XLDataType.Error:
                    return WorkHeaderType.Error;
                case XLDataType.Blank:
                    return WorkHeaderType.Blank;
                default:
                    throw new ArgumentOutOfRangeException(nameof(xlDataType), xlDataType, null);
            }
        }
    }
}

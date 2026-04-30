using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using OfficeOpenXml;

[ApiController]
[Route("api/[controller]")]
public class ExcelImportController : ControllerBase
{
    [HttpPost("import")]
    public async Task<IActionResult> ImportExcel([FromForm] IFormFile file)
    {
        // Load config from FAASTTest_work.json
        var configPath = Path.Combine(Directory.GetCurrentDirectory(), "METADATA", "work", "FAASTTest_work.json");
        var configJson = await System.IO.File.ReadAllTextAsync(configPath);
        var config = JObject.Parse(configJson);

        // Read Excel file
        using var stream = new MemoryStream();
        await file.CopyToAsync(stream);
        using var package = new ExcelPackage(stream);
        var worksheet = package.Workbook.Worksheets[0];

        var data = new List<Dictionary<string, object>>();
        var colCount = worksheet.Dimension.End.Column;
        var rowCount = worksheet.Dimension.End.Row;

        // Assume first row is header
        var headers = new List<string>();
        for (int col = 1; col <= colCount; col++)
            headers.Add(worksheet.Cells[1, col].Text);

        for (int row = 2; row <= rowCount; row++)
        {
            var rowData = new Dictionary<string, object>();
            for (int col = 1; col <= colCount; col++)
                rowData[headers[col - 1]] = worksheet.Cells[row, col].Text;
            data.Add(rowData);
        }

        // Use config as needed (example: mapping, validation, etc.)
        // ... your logic here ...

        return Ok(new { config, data });
    }
}
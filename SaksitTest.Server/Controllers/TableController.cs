using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SaksitTest.Server.Models;
using System.Text.Json;

namespace SaksitTest.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TableController : ControllerBase
    {
        private readonly ProjectDbContext _dbContext;

        public TableController(ProjectDbContext dbContext)
        {
            _dbContext = dbContext;
        }


        [HttpPost("create")]
        public IActionResult CreateTable([FromBody] TableRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.FileName))
                return BadRequest("FileName is required.");

            var workFolder = Path.Combine(Directory.GetCurrentDirectory(), "METADATA", "work");
            var filePath = Path.Combine(workFolder, request.FileName);

            if (!System.IO.File.Exists(filePath))
                return NotFound($"File '{request.FileName}' not found.");

            var json = System.IO.File.ReadAllText(filePath);
            var work = JsonSerializer.Deserialize<Work>(json);
            List<WorkHeader> columns = work.WorkHeaders;

            if (columns == null || columns.Count == 0)
                return BadRequest("No columns found in file.");

            // สร้าง SQL CREATE TABLE statement จาก columns
            var tableName = Path.GetFileNameWithoutExtension(request.FileName).Replace("_work", "");
            var sql = $"CREATE TABLE {tableName} (";
            foreach (var col in columns)
            {
                var name = col.ColumnName;
                var type = col.Type.ToString();
                // Map type string เป็น SQL type (ตัวอย่าง)
                var sqlType = type switch
                {
                    "Number" => "float",
                    "Text" => " character varying(255)[]",
                    "DateTime" => "timestamp",
                    "Boolean" => "bit",
                    "TimeSpan" => "time",
                    _ => "nvarchar(max)"
                };
                sql += $"    {name} {sqlType},";
            }
            sql = sql.TrimEnd(',', ' ') + ");";
            _dbContext.Database.ExecuteSqlRaw(sql);
            return Ok(new { TableName = tableName, Sql = sql });
        }
    }

    public class TableRequest
    {
        public string FileName { get; set; }
    }
}
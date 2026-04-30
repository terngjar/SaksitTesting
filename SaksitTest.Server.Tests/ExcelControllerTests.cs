using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Xunit;
using Microsoft.AspNetCore.Mvc.Testing;
using SaksitTest.Server.Models;

namespace SaksitTest.Server.Tests
{
    public class ExcelControllerTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public ExcelControllerTests(WebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Theory]
        [InlineData("FAASTTest.xlsx", "Sheet1")]
        [InlineData("New Microsoft Excel Worksheet.xlsx", "Sheet1")]
        public async Task ReadExcel_ReturnsJsonFile(string fileName, string sheetName)
        {
            var request = new ExcelReadRequest { FileName = fileName, SheetName = sheetName };
            var response = await _client.PostAsJsonAsync("/api/excel/read", request);
            response.EnsureSuccessStatusCode();
            Assert.Equal("application/json", response.Content.Headers.ContentType.MediaType);
            var content = await response.Content.ReadAsStringAsync();
            Assert.False(string.IsNullOrWhiteSpace(content));
            // Optionally: Validate JSON structure or content here
        }
    }
}

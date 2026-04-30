using SaksitTest.Server.Enum;

namespace SaksitTest.Server.Models
{
    public class WorkHeader
    {
        public string Name { get; set; }
        public WorkHeaderType Type { get; set; }
        public string ColumnName { get; set; }
        public string IsBlank { get; set; }
        public string IsBoolean { get; set; }
        public string IsNumber { get; set; }
        public string IsText { get; set; }
        public string IsError { get; set; }
        public string IsDateTime { get; set; }
        public string IsTimeSpan { get; set; }
        public string IsUnifiedNumber { get; set; }
        public string MappingType { get; set; }
    }




}

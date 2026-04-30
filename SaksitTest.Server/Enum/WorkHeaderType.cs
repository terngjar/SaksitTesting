namespace SaksitTest.Server.Enum
{
    public enum WorkHeaderType
    {
        Number,     // ตัวเลข (int, double ฯลฯ)
        Text,       // ข้อความ (string)
        DateTime,   // วันที่/เวลา
        Boolean,    // TRUE/FALSE
        TimeSpan,   // ช่วงเวลา
        Error,      // เซลล์ผิดพลาด (เช่น #DIV/0!)
        Blank       // ค่าว่าง
    }
}

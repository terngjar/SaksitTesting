namespace SaksitTest.Server.Models
{

    public class WorkMapping
    {

        public string Name { get; set; }
        public Work Work { get; set; }
        public List<WorkHeader> mapping { get; set; }

    }
}

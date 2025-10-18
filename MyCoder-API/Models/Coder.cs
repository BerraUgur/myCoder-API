namespace MyCoder_API.Models
{
    public class coder
    {
        public Guid id { get; set; }
        public string name { get; set; }
        public string surname { get; set; }
        public string explanation { get; set; }
        public string photo { get; set; }
        public string mail { get; set; }
        public string phone { get; set; }
        public string languages { get; set; }
        public List<coderComments> comments { get; set; }
    }
    public class coderComments
    {
        public Guid coderId { get; set; }
        public Guid id { get; set; }
        public string name { get; set; }
        public string surname { get; set; }
        public string mail { get; set; }
        public string phone { get; set; }
        public string comment { get; set; }
    }
}

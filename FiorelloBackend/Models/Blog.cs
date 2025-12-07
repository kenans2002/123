namespace FiorelloBackend.Models
{
    public class Blog: BaseEntity
    {
        public string  Tirtle { get; set; }
        public string Description { get; set; }
        public DateTime Date { get; set; }
        public ICollection<BlogImage> Images { get; set; }
    }
}

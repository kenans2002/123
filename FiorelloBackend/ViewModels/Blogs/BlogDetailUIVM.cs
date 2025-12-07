namespace FiorelloBackend.ViewModels.Blogs
{
    public class BlogDetailUIVM
    {
        public string Tirtle { get; set; }
        public string Description { get; set; }
        public DateTime Date { get; set; }
        public List<BlogImageUIVM> Image {  get; set; }
    }
}

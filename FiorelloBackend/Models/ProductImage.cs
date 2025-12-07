namespace FiorelloBackend.Models
{
    public class ProductImage:BaseEntity
    {
        public bool IsMain { get; set; }
        public string Img { get; set; }
        public int ProductId { get; set; }
        public Product Product { get; set; }
    }
}

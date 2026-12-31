namespace MyWebApp.Dto
{
    public class ProductDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public string ProductDescription { get; set; } = null!;
        public double ProductPrice { get; set; } = 0.00;
        public string ProductVariation { get; set; } = null!;
    }
}

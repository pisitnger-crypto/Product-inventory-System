public class Product
{
    public int ProductID { get; set; }
    public string ProductName { get; set; } = "";
    public string Category { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public string Supplier { get; set; } = "";
    public string Status { get; set; } = "";
}
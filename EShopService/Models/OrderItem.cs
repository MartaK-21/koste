namespace EShopService.Models
{
    public class OrderItem : BaseModel
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
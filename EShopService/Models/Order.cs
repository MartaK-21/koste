namespace EShopService.Models
{
    public class Order : BaseModel
    {
        public DateTime OrderDate { get; set; }
        public decimal TotalPrice { get; set; }
        public string Status { get; set; }
    }
}
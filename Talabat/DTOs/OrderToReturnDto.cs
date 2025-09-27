using Talabat.core.Entities.Order_Aggregate;

namespace Talabat.DTOs
{
    public class OrderToReturnDto
    {
        public string BuyerEmail { get; set; }
        public DateTimeOffset OrderDate { get; set; } 
        public string Status { get; set; } 
        public Address ShippingAdress { get; set; }
        public string DeliveryMethod { get; set; }
        public decimal DeliveryMethodCost { get; set; }
        public ICollection<OrderItemDto> Items { get; set; } 
        public decimal Subtotal { get; set; }

        public decimal Total { get; set; }

        public string PaymentItentId { get; set; } = string.Empty;
    }
}

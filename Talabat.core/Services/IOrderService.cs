using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.core.Entities.Order_Aggregate;

namespace Talabat.core.Services
{
    public interface IOrderService
    {
        Task<Order?> CreateOrderAsync (string BuyerEmail , string BasketId , int DeliveryMetodId , Address ShippingAddress);
        Task<IReadOnlyList<Order>> GetOrdersForSpecificUserAsync(string BuyerEmail);
        Task<Order> GetOrderByIdForSpecificUser(string BuyerEmail , int OrderId);
    }
}

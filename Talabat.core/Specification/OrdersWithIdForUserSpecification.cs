using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.core.Entities.Order_Aggregate;

namespace Talabat.core.Specification
{
    public class OrdersWithIdForUserSpecification : BaseSpecification<Order>
    {
        public OrdersWithIdForUserSpecification(string email , int orderId) :base (o => o.BuyerEmail == email && o.Id == orderId)
        {
            Includes.Add(o => o.DeliveryMethod);
            Includes.Add(o => o.Items);
        }
        
            
        
    }
}

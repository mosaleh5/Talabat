using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.core.Entities.Order_Aggregate;

namespace Talabat.core.Specification
{
    public class OrdersWithItemsByEmailSpecification : BaseSpecification<Order>
    {
        public OrdersWithItemsByEmailSpecification(string Email)
            : base(o => o.BuyerEmail == Email)
        {
            Includes.Add(o => o.Items);
            Includes.Add(o => o.DeliveryMethod);
            AddOrderByDescending(o => o.OrderDate);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.core.Entities.Order_Aggregate;

namespace Talabat.core.Specification.Order_Spec
{
    public class OrderWithPaymentIntentIdSpec:BaseSpecification<Order>
    {
        public OrderWithPaymentIntentIdSpec(string PaymentIntentId) : base(O=>O.PaymentIntentId == PaymentIntentId)
        {
          
        }
    }
}

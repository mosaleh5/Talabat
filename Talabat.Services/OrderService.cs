using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.core.Entities;
using Talabat.core.Entities.Order_Aggregate;
using Talabat.core.Repository;
using Talabat.core.Services;
using Talabat.core.Specification;
using Talabat.core.Specification.Order_Spec;
using Talabat.Repository.Data;

namespace Talabat.Services
{
    public class OrderService : IOrderService
    {
        
        IBasketRepository _basket;
       
private readonly IUnitOfWork _unitOfWork;
        private readonly IPaymentService _paymentService;

        public OrderService( IBasketRepository basket ,
           IUnitOfWork unitOfWork , IPaymentService paymentService)
        {
            _basket = basket;
            _unitOfWork = unitOfWork;
            _paymentService = paymentService;
        }
        public async Task<Order?> CreateOrderAsync(string BuyerEmail, string BasketId, int DeliveryMethodId, Address ShippingAddress)
        {
            var Basket = await _basket.GetBasketAsync(BasketId);
            var OrderItems = new List<OrderItem>();
            if (Basket?.Items.Count > 0) {
                foreach (var item in Basket.Items)
                {
                    var Product = await _unitOfWork.Repository<Product>().GetByIdAsync(item.Id);
                    var ProductItem = new ProductItemOrdered(Product.Id , Product.Name , Product.PictureUrl);
                    var OrderItem = new OrderItem(ProductItem, Product.Price, item.Quantity);
                    OrderItems.Add(OrderItem);
                }
            }

            var SubTotal  = OrderItems.Sum(item =>  item.Price * item.Quantity);
            var DeliveryMethod = await _unitOfWork.Repository<DeliveryMethod>().GetByIdAsync(DeliveryMethodId);


            var Spec = new OrderWithPaymentIntentIdSpec(Basket.PaymentIntentId);
            var ExOrder = await _unitOfWork.Repository<Order>().GetEntityWithSpecAsync(Spec);
            if (ExOrder is not null)
            {
                _unitOfWork.Repository<Order>().Delete(ExOrder);
               await _paymentService.CreateOrUpdatePaymentIntent(BasketId);
            
            
            }



            var order = new Order(BuyerEmail , ShippingAddress, DeliveryMethod, OrderItems , SubTotal , Basket.PaymentIntentId);

            await _unitOfWork.Repository<Order>().AddAsync(order);

           var Result = await _unitOfWork.CompleteAsync();
            if (Result <= 0) { return null ; }
            return order;
        }

        public Task<Order> GetOrderByIdForSpecificUser(string BuyerEmail, int OrderId)
        {
           return _unitOfWork.Repository<Order>().GetEntityWithSpecAsync(new OrdersWithIdForUserSpecification(BuyerEmail, OrderId));
        }

        public async Task<IReadOnlyList<Order>> GetOrdersForSpecificUserAsync(string BuyerEmail)
        {
          return await _unitOfWork.Repository<Order>().GetAllWithSpecAsync(new OrdersWithItemsByEmailSpecification(BuyerEmail));
        }
       
    }
}

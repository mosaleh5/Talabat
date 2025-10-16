using Microsoft.Extensions.Configuration;
using Stripe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.core.Entities;
using Talabat.core.Entities.Order_Aggregate;
using Talabat.core.Repository;
using Talabat.core.Services;
using Talabat.core.Specification.Order_Spec;
using Product = Talabat.core.Entities.Product;

namespace Talabat.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IConfiguration _configuration;
        private readonly IBasketRepository _basketRepository;
        private readonly IUnitOfWork _unitOfWork;

        public PaymentService(IConfiguration configuration, IBasketRepository basketRepository, IUnitOfWork unitOfWork)
        {
            this._configuration = configuration;
            _basketRepository = basketRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task<CustomerBasket> CreateOrUpdatePaymentIntent(string BasketId)
        {
            StripeConfiguration.ApiKey = _configuration["StripeSetting:SecretKey"];

            var Basket = await _basketRepository.GetBasketAsync(BasketId);
            if (Basket  is null) return null;

            //Amount = Subtotal +DM.cost
            var Shippingprice = 0M;
            if (Basket.DeliveryMethodId.HasValue)
            {
                var DeliveryMethod = await _unitOfWork.Repository<DeliveryMethod>().GetByIdAsync(Basket.DeliveryMethodId.Value);
                var ShippingPrice = DeliveryMethod.Cost; 
            }


            if (Basket.Items.Count > 0) {
                foreach (var item in Basket.Items) { 
                    var product = await _unitOfWork.Repository<Product>().GetByIdAsync(item.Id);
                    if (item.Price != product.Price)
                     item.Price = product.Price;
                
                }
            }
            var Subtotal = Basket.Items.Sum(item=> item.Price* item.Quantity);

            var Service = new PaymentIntentService();
            PaymentIntent paymentIntent;
            if(string.IsNullOrEmpty(Basket.PaymentIntentId))//create
            {
                var option = new PaymentIntentCreateOptions()
                {
                    Amount = 100 * (long)(Subtotal + Shippingprice),
                    Currency = "usd",
                    PaymentMethodTypes = new List<string>() {"card"}
                };
                paymentIntent = await Service.CreateAsync(option);
                Basket.PaymentIntentId = paymentIntent.Id;
                Basket.ClientSecret = paymentIntent.ClientSecret;

            }
            else
            {
                var option = new PaymentIntentUpdateOptions()
                {
                    Amount = 100 * (long)(Subtotal + Shippingprice),

                };
                paymentIntent = await Service.UpdateAsync(Basket.PaymentIntentId, option);
                Basket.PaymentIntentId = paymentIntent.Id;
                Basket.ClientSecret = paymentIntent.ClientSecret;
            }
            await  _basketRepository.UpdateBasketAsync(Basket);
            return Basket;

        }

        public async Task<Order> UpdatePaymentIntentSucceedOrFailed(string paymentIntentId, bool flag)
        {
            var Spec = new OrderWithPaymentIntentIdSpec(paymentIntentId);
          var Order = await _unitOfWork.Repository<Order>().GetEntityWithSpecAsync(Spec);
            if(flag) 
                Order.Status = OrderStatus.PaymentReceived;
            else
                Order.Status = OrderStatus.PaymentFailed;
            _unitOfWork.Repository<Order>().Update(Order);
            await _unitOfWork.CompleteAsync();
            return Order;
        }
    }
}

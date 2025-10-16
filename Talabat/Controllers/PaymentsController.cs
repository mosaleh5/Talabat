using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Stripe;
using Talabat.core.Entities;
using Talabat.core.Services;
using Talabat.DTOs;
using Talabat.Errors;

namespace Talabat.Controllers
{
   
    public class PaymentsController : ApiBaseController
    {
        private readonly IPaymentService _paymentService;
        private readonly IMapper _mapper;
        const string webhookSecret = "whsec_41279a0e8b53cd6d0b5facb3fe83791ff283f97a02204b8fd4b2193582c7f849"; 
        public PaymentsController(IPaymentService paymentService , IMapper mapper)
        {
            _paymentService = paymentService;
            this._mapper = mapper;
        }
        [HttpPost("{basketId}")]
        [Authorize]
        public async Task<ActionResult<CustomerBasketDto>> CreateOrUpdatePaymentIntent(string basketId)
        {
            var Basket = await _paymentService.CreateOrUpdatePaymentIntent(basketId);
            if (Basket is null) return BadRequest(new ApiResponse(400, "There is A Problem With your Basket"));
            var MappedBasket = _mapper.Map<CustomerBasket , CustomerBasketDto>(Basket);
            return Ok(MappedBasket);

        }
        [HttpPost("webhook")]
       
        public async Task<IActionResult> StripeWebhook()
        {
            var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
            var stripeSignature = Request.Headers["Stripe-Signature"];
            Event stripeEvent;

            try
            {
                stripeEvent = EventUtility.ConstructEvent(json, stripeSignature, webhookSecret);

            }
            catch (Exception e)
            {
                return BadRequest($"⚠️ Webhook error: {e.Message}");
            }

            switch (stripeEvent.Type)
            {
                case "payment_intent.succeeded":
                    var succeededIntent = stripeEvent.Data.Object as PaymentIntent;
                   await _paymentService.UpdatePaymentIntentSucceedOrFailed(succeededIntent.Id, true);
                    break;

                case "payment_intent.payment_failed":
                    var failedIntent = stripeEvent.Data.Object as PaymentIntent;
                    await _paymentService.UpdatePaymentIntentSucceedOrFailed(failedIntent.Id, false);
                    break;

                default:
                    Console.WriteLine($"⚠️ Unhandled event type: {stripeEvent.Type}");
                    break;
            }

            return Ok();
        }

    }
}

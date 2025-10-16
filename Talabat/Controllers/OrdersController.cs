using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Talabat.core.Entities.Order_Aggregate;
using Talabat.core.Repository;
using Talabat.core.Services;
using Talabat.DTOs;
using Talabat.Errors;
using Talabat.Repository;

namespace Talabat.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ApiBaseController
    {
        private readonly IOrderService _orderService;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;


        public OrdersController(IOrderService orderService, IMapper mapper , IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _orderService = orderService;
            _mapper = mapper;
        }
        [ProducesResponseType(typeof(Order) , StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
        [HttpPost]
        [Authorize]
        public async Task<ActionResult> CreateOrder(OrderDto orderDto)
        {
            var ShippingAddress = _mapper.Map<AddressDto,Address>(orderDto.shipToAddress);
            var Email = User.FindFirstValue(ClaimTypes.Email);
           var order = await  _orderService.CreateOrderAsync(Email, orderDto.BasketId , orderDto.DeliveryMethodId ,ShippingAddress);

            if(order is null) return BadRequest(new ApiResponse(400 , "Problem in creating order"));

            else return Ok(order);                
        }
        [ProducesResponseType(typeof(IReadOnlyList<OrderToReturnDto>), StatusCodes.Status200OK)] 
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
        [HttpGet]   
        [Authorize]
        public async Task<ActionResult<IReadOnlyList<OrderToReturnDto>>> GetOrdersForUser()
        {
            var Email = User.FindFirstValue(ClaimTypes.Email);
            var orders = await _orderService.GetOrdersForSpecificUserAsync(Email);
            if(orders is null) return NotFound(new ApiResponse(404, "There is no order for this user"));
            var MappedOrders = _mapper.Map<IReadOnlyList<Order>, IReadOnlyList<OrderToReturnDto>>(orders);

            return Ok(MappedOrders);
        }
       [ProducesResponseType(typeof(OrderToReturnDto), StatusCodes.Status200OK)]
       [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
        [HttpGet("{orderId}")]
        [Authorize]
        public async Task<ActionResult<OrderToReturnDto>> GetOrdersByIdForUser(int orderId)
        {
            var Email = User.FindFirstValue(ClaimTypes.Email);
            var order = await _orderService.GetOrderByIdForSpecificUser(Email , orderId);
            if (order is null) return NotFound(new ApiResponse(404, "There is no order for this user"));
            var MappedOrders = _mapper.Map<Order , OrderToReturnDto>(order);

            return Ok(MappedOrders);
        }
        [HttpGet("DeliveryMethods")]
        //BaseURl/Api/Orders/DeliveryMethod
        public async Task<IReadOnlyList<DeliveryMethod>> GetDeliveryMethods()
        {
            var deliveryMethods = await _unitOfWork.Repository<DeliveryMethod>().GetAllAsync();
            return deliveryMethods;
        }
        


    }
}

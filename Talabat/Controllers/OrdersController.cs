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
        private readonly UnitOfWork _unitOfWork;

        public OrdersController(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public OrdersController(IOrderService orderService, IMapper mapper , UnitOfWork unitOfWork)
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
            var ShippingAddress = _mapper.Map<AddressDto,Address>(orderDto.ShippingAddress);
            var Email = User.FindFirstValue(ClaimTypes.Email);
           var order = await  _orderService.CreateOrderAsync(Email, orderDto.BasketId , orderDto.DeliveryMethodId ,ShippingAddress);

            if(order is null) return BadRequest(new ApiResponse(400 , "Problem in creating order"));

            else return Ok(order);                
        }
        [ProducesResponseType(typeof(IReadOnlyList<OrderDto>), StatusCodes.Status200OK)] 
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
        [HttpGet]   
        [Authorize]
        public async Task<ActionResult<IReadOnlyList<Order>>> GetOrdersForUser()
        {
            var Email = User.FindFirstValue(ClaimTypes.Email);
            var orders = await _orderService.GetOrdersForSpecificUserAsync(Email);
            if(orders is null) return NotFound(new ApiResponse(404, "There is no order for this user"));
            var MappedOrders = _mapper.Map<IReadOnlyList<Order>, IReadOnlyList<OrderDto>>(orders);

            return Ok(MappedOrders);
        }
       [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
       [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
        [HttpGet("orderId")]
        [Authorize]
        public async Task<ActionResult<Order>> GetOrdersByIdForUser(int orderId)
        {
            var Email = User.FindFirstValue(ClaimTypes.Email);
            var order = await _orderService.GetOrderByIdForSpecificUser(Email , orderId);
            if (order is null) return NotFound(new ApiResponse(404, "There is no order for this user"));
            var MappedOrders = _mapper.Map<Order ,OrderDto>(order);

            return Ok(MappedOrders);
        }
        [HttpGet("DeliveryMethod")]
        //BaseURl/Api/Orders/DeliveryMethod
        public async Task<IReadOnlyList<DeliveryMethod>> GetDeliveryMethods()
        {
            var DeliveryMethods = await _unitOfWork.Repository<DeliveryMethod>().GetAllAsync();
            return DeliveryMethods;
        }
        


    }
}

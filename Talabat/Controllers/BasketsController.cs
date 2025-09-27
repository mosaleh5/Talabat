using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Talabat.core.Entities;
using Talabat.core.Repository;
using Talabat.DTOs;
using Talabat.Errors;

namespace Talabat.Controllers
{

    public class BasketsController : ApiBaseController
    {
        //GEt Or ReCreate Bsket 
        public IBasketRepository _basketRepository;
        private readonly IMapper _mapper;

        public BasketsController(IBasketRepository basketRepository,IMapper mapper)
        {
            _basketRepository = basketRepository;
            _mapper = mapper;
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<CustomerBasket>> GetCustomerBasket(string BasketId)
        {
            var Basket = await _basketRepository.GetBasketAsync(BasketId);
            return Basket is null ? new CustomerBasket(BasketId) : Basket;
        }

        //update or create basket   
        [HttpPost]
        public async Task<ActionResult<CustomerBasket>> UpdateOrCreateBasket(CustomerBasketDto customerBasket)
        {
            var MappedBasket = _mapper.Map<CustomerBasketDto , CustomerBasket>(customerBasket);
            var CreateorUpdateBasket = await _basketRepository.UpdateBasketAsync(MappedBasket);
            if(CreateorUpdateBasket is null) return BadRequest(new ApiResponse(400)); 
            return Ok(CreateorUpdateBasket);
        }
        //Delete Basket
        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> DeleteBasket(string BasketId)
        {
            return await _basketRepository.DeleteBasketAsync(BasketId);
            
        }
    }
}

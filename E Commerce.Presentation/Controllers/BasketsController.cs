using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using E_Commerce.Services_Abstraction;
using E_Commerce.Shared.DTOs.BasketDTOs;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.Presentation.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class BasketsController : ControllerBase
    {
        public IBasketService _basketService;
        public BasketsController(IBasketService basketService)
        {
            _basketService = basketService;
        }

        [HttpGet()]
        public async Task<ActionResult<BasketDTO>> GetBasket(string Id)
        {
            var basket = await _basketService.GetBasketAsync(Id);
            return Ok(basket);
        }
        [HttpPost()]
        public async Task<ActionResult<BasketDTO>> CreateOrUpdateBasket(BasketDTO basket)
        {
            var Basket = await _basketService.CreateOrUpdateBasketAsync(basket);
            return Ok(Basket);
        }
        [HttpDelete("{Id}")]
        public async Task<ActionResult<bool>> DeleteBasket(string Id)
        {
            var Result = await _basketService.DeleteBasketAsync(Id);
            return Ok(Result);
        }


    }
}

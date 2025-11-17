using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.BasketModule;
using E_Commerce.Services_Abstraction;
using E_Commerce.Shared.DTOs.BasketDTOs;

namespace E_Commerce.Services
{
    public class BasketService : IBasketService
    {
        public IBasketRepository _basketRepository;
        public IMapper _mapper;

        public BasketService(IBasketRepository basketRepository , IMapper mapper)
        {
            _basketRepository = basketRepository;
            _mapper = mapper;
        }

        

        public async Task<BasketDTO?> CreateOrUpdateBasketAsync(BasketDTO basket)
        {
           var CustomerBasket = _mapper.Map<CustomerBasket>(basket);
           var CreateOrUpdateBasket = await _basketRepository.CreateOrUpdateBasketAsync(CustomerBasket);
            return _mapper.Map<BasketDTO>(CreateOrUpdateBasket);

        }

        public async Task<bool> DeleteBasketAsync(string basketId) => await _basketRepository.DeleteBasketAsync(basketId);

        public async Task<BasketDTO?> GetBasketAsync(string basketId)
        {
            var basket =  await _basketRepository.GetBasketAsync(basketId);
            return _mapper.Map<BasketDTO>(basket);

        }
    }
}

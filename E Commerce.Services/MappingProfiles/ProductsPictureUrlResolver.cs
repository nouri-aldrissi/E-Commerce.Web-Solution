using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using E_Commerce.Domain.Entities.ProductModule;
using E_Commerce.Shared.DTOs.ProductDTOs;
using Microsoft.Extensions.Configuration;

namespace E_Commerce.Services.MappingProfiles
{
    public class ProductsPictureUrlResolver : IValueResolver<Product, ProductDTO, string>
    {
        public IConfiguration _configuration;
        public ProductsPictureUrlResolver(IConfiguration configuration)
        {
            _configuration = configuration;
        }

       
        public string Resolve(Product source, ProductDTO destination, string destMember, ResolutionContext context)
        {
          if (string.IsNullOrEmpty(source.PictureUrl))
                return string.Empty;
          if(source.PictureUrl.StartsWith("Http"))
                return source.PictureUrl;
          var BaseUrl = _configuration.GetSection("URls")["baseUrl"];
            if (string.IsNullOrEmpty(BaseUrl))
                return string.Empty;

          var PicUrl = $"{BaseUrl}{source.PictureUrl}";

            return PicUrl;


        }
    }
}

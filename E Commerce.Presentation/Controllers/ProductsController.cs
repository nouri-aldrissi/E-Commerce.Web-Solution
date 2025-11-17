using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using E_Commerce.Services_Abstraction;
using E_Commerce.Shared;
using E_Commerce.Shared.DTOs.ProductDTOs;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.Presentation.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class ProductsController  : ControllerBase
    {
       
        public IProductServices _productServices { get; }
        public ProductsController(IProductServices productServices)
        {
            _productServices = productServices;
        }
        [HttpGet()]
        public async Task<ActionResult<IEnumerable<ProductDTO>>> GetProducts([FromQuery]ProductQueryParams queryParams)
        {
            var Products = await _productServices.GetAllProductsAsync(queryParams);
            return Ok(Products);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDTO>> GetProduct(int id)
        {
            var Product = await _productServices.GetProductByIdAsync(id);
            if (Product == null)
            {
                return NotFound();
            }
            return Ok(Product);
        }
        [HttpGet("Brands")]
        public async Task<ActionResult<IEnumerable<BrandDTO>>> GetAllBrands()
        {
            var Brands = await _productServices.GetAllBrandsAsync();
            return Ok(Brands);
        }
        [HttpGet("Types")]
        public async Task<ActionResult<IEnumerable<TypeDTO>>> GetAllTypes()
        {
            var Types = await _productServices.GetAllTypesAsync();
            return Ok(Types);
        }
    }
}

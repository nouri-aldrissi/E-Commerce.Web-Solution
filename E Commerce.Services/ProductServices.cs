using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.ProductModule;
using E_Commerce.Services.Specifications;
using E_Commerce.Services_Abstraction;
using E_Commerce.Shared;
using E_Commerce.Shared.CommenResult;
using E_Commerce.Shared.DTOs.ProductDTOs;

namespace E_Commerce.Services
{
    public class ProductServices : IProductServices
    {
        public IUnitOfWork _unitOfWork { get; }
        public IMapper _mapper { get; }

        public ProductServices(IUnitOfWork unitOfWork , IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<BrandDTO>> GetAllBrandsAsync()
        {
           var Brands = await  _unitOfWork.GetRepository<ProductBrand, int>().GetAllAsync();
           return _mapper.Map<IEnumerable<BrandDTO>>(Brands);
        }

        public async Task<PaginatedResult<ProductDTO>>GetAllProductsAsync(ProductQueryParams queryParams)
        {
           var Repo = _unitOfWork.GetRepository<Product, int>();
           var Spec = new ProductWithTypeAndBrandSpecification(queryParams);
           var Products = await Repo.GetAllAsync(Spec);
           var DataToReturn  = _mapper.Map<IEnumerable<ProductDTO>>(Products);
           var CountOfDataToReturn = DataToReturn.Count();
           var CountSpec = new ProductWithTypeAndBrandSpecification(queryParams);
           var CountOfAllProducts = await Repo.CountAsync(CountSpec);

           return  new PaginatedResult<ProductDTO>(queryParams.PageIndex, CountOfDataToReturn, CountOfAllProducts, DataToReturn);
        }

        public async Task<IEnumerable<TypeDTO>> GetAllTypesAsync()
        {
            var Types = await _unitOfWork.GetRepository<ProductType, int>().GetAllAsync();
            return _mapper.Map<IEnumerable<TypeDTO>>(Types);


        }

        public async Task<Result<ProductDTO>> GetProductByIdAsync(int id)
        {
            var Spec = new ProductWithTypeAndBrandSpecification(id);
            var product = await _unitOfWork.GetRepository<Product, int>().GetByIdAsync(Spec);
            if (product == null)
                return Error.NotFound("Product.notFound", $"Product With Id {id} Not Found");
            return _mapper.Map<ProductDTO>(product) ;

        }
    }
}

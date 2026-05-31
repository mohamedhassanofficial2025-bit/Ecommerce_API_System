using EcommerceSystem.DAL;
using EcommerceSystem.Result;
using FluentValidation;
using FluentValidation.Results;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
namespace EcommerceSystem.BLL
{
    public class ProductManager : IProductManager
    {
        /*---------------------------------------------------*/
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<ProductCreateDTO> _createValidator;
        private readonly IValidator<ProductEditDTO> _editValidator;
        private readonly IMapper _mapper;

        public ProductManager(IUnitOfWork unitOfWork, IValidator<ProductCreateDTO> createValidator, IValidator<ProductEditDTO> editValidator, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _createValidator = createValidator;
            _editValidator = editValidator;
            _mapper = mapper;
        }
        /*---------------------------------------------------*/

        public async Task<GeneralResult<List<ProductReadDTO>>> GetAllProductsAsync()
        {
            var Products = await _unitOfWork.ProductRepository.GetAllWithCategoryAsync();
            if (Products == null)
            {
                return GeneralResult<List<ProductReadDTO>>.NotFound("Product not found");
            }
            var Data = Products.Select(p => new ProductReadDTO()
            {
                Id = p.Id,
                Title = p.Title,
                Description = p.Description,
                Count = p.Count,
                Price = p.Price,
                Category = p.Category.Name,
                CategoryId = p.CategoryId
            }).ToList();
            return GeneralResult<List<ProductReadDTO>>.IsSucces("Success", Data);
        }

        /*---------------------------------------------------*/
        public async Task<GeneralResult<ProductReadDTO>> GetProductByIdAsync(int id)
        {
            var p = await _unitOfWork.ProductRepository.GetByIdWithCategoryAsync(id);
            if (p == null)
            {
                return GeneralResult<ProductReadDTO>.NotFound("Product not found");
            }
            var Data = new ProductReadDTO()
            {
                Id = p.Id,
                Title = p.Title,
                Description = p.Description,
                Count = p.Count,
                Price = p.Price,
                CategoryId = p.CategoryId,
                Category = p.Category.Name
            };
            return GeneralResult<ProductReadDTO>.IsSucces("Success", Data);
        }
        ///*---------------------------------------------------*/

        public async Task<GeneralResult<ProductReadDTO>> CreateProductAsync(ProductCreateDTO productCreateDto)
        {
            /*---------------------------------------------------*/
            //-->validation
            var validationResult = await _createValidator.ValidateAsync(productCreateDto);
            if (!validationResult.IsValid)
            {
                //-->collect errors
                return GeneralResult<ProductReadDTO>.Failure("Validation Failed", validationResult.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => new Errors
                    {
                        ErrorMessage = e.ErrorMessage,
                        ErrorCode = e.ErrorCode
                    }).ToList()));
            }
            /*---------------------------------------------------*/
            //-->code
            var product = new Product()
            {
                Title = productCreateDto.Title,
                Description = productCreateDto.Description,
                Price = productCreateDto.Price,
                Count = productCreateDto.Count,
                CategoryId = productCreateDto.CategoryId,
            };
            _unitOfWork.ProductRepository.Insert(product);
            await _unitOfWork.saveChangesAsync();

            var Data = new ProductReadDTO()
            {
                Id = product.Id,
                Title = product.Title,
                Description = product.Description,
                Count = product.Count,
                Price = product.Price,
                CategoryId = product.CategoryId,
                Category = (await _unitOfWork.CategoryRepository.GetByIdAsync(product.CategoryId))?.Name
            };
            return GeneralResult<ProductReadDTO>.IsSucces("Success", Data);
        }
        /*---------------------------------------------------*/

        public async Task<GeneralResult<ProductReadDTO>> UpdateProductAsync(ProductEditDTO productEditDto)
        {
            var validationResult = await _editValidator.ValidateAsync(productEditDto);
            /*---------------------------------------------------*/
            //try validation
            if (!validationResult.IsValid)
            {
                //-->collect errors
                return GeneralResult<ProductReadDTO>.Failure("Validation Failed", validationResult.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => new Errors
                    {
                        ErrorMessage = e.ErrorMessage,
                        ErrorCode = e.ErrorCode
                    }).ToList()));
            }
            /*---------------------------------------------------*/
            //try to find the product
            var product = await _unitOfWork.ProductRepository.GetByIdAsync(productEditDto.Id);
            if (product == null)
            {
                return GeneralResult<ProductReadDTO>.NotFound("Product not found");
            }
            /*---------------------------------------------------*/
            //update product
            product.Title = productEditDto.Title;
            product.Description = productEditDto.Description;
            product.Price = productEditDto.Price;
            product.Count = productEditDto.Count;
            product.CategoryId = productEditDto.CategoryId;

            await _unitOfWork.saveChangesAsync();

            var Data = new ProductReadDTO()
            {
                Id = product.Id,
                Title = product.Title,
                Description = product.Description,
                Count = product.Count,
                Price = product.Price,
                CategoryId = product.CategoryId,
                Category = (await _unitOfWork.CategoryRepository.GetByIdAsync(product.CategoryId))?.Name
            };
            return GeneralResult<ProductReadDTO>.IsSucces("Success", Data);
        }


        ///*---------------------------------------------------*/
        public async Task<GeneralResult<ProductReadDTO>> DeleteProductAsync(int id)
        {
            var Product = await _unitOfWork.ProductRepository.GetByIdAsync(id);
            if (Product == null)
            {
                return GeneralResult<ProductReadDTO>.NotFound("Product not found");
            }
             _unitOfWork.ProductRepository.Delete(Product);
            await _unitOfWork.saveChangesAsync();
            return GeneralResult<ProductReadDTO>.IsSucces("Product deleted successfully", null);
        }

        ///*---------------------------------------------------*/
        public async Task<PaginatedResultDTO<ProductEditDTO>> GetFilteredProductsAsync(ProductFilterDTO filter)
        {
            // Guard: clamp page values to safe range
            filter.PageNumber = filter.PageNumber < 1 ? 1 : filter.PageNumber;
            filter.PageSize = filter.PageSize is < 1 or > 100 ? 10 : filter.PageSize;

            var (products, totalCount) = await _unitOfWork.ProductRepository.GetFilteredAsync(filter);

            return new PaginatedResultDTO<ProductEditDTO>
            {
                Data = _mapper.Map<IEnumerable<ProductEditDTO>>(products),
                PageNumber = filter.PageNumber,
                PageSize = filter.PageSize,
                TotalCount = totalCount
            };
        }
        //public List<CategoryReadDTO>? GetCategoryList()
        //{
        //    var categoryList = _unitOfWork
        //        .CategoryRepository.GetAll().ToList();
        //    return categoryList.Select(c => new CategoryReadDTO
        //    {
        //        Id = c.Id,
        //        Name = c.Name
        //    }).ToList();
        //}
    }
}

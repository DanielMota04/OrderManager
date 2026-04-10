using FluentResults;
using FluentValidation;
using OrderManager.Application.DTOs.Product.Request;
using OrderManager.Application.DTOs.Product.Response;
using OrderManager.Application.Errors;
using OrderManager.Application.Interfaces.Services;
using OrderManager.Application.Mappers;
using OrderManager.Domain.Entities;
using OrderManager.Domain.Interfaces.Repositories;

namespace OrderManager.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly IValidator<CreateProductRequestDTO> _createValidator;
        private readonly IValidator<UpdateProductRequestDTO> _updateValidator;

        public ProductService(IProductRepository productRepository, IValidator<CreateProductRequestDTO> createValidator, IValidator<UpdateProductRequestDTO> updateValidator)
        {
            _productRepository = productRepository;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }

        public async Task<Result<ProductResponseDTO>> CreateAsync(CreateProductRequestDTO request, CancellationToken cancellationToken = default)
        {
            var validation = await _createValidator.ValidateAsync(request, cancellationToken);

            if (!validation.IsValid)
                return Result.Fail(validation.Errors.Select(e => new ValidationError(e.ErrorMessage)));

            var product = Product.Create(request.Name, request.Price);
            await _productRepository.AddAsync(product, cancellationToken);

            return Result.Ok(ProductMapper.ToResponse(product));
        }

        public async Task<Result<IEnumerable<ProductResponseDTO>>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var products = await _productRepository.GetAllAsync(cancellationToken);
            return Result.Ok(products.Select(ProductMapper.ToResponse));
        }

        public async Task<Result<ProductResponseDTO>> GetByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            var product = await _productRepository.GetByIdAsync(id, cancellationToken);

            if (product is null)
                return Result.Fail(new NotFoundError("Produto não encontrado."));

            return Result.Ok(ProductMapper.ToResponse(product));
        }

        public async Task<Result<ProductResponseDTO>> UpdateAsync(long id, UpdateProductRequestDTO request, CancellationToken cancellationToken = default)
        {
            var validation = await _updateValidator.ValidateAsync(request, cancellationToken);

            if (!validation.IsValid)
                return Result.Fail(validation.Errors.Select(e => new ValidationError(e.ErrorMessage)));

            var product = await _productRepository.GetByIdAsync(id, cancellationToken);

            if (product is null)
                return Result.Fail(new NotFoundError("Produto não encontrado."));

            if (request.Name is not null)
                product.UpdateName(request.Name);

            if (request.Price.HasValue)
                product.UpdatePrice(request.Price.Value);

            await _productRepository.UpdateAsync(product, cancellationToken);

            return Result.Ok(ProductMapper.ToResponse(product));
        }
    }
}

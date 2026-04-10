using FluentResults;
using FluentValidation;
using OrderManager.Application.DTOs.Buyer.Request;
using OrderManager.Application.DTOs.Buyer.Response;
using OrderManager.Application.Errors;
using OrderManager.Application.Interfaces.Services;
using OrderManager.Application.Mappers;
using OrderManager.Domain.Entities;
using OrderManager.Domain.Interfaces.Repositories;

namespace OrderManager.Application.Services
{
    public class BuyerService : IBuyerService
    {
        private readonly IBuyerRepository _buyerRepository;
        private readonly IValidator<CreateBuyerRequestDTO> _createValidator;


        public BuyerService(IBuyerRepository buyerRepository, IValidator<CreateBuyerRequestDTO> createValidator)
        {
            _buyerRepository = buyerRepository;
            _createValidator = createValidator;
        }

        public async Task<Result<BuyerResponseDTO>> CreateAsync(CreateBuyerRequestDTO request, CancellationToken cancellationToken = default)
        {
            var validation = await _createValidator.ValidateAsync(request, cancellationToken);

            if (!validation.IsValid)
                return Result.Fail(validation.Errors.Select(e => new ValidationError(e.ErrorMessage)));

            var buyer = Buyer.Create(request.Name, request.Email);
            await _buyerRepository.AddAsync(buyer, cancellationToken);

            return Result.Ok(BuyerMapper.ToResponse(buyer));
        }

        public async Task<Result<IEnumerable<BuyerResponseDTO>>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var buyers = await _buyerRepository.GetAllAsync(cancellationToken);
            return Result.Ok(buyers.Select(BuyerMapper.ToResponse));
        }

        public async Task<Result<BuyerResponseDTO>> GetByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            var buyer = await _buyerRepository.GetByIdAsync(id, cancellationToken);

            if (buyer is null)
                return Result.Fail(new NotFoundError("Comprador não encontrado."));

            return Result.Ok(BuyerMapper.ToResponse(buyer));
        }
    }
}

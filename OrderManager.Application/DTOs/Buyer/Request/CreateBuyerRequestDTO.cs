namespace OrderManager.Application.DTOs.Buyer.Request
{
    public class CreateBuyerRequestDTO
    {
        public string Name { get; init; } = string.Empty;
        public string Email { get; init; } = string.Empty;
    }
}

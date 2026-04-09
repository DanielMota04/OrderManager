namespace OrderManager.Application.DTOs.Buyer.Response
{
    public class BuyerResponseDTO
    {
        public long Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public string Email { get; init; } = string.Empty;
    }
}

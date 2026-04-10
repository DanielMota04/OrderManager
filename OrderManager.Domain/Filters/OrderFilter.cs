namespace OrderManager.Domain.Filters
{
    public class OrderFilter
    {
        public string? Status { get; init; }
        public long? BuyerId { get; init; }
    }
}

using FluentResults;

namespace OrderManager.Application.Errors
{
    public class NotFoundError : Error
    {
        public NotFoundError(string message) : base(message) { }
    }
}

using FluentResults;

namespace OrderManager.Application.Errors
{
    public class ConflictError : Error
    {
        public ConflictError(string message) : base(message) { }
    }
}

using FluentResults;
using OrderManager.Application.Errors;

namespace OrderManager.Api.Extensions
{
    public static class ResultExtensions
    {
        public static IResult ToApiResult<T>(this Result<T> result)
        {
            if (result.IsSuccess)
                return Results.Ok(result.Value);

            return MapErrors(result.Errors);
        }

        public static IResult ToApiResult(this Result result)
        {
            if (result.IsSuccess)
                return Results.NoContent();

            return MapErrors(result.Errors);
        }

        private static IResult MapErrors(IReadOnlyList<IError> errors)
        {
            if (errors.Any(e => e is NotFoundError))
                return Results.NotFound(new { errors = errors.Select(e => e.Message) });

            if (errors.Any(e => e is ValidationError))
                return Results.BadRequest(new { errors = errors.Select(e => e.Message) });

            if (errors.Any(e => e is ConflictError))
                return Results.Conflict(new { errors = errors.Select(e => e.Message) });

            return Results.Problem("Ocorreu um erro interno.");
        }
    }
}

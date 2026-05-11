using System.Net;
using Microsoft.AspNetCore.Mvc;
using Wex.PurchaseTransactions.Application.Exceptions;
using Wex.PurchaseTransactions.Domain.Exceptions;

namespace Wex.PurchaseTransactions.Api.Middlewares;

public sealed class ExceptionHandlingMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            var (status, problem) = Map(ex, context.Request.Path);

            context.Response.Clear();
            context.Response.StatusCode = (int)status;
            await context.Response.WriteAsJsonAsync(problem, problem.GetType());
        }
    }

    private static (HttpStatusCode Status, ProblemDetails Problem) Map(Exception ex, string path)
        => ex switch
        {
            ApplicationValidationException v => (
                HttpStatusCode.BadRequest,
                new ValidationProblemDetails(v.Errors.ToDictionary(kv => kv.Key, kv => kv.Value))
                {
                    Title = "Validation failed.",
                    Status = (int)HttpStatusCode.BadRequest,
                    Instance = path
                }),

            DomainValidationException d => (
                HttpStatusCode.BadRequest,
                new ProblemDetails
                {
                    Title = "Validation failed.",
                    Detail = d.Message,
                    Status = (int)HttpStatusCode.BadRequest,
                    Instance = path
                }),

            NotFoundException nf => (
                HttpStatusCode.NotFound,
                new ProblemDetails
                {
                    Title = "Resource not found.",
                    Detail = nf.Message,
                    Status = (int)HttpStatusCode.NotFound,
                    Instance = path
                }),

            ExchangeRateNotAvailableException er => (
                HttpStatusCode.UnprocessableEntity,
                new ProblemDetails
                {
                    Title = "Exchange rate not available.",
                    Detail = er.Message,
                    Status = (int)HttpStatusCode.UnprocessableEntity,
                    Instance = path
                }),

            HttpRequestException => (
                HttpStatusCode.BadGateway,
                new ProblemDetails
                {
                    Title = "Upstream service error.",
                    Detail = "The Treasury exchange-rate service is currently unavailable.",
                    Status = (int)HttpStatusCode.BadGateway,
                    Instance = path
                }),

            _ => (
                HttpStatusCode.InternalServerError,
                new ProblemDetails
                {
                    Title = "An unexpected error occurred.",
                    Status = (int)HttpStatusCode.InternalServerError,
                    Instance = path
                })
        };
}

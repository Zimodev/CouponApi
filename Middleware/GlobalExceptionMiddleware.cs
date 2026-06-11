using CouponApi.Exceptions;
using System.Net;

namespace CouponApi.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public GlobalExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception exception)
        {
            await HandleExceptionAsync(context, exception);
        }
    }

    private static async Task HandleExceptionAsync(
        HttpContext context,
        Exception exception)
    {
        context.Response.ContentType = "application/json";

        context.Response.StatusCode = exception switch
        {
            CouponNotFoundException =>
                (int)HttpStatusCode.NotFound,

            DuplicateCouponCodeException =>
                (int)HttpStatusCode.BadRequest,

            CouponExpiredException =>
                (int)HttpStatusCode.BadRequest,

            CouponInactiveException =>
                (int)HttpStatusCode.BadRequest,

            MinimumPurchaseAmountException =>
                (int)HttpStatusCode.BadRequest,

            _ =>
                (int)HttpStatusCode.InternalServerError
        };

        var response = new
        {
            Message = exception.Message
        };

        await context.Response.WriteAsJsonAsync(response);
    }
}
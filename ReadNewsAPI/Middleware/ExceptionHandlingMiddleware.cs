using Microsoft.AspNetCore.Http;
using ReadNewsAPI.Exceptions;
using System;
using System.Net;
using System.Security.Authentication;

namespace ReadNewsAPI.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }
    public async Task Invoke(HttpContext context)
    {
        var message = string.Empty;
        try
        {
            await _next(context);

            // Check if The client sends too many requests
            if (context.Response.StatusCode == (int)HttpStatusCode.TooManyRequests)
            {
                message = "Too many request made. ";


                await ModifyHeader(context, message);
            }

            // check if client is unauthorized
            if (context.Response.StatusCode == (int)HttpStatusCode.Unauthorized)
            {
                message = "You are not authorized to access";


                await ModifyHeader(context, message);
            }

            if (context.Response.StatusCode == (int)HttpStatusCode.Forbidden)
            {
                message = "You are not allowed to access";

                await ModifyHeader(context, message);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Đã xảy ra lỗi không mong muốn."); // log lỗi
            await HandleExceptionAsync(ex,context);
        }
    }

    private static Task HandleExceptionAsync(Exception exception, HttpContext context) {
        int statusCode;
        string message;
        List<string> errors = [];

        switch (exception)
        {
            case KeyNotFoundException:
                statusCode = StatusCodes.Status404NotFound;
                message = exception.Message;
                break;
            case ArgumentNullException:
            case ArgumentException:
            case InvalidOperationException:
               statusCode = StatusCodes.Status400BadRequest;
               message = exception.Message;
               break;
            case EmailSendFailedException:
                statusCode = StatusCodes.Status500InternalServerError;
                message = exception.Message;
                break;
            case AuthenticationException:
                statusCode = StatusCodes.Status401Unauthorized;
                message = exception.Message;
                break;
            case EmailNotVerifiedException:
                statusCode = StatusCodes.Status403Forbidden;
                message = "EmailNotConfirm";
                errors.Add(exception.Message);
                break;
            default:
                statusCode = StatusCodes.Status500InternalServerError;
                message = exception.Message ?? "Đã xảy ra lỗi không xác định.";
                break;
        }

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = statusCode;
        //var json = JsonSerializer.Serialize(response);

        return context.Response.WriteAsJsonAsync(new ErrorResponse
        {
            Message = message,
            Errors = errors
        });
    }

    private static Task ModifyHeader(HttpContext context, string message)
    {


        return context.Response.WriteAsJsonAsync(new
        {
            Message = message
        });
    }
}

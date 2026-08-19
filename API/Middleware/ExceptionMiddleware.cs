using System;
using Application.Core;
using FluentValidation;

namespace API.Middleware;

public class ExceptionMiddleware(ILogger<ExceptionMiddleware> logger, IHostEnvironment environment) : IMiddleware//Ihost is used to get the environment details like development, production, etc. IMiddleware is used to create a custom middleware in ASP.NET Core
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        Console.WriteLine("Entered ExceptionMiddleware");
        try
        {
            await next(context);
        }
        catch (ValidationException ex)
        {
            await HandleValidationException(context, ex);
        }
        catch (Exception ex)
        {
            await HandleException(context, ex);
        }
    }

    private async Task HandleException(HttpContext context, Exception ex)
    {
        logger.LogError(ex, ex.Message);
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;

        var response = environment.IsDevelopment()
            ? new AppException(context.Response.StatusCode, ex.Message, ex.StackTrace?.ToString())
            : new AppException(context.Response.StatusCode, ex.Message, null);

        var options = new System.Text.Json.JsonSerializerOptions { PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase };

        var json = System.Text.Json.JsonSerializer.Serialize(response, options);
        await context.Response.WriteAsync(json);
    }

    private static async Task HandleValidationException(HttpContext context, ValidationException ex)
    {
        var validationErrors = new Dictionary<string, string[]>();

        if (ex.Errors != null)
        {
            foreach (var error in ex.Errors)
            {
                if (validationErrors.ContainsKey(error.PropertyName) != true)
                {
                    validationErrors[error.PropertyName] = new string[] { error.ErrorMessage };
                    //validationErrors[error.PropertyName] = [error.ErrorMessage];//collection expression
                }
                else
                {
                    //validationErrors[error.PropertyName] = [.. validationErrors[error.PropertyName], error.ErrorMessage];//collection expression
                    validationErrors[error.PropertyName] = validationErrors[error.PropertyName].Append(error.ErrorMessage).ToArray();
                }
            }
        }

        context.Response.StatusCode = StatusCodes.Status400BadRequest;

        var validationProblemDetails = new Microsoft.AspNetCore.Mvc.ValidationProblemDetails(validationErrors)
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Validation Error",
            Detail = "One or more validation errors occurred.",
            Type = "validation Failure"
        };

        await context.Response.WriteAsJsonAsync(validationProblemDetails);
    }
}
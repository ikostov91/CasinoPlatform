namespace CasinoPlatform.Wallet.API.Middleware;

using System.Diagnostics;
using System.Text.Json;
using CasinoPlatform.Wallet.Application.Exceptions;
using Microsoft.AspNetCore.Mvc;

public sealed class ExceptionHandlingMiddleware(
    RequestDelegate next,
    ILogger<ExceptionHandlingMiddleware> logger)
{
    private const string ProblemContentType = "application/problem+json; charset=utf-8";

    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            logger.LogInformation(
                "Request {Method} {Path} was canceled by the client.",
                context.Request.Method,
                context.Request.Path);
        }
        catch (WalletNotFoundException exception)
        {
            await WriteResponseAsync(
                context,
                StatusCodes.Status404NotFound,
                "Wallet not found",
                exception.Message,
                exception);
        }
        catch (WalletAlreadyCreatedException exception)
        {
            await WriteResponseAsync(
                context,
                StatusCodes.Status409Conflict,
                "Wallet already created",
                exception.Message,
                exception);
        }
        catch (InsufficientBalanceException exception)
        {
            await WriteResponseAsync(
                context,
                StatusCodes.Status422UnprocessableEntity,
                "Insufficient balance",
                exception.Message,
                exception,
                new Dictionary<string, object?>
                {
                    ["playerId"] = exception.PlayerId,
                    ["requestedAmount"] = exception.RequestedAmount,
                    ["availableBalance"] = exception.AvailableBalance
                }
            );
        }
        catch (DuplicateOperationException exception)
        {
            await WriteResponseAsync(
                context,
                StatusCodes.Status409Conflict,
                "Duplicate operation",
                exception.Message,
                exception,
                new Dictionary<string, object?>
                {
                    ["operationId"] = exception.OperationId
                }
            );
        }
        catch (NotImplementedException exception)
        {
            await WriteResponseAsync(
                context,
                StatusCodes.Status501NotImplemented,
                "Duplicate operation",
                "The requested operation is not implemented.",
                exception
            );
        }
        catch (Exception exception)
        {
            await WriteResponseAsync(
                context,
                StatusCodes.Status500InternalServerError,
                "Internal Server Error",
                "An unexpected error occurred while processing the request.",
                exception
            );
        }
    }

    private async Task WriteResponseAsync(
        HttpContext context,
        int statusCode,
        string title,
        string detail,
        Exception exception,
        Dictionary<string, object?>? extensions = null)
    {
        if (context.Response.HasStarted)
        {
            logger.LogError(
                exception,
                "Response has already started, unable to write response for {Method} {Path}.",
                context.Request.Method,
                context.Request.Path);
            return;
        }

        logger.LogError(
            exception,
            "Request {Method} {Path} failed with status {StatusCode}: {Message}.",
            context.Request.Method,
            context.Request.Path,
            statusCode,
            detail);

        extensions ??= [];
        extensions["traceId"] = Activity.Current?.Id ?? context.TraceIdentifier;

        var problemDetails = new ProblemDetails
        {
            Type = $"https://httpstatuses.io/{statusCode}",
            Title = title,
            Detail = detail,
            Status = statusCode,
            Instance = context.Request.Path,
            Extensions = extensions!
        };

        context.Response.Clear();
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = ProblemContentType;

        var payload = JsonSerializer.Serialize(problemDetails, SerializerOptions);
        await context.Response.WriteAsync(payload, context.RequestAborted);
    }
}

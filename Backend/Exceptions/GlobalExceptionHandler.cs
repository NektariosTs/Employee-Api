using System.Net;
using EmployeesApi.Contracts;
using Microsoft.AspNetCore.Diagnostics;

namespace EmployeesApi.Exceptions;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;
    
    //constructor to initialize the logger
    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }
    
    //Method to handle exceptions asychronously
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, 
        Exception exception, 
        CancellationToken cancellationToken)
    {
        _logger.LogError(exception, "An error occured");

        var errorResponse = new ErrorResponse
        {
            Message = exception.Message,
            Title= exception.GetType().Name,
        };

        switch (exception)
        {
            case BadHttpRequestException:
                errorResponse.StatusCode = (int)HttpStatusCode.NotFound;
                break;
            
            case NoEmployeeFoundException:
            case EmployeeDoesNotExistException:
                errorResponse.StatusCode = (int)HttpStatusCode.NotFound;
                break;
            default:
                errorResponse.StatusCode = (int)HttpStatusCode.InternalServerError;
                break;
        }
        //Set the response status code
        httpContext.Response.StatusCode = errorResponse.StatusCode;
        
        //write the error response as JSON
        await httpContext.Response.WriteAsJsonAsync(errorResponse, cancellationToken);

        return true;
    }
}
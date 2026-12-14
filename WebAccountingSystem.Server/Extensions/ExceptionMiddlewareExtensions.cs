using AccountingSystem.ErrorModel;
using AccountingSystem.Exceptions.BadRequest;
using AccountingSystem.Exceptions.NotFound;
using AccountingSystem.Services.Interfaces;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Identity;
using System.Net;
using WebAccountingSystem.Server.Exceptions;
using WebAccountingSystem.Server.Exceptions.BadRequest;

namespace AccountingSystem.Extensions
{
    public static class ExceptionMiddlewareExtensions
    {
        public static void ConfigureExceptionHandler(this WebApplication app,
       ILoggerManager logger)
        {
            app.UseExceptionHandler(appError =>
            {
                appError.Run(async context =>
                {
                    var contextFeature = context.Features.Get<IExceptionHandlerFeature>();
                    if (contextFeature == null) return;
                    
                    if (contextFeature.Error is OperationCanceledException)
                    {
                        logger.LogInfo("Request was cancelled.");
                        return;
                    }

                    context.Response.ContentType = "application/json";
                        context.Response.StatusCode = contextFeature.Error switch
                        {
                            ConflictException => StatusCodes.Status409Conflict,
                            RefreshTokenBadRequest => StatusCodes.Status401Unauthorized,
                            BadRequestException => StatusCodes.Status400BadRequest,
                            NotFoundException => StatusCodes.Status404NotFound,
                            _ => StatusCodes.Status500InternalServerError
                        };
                       
                        logger.LogError($"Something went wrong: {contextFeature.Error}");
                        await context.Response.WriteAsync(new ErrorDetails()
                        {
                            StatusCode = context.Response.StatusCode,
                            Message = contextFeature.Error.Message,
                        }.ToString());
                    
                });
            });
        }
    }
}
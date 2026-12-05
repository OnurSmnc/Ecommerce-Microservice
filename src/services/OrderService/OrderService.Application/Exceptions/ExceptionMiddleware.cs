using FluentValidation;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using SendGrid.Helpers.Errors.Model;
using Shared.Common.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace OrderService.Application.Exceptions
{
    public class ExceptionMiddleware : IMiddleware
    {
        public Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            try
            {
                return next(context);
            }
            catch (Exception ex)
            {
                return HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            var statusCode = ex switch
            {
                BadRequestException => StatusCodes.Status400BadRequest,
                NotFoundException => StatusCodes.Status404NotFound,
                ValidationException => StatusCodes.Status422UnprocessableEntity,
                _ => StatusCodes.Status500InternalServerError
            };

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = statusCode;
            var errorResponse = ApiResponse<object>.FailureResponse(statusCode, ex.Message);
            if(ex.GetType() == typeof(ValidationException))
            {
                var combinedErrors = string.Join(", ", ((ValidationException)ex).Errors.Select(x => x.ErrorMessage));
                errorResponse = ApiResponse<object>.FailureResponse(StatusCodes.Status400BadRequest, combinedErrors);
            }
            var jsonResponse = System.Text.Json.JsonSerializer.Serialize(errorResponse);

            return context.Response.WriteAsync(jsonResponse);
        }
    }
}

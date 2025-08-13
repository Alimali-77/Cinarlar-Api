using Bilicisoft.Ozerka.OfferApp.Application.Exceptions;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using FluentValidation;

namespace Bilicisoft.Ozerka.OfferApp.WebAPI.Middeleware
{
    public sealed class ExceptionMiddeleware : IMiddleware
    {
        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            try
            {
                await next(context);
            }
            catch (BaseException ex)
            {
                await HandleExceptionAsync(context, ex);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private Task HandleExceptionAsync(HttpContext context, BaseException ex)
        {
            context.Response.ContentType = "application/json";
            if (ex is BaseException)
            {
                context.Response.StatusCode = ex.StatusCode;
                return context.Response.WriteAsync(new ErrorServiceResponse
                {
                    ErrorMessage = ex.Message,
                    IsSuccess = false,
                    StatusCode = ex.StatusCode
                }.ToString());
            }
            context.Response.StatusCode = ex.StatusCode;
            return context.Response.WriteAsync(new ErrorServiceResponse
            {
                ErrorMessage = ex.Message,
                IsSuccess = false,
                StatusCode = ex.StatusCode
            }.ToString());
        }

        private Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            context.Response.ContentType = "application/json";
            // context.Response.StatusCode = context.Response.StatusCode; //  == 200 ? (int)StatusCodes.Status500InternalServerError : context.Response.StatusCode;

            if (ex.GetType() == typeof(ValidationException))
            {
                var _testErrors = ((ValidationException)ex).Errors.ToList(); // ToDo
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                // Validasyon Exceptions
                return context.Response.WriteAsync(new ValidationErrorDetails
                {
                    IsSuccess = false,
                    Errors = ((ValidationException)ex).Errors.Select(s => s.PropertyName),
                    StatusCode = StatusCodes.Status400BadRequest
                }.ToString());
            }

            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            return context.Response.WriteAsync(new ErrorServiceResponse
            {
                IsSuccess = false,
                ErrorMessage = ex.Message,
                StatusCode = StatusCodes.Status500InternalServerError
            }.ToString());
        }
    }
}

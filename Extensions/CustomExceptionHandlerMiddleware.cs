using LibraryApp.Application.Common.Exceptions;
using System.Net;
using System.Text.Json;

namespace LibraryApp.Api.Extensions
{
    // Middleware — это прослойка которая перехватывает каждый HTTP запрос
    // Работает как try/catch для всего приложения
    public class CustomExceptionHandlerMiddleware
    {
        // _next — следующий middleware в цепочке
        // Запрос проходит через несколько middleware по очереди
        private readonly RequestDelegate _next;

        public CustomExceptionHandlerMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                // Передаём запрос дальше по цепочке
                await _next(context);
            }
            catch (Exception ex)
            {
                // Если где-то в коде бросилось исключение — попадаем сюда
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            // Определяем статус код в зависимости от типа исключения
            HttpStatusCode statusCode = exception switch
            {
                NotFoundException => HttpStatusCode.NotFound,           // 404
                CustomValidationException => HttpStatusCode.BadRequest, // 400
                ArgumentException => HttpStatusCode.BadRequest,         // 400
                InvalidOperationException => HttpStatusCode.BadRequest, // 400
                _ => HttpStatusCode.InternalServerError                 // 500
            };

            // Формируем JSON ответ
            var response = new
            {
                status = (int)statusCode,
                message = exception.InnerException != null ? exception.InnerException.Message : exception.Message
            };

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)statusCode;

            await context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }
    }

    // Extension метод — чтобы красиво регистрировать в Program.cs
    // app.UseCustomExceptionHandler() вместо app.UseMiddleware<...>()
    public static class CustomExceptionHandlerMiddlewareExtensions
    {
        public static IApplicationBuilder UseCustomExceptionHandler(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<CustomExceptionHandlerMiddleware>();
        }
    }
}
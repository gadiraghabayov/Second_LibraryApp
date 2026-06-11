using LibraryApp.Infrastructure.Hubs;

namespace LibraryApp.Api.Extensions
{
    public static class IAppBuilderExtensions 
    {
        public static IApplicationBuilder UseSwaggerConfiguration(this IApplicationBuilder app)
        {
            app.UseSwagger();
            app.UseSwaggerUI();
            return app;
        }

        public static IEndpointRouteBuilder UseSignalR(this IEndpointRouteBuilder app)
        {
            app.MapHub<NotificationHub>("/hubs/notifications");
            return app;
        }
    }
}
namespace Bilicisoft.Ozerka.OfferApp.WebAPI.Middeleware
{
    public static class ExceptionMiddlewareExtensions
    {
        public static IApplicationBuilder UseExceptionMiddeleware(this IApplicationBuilder app)
        {
            return app.UseMiddleware<ExceptionMiddeleware>();
        }
    }
}

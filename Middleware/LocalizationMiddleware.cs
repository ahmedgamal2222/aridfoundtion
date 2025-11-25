//using ARID_Foundation_MVC.Services;

//namespace ARID_Foundation_MVC.Middleware
//{
//    public class LocalizationMiddleware
//    {
//        private readonly RequestDelegate _next;

//        public LocalizationMiddleware(RequestDelegate next)
//        {
//            _next = next;
//        }

//        public async Task InvokeAsync(HttpContext context, ILocalizationService localizationService)
//        {
//            var culture = context.Request.Cookies["culture"] ?? "en";
//            localizationService.SetCulture(culture);

//            // تعيين اتجاه الصفحة
//            context.Items["IsRTL"] = culture == "ar";

//            await _next(context);
//        }
//    }
//}
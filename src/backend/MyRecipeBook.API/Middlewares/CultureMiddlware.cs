using System.Globalization;

namespace MyRecipeBook.API.Middlewares
{
    public class CultureMiddlware
    {
        private readonly RequestDelegate _next;

        public CultureMiddlware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {

            var suportedLanguages = CultureInfo.GetCultures(CultureTypes.AllCultures);

            var requestedCulture = context.Request.Headers.AcceptLanguage.FirstOrDefault();

            var cultureInfo = new CultureInfo("en");

            if (!string.IsNullOrWhiteSpace(requestedCulture) && suportedLanguages.Any(c => c.Name == requestedCulture))
            {
                cultureInfo = new CultureInfo(requestedCulture);
            }



            CultureInfo.CurrentCulture = cultureInfo;
            CultureInfo.CurrentUICulture = cultureInfo;

            await _next(context);
        }
    }
}

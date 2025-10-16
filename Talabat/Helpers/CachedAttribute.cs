using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Drawing;
using System.Text;
using Talabat.core.Services;

namespace Talabat.Helpers
{
    public class CachedAttribute : Attribute, IAsyncActionFilter
    {
        private readonly int _expireTimeInSecond;

        public CachedAttribute(int ExpireTimeInSecond)
        {
            _expireTimeInSecond = ExpireTimeInSecond;
        }
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var CacheService = context.HttpContext.RequestServices.GetRequiredService<IResponseCasheService>();
            var CacheKey = GenerateCacheKeyFromRequest(context.HttpContext.Request);
           var CasheResponse = await CacheService.GetCacheResponse(CacheKey);
            if (!string.IsNullOrEmpty(CasheResponse))
            {
                var contextResult = new ContentResult
                {
                    Content = CasheResponse,
                    ContentType = "application/json",
                    StatusCode = 200
                };
                context.Result = contextResult;
                return;
            }
           var ExcutedEndPointContxet  =  await next.Invoke();
            if (ExcutedEndPointContxet.Result is OkObjectResult result)
            {
               await  CacheService.CacheResponseAsync(CacheKey, result.Value , TimeSpan.FromSeconds(_expireTimeInSecond));
            }

        }

        private string GenerateCacheKeyFromRequest(HttpRequest request)
        {


            var keyBuilder = new StringBuilder();

            keyBuilder.Append(request.Path);
            
            foreach (var (key , value) in request.Query.OrderBy(x=>x.Key))            {
                keyBuilder.Append($"|{key}-{value}");
                //api/products|Sort-Name|PageIndex-1|size-5

            }
            return keyBuilder.ToString();
        }
    }
}

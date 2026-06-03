using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using Services.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Attributes
{
    // "Infrastructure/Presentation/ProductsController.cs"
    internal class CacheAttribute(int durationInSec) : Attribute, IAsyncActionFilter
    { 
        // this function is called before the calling the endpoint
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var cacheService = context.HttpContext.RequestServices.GetRequiredService<IServiceManager>().CacheService;
            string cacheKey = GenerateKey(context.HttpContext.Request);
            var result = await cacheService.GetCacheValueAsync(cacheKey);
            
            if (!string.IsNullOrEmpty(result)) // result is cached >> don't execute end point
            {
                // return response
                context.Result = new ContentResult()
                {
                    ContentType = "application/json",
                    StatusCode = StatusCodes.Status200OK,
                    Content = result
                };
                return;
            }
            // Execute the endpoint
            var contextResult = await next.Invoke();
            if(contextResult.Result is OkObjectResult okObject) // cache result after calling the endpoint
            {
                await cacheService.SetCacheAsync(cacheKey, okObject.Value, TimeSpan.FromSeconds(durationInSec));
            }
        }
        private string GenerateKey(HttpRequest request)
        {
            // "api/Products?typeid=1&sort=pricedesc&pageindex=1" >>> "api/Products|typeid-1|sort-pricedesc|pageindex-1"
            var key = new StringBuilder();
            key.Append(request.Path);
            foreach(var item in request.Query.OrderBy(q => q.Key))
            {
                key.Append($"|{item.Key}-{item.Value}");
            }
            return key.ToString();
        }
    }
}

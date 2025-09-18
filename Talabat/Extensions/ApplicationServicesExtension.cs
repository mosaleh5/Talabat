using Microsoft.AspNetCore.Mvc;
using Talabat.core.Repository;
using Talabat.Errors;
using Talabat.Helpers;
using Talabat.Repository;

namespace Talabat.Extensions
{
    public static class ApplicationServicesExtension
    {
        public static void ApplicationServices(this IServiceCollection Services) 
        {
            Services.AddScoped<IBasketRepository, BasketRepository>();
            ;

            Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            // builder.Services.AddAutoMapper(M=> M.AddProfile(new MappingProfiles()));
            Services.AddAutoMapper(typeof(MappingProfiles));
            Services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = (actionContext) =>
                {
                    //ModelState => Dic[KeyValuePair]
                    //Key => Name Of param
                    //Value => Errors
                    var errors = actionContext.ModelState.Where(P => P.Value.Errors.Count > 0)
                                               .SelectMany(P => P.Value.Errors)
                                               .Select(E => E.ErrorMessage)
                                               .ToArray();
                    var ValidationErrorResponse = new ApiValidationErrorResponse()
                    {
                        Errors = errors
                    };
                    return new BadRequestObjectResult(ValidationErrorResponse);
                };
            });


        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Talabat.core.Repository;
using Talabat.core.Services;
using Talabat.Errors;
using Talabat.Helpers;
using Talabat.Repository;
using Talabat.Services;

namespace Microsoft.Extensions.DependencyInjection
{
    public static class ApplicationServicesExtension
    {
        public static IServiceCollection ApplicationServices(this IServiceCollection Services)
        {
            Services.AddScoped<IBasketRepository, BasketRepository>();
            Services.AddSingleton<IResponseCasheService, ResponseCacheService>();
            Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));          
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
            Services.AddScoped<IUnitOfWork, UnitOfWork>();
            Services.AddScoped<IOrderService, OrderService>();
            Services.AddScoped<IPaymentService, PaymentService>();
            Services.AddMapping();
            return Services;

        }
        public static IServiceCollection AddMapping(this IServiceCollection Services)
        {
            Services.AddAutoMapper(typeof(MappingProfiles));
            Services.AddAutoMapper(typeof(MappingIdentityProfiles));
            Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
            return Services;

        }
    }
}

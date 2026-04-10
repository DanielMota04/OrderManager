using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using OrderManager.Application.DTOs.Buyer.Request;
using OrderManager.Application.Interfaces.Services;
using OrderManager.Application.Services;
using OrderManager.Application.Validators.Buyer;

namespace OrderManager.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IBuyerService, BuyerService>();
            services.AddScoped<IValidator<CreateBuyerRequestDTO>, CreateBuyerRequestValidator>();
            return services;
        }
    }
}

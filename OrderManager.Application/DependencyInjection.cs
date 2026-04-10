using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using OrderManager.Application.DTOs.Buyer.Request;
using OrderManager.Application.DTOs.Order.Request;
using OrderManager.Application.DTOs.Product.Request;
using OrderManager.Application.Interfaces.Services;
using OrderManager.Application.Services;
using OrderManager.Application.Validators.Buyer;
using OrderManager.Application.Validators.Order;
using OrderManager.Application.Validators.Product;

namespace OrderManager.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IBuyerService, BuyerService>();
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IOrderService, OrderService>();

            services.AddScoped<IValidator<CreateBuyerRequestDTO>, CreateBuyerRequestValidator>();
            services.AddScoped<IValidator<CreateProductRequestDTO>, CreateProductRequestValidator>();
            services.AddScoped<IValidator<UpdateProductRequestDTO>, UpdateProductRequestValidator>();
            services.AddScoped<IValidator<CreateOrderRequestDTO>, CreateOrderRequestValidator>();
            services.AddScoped<IValidator<UpdateOrderRequestDTO>, UpdateOrderRequestValidator>();

            return services;
        }
    }
}

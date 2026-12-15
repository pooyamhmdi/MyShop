using System.Reflection;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using OnlineShop.Application.Common.Behaviors;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Common.Services;
using OnlineShop.Application.Features.V1.StoreFront.ProductsVariants.Queries.GetRelatedProducts.Services;

namespace OnlineShop.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(assembly));

        services.AddValidatorsFromAssembly(assembly);

        services.AddTransient(
            typeof(IPipelineBehavior<,>),
            typeof(ValidationBehavior<,>));

        services.AddScoped<IProductImageService, ProductImageService>();
        services.AddScoped<ProductSimilarityService>();

        return services;
    }
}
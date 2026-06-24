using FluentValidation;
using HotelTest.Application.Common.Behaviors;
using HotelTest.Application.Infrastructure;
using HotelTest.Application.Services;
using Mediator;
using Microsoft.Extensions.DependencyInjection;

namespace HotelTest.Application;

public static class ServiceExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(ServiceExtensions).Assembly);
        services.AddScoped<IHotelService, HotelService>();

        services.AddMediator(options => { options.ServiceLifetime = ServiceLifetime.Scoped; });

        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

        return services;
    }
}
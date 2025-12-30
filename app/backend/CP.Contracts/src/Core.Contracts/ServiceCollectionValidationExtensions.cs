using CP.Core.Contracts.Core;

using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace CP.Core.Contracts;

public static class ServiceCollectionValidationExtensions
{
    public static IServiceCollection AddModuleValidators(
        this IServiceCollection services,
        Assembly assembly)
    {

        var validatorTypes = assembly.GetTypes().Where(
            t => t.IsClass && !t.IsAbstract
            && t.GetInterfaces().Any(
                                    i => i.IsGenericType
                                    && i.GetGenericTypeDefinition() == typeof(IValidator<>))
            ).ToList();

        foreach (var validatorType in validatorTypes)
        {
            var validatorInterface = validatorType
                                    .GetInterfaces()
                                    .First(
                                            i => i.IsGenericType
                                            && i.GetGenericTypeDefinition() == typeof(IValidator<>)
                                    );
            services.AddScoped(validatorInterface, validatorType);
        }

        return services;
    }
}

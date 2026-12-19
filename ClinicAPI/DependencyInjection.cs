using ClinicAPI.Common.Authorization;
using Microsoft.AspNetCore.Authorization;

namespace ClinicAPI;

public static class DependencyInjection
{
    public static void AddApiLayerDependencies(this IServiceCollection serviceCollection)
    {
        // Adding custom authorization handler
        serviceCollection.AddSingleton<IAuthorizationHandler, PolicyHandler>();

        // Adding http context accessor
        serviceCollection.AddHttpContextAccessor();
    }
}
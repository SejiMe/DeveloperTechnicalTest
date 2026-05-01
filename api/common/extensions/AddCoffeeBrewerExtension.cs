using System;

namespace api.common.extensions;

public static class AddCoffeeBrewerExtension
{
    public static void AddCoffeeBrewer(this IServiceCollection services)
    {
        services.AddSingleton<IBrewedCoffee, BrewedCoffee>();
    }
}

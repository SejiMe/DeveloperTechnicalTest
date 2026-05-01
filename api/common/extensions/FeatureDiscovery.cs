using System;
using System.Reflection;

namespace api.common.extensions;

public static class FeatureDiscovery
{
     public static IServiceCollection DiscoverFeatures(this IServiceCollection services, Assembly? assembly = null)
    {
        assembly ??= Assembly.GetCallingAssembly();

        var featureTypes = assembly.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && typeof(IFeature).IsAssignableFrom(t));

        foreach (var featureType in featureTypes)
        {
            try
            {
                var feature = (IFeature)Activator.CreateInstance(featureType)!;
                feature.ConfigureServices(services);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to configure feature {featureType.Name}: {ex.Message}", ex);
            }
        }

        return services;
    }
}

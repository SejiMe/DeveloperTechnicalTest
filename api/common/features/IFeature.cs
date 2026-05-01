using System;

namespace api.common.features;

public interface IFeature
{
    void ConfigureServices(IServiceCollection services);
}

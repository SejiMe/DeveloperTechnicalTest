using System;

namespace api.common.features;

public interface IEndpoint
{
    void MapEndpoint(IEndpointRouteBuilder endpoint);
}

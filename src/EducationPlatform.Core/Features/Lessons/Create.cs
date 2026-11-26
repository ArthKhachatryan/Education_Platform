using EducationPlatform.Core.EndpointsSettings;

namespace EducationPlatform.Core.Features.Lessons;

public sealed class CreateEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/lessons", async (CreateHandler handler) =>
        {
            await handler.Handle();
        });
    }
}

public sealed class CreateHandler
{
    private readonly ILogger<CreateHandler> _logger;

    public CreateHandler(ILogger<CreateHandler> logger)
    {
        _logger = logger;
    }

    public async Task Handle()
    {
        _logger.LogInformation("Creating new lesson");
        await Task.Delay(500);
    }
}

// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using Azure.Mcp.Tools.HealthModels.Options.Model;
using Azure.Mcp.Tools.HealthModels.Services;

namespace Azure.Mcp.Tools.HealthModels.Commands.Model;

public sealed class HealthModelGetCommand(ILogger<HealthModelGetCommand> logger)
    : BaseHealthModelsCommand<HealthModelGetOptions>(logger)
{
    public override string Id => "b2c3d4e5-f6a7-8901-bcde-f12345678901";
    public override string Name => "get";
    public override string Description =>
        """
        Get details of an Azure Monitor health model including its configuration,
        discovery settings, identity, and provisioning state. Provides the full
        model definition for understanding the workload health structure.
        """;
    public override string Title => "Get Health Model";

    public override ToolMetadata Metadata => new()
    {
        Destructive = false, Idempotent = true, OpenWorld = false,
        ReadOnly = true, LocalRequired = false, Secret = false
    };

    public override async Task<CommandResponse> ExecuteAsync(
        CommandContext context, ParseResult parseResult, CancellationToken cancellationToken)
    {
        if (!Validate(parseResult.CommandResult, context.Response).IsValid)
            return context.Response;

        var options = BindOptions(parseResult);
        try
        {
            var service = context.GetService<IHealthModelsService>();
            var result = await service.GetHealthModelAsync(
                options.HealthModelName!, options.ResourceGroup!, options.Subscription!,
                options.Tenant, options.RetryPolicy, cancellationToken);
            context.Response.Results = ResponseResult.Create(result, HealthModelsJsonContext.Default.JsonNode);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error getting health model '{Model}'", options.HealthModelName);
            HandleException(context, ex);
        }
        return context.Response;
    }
}

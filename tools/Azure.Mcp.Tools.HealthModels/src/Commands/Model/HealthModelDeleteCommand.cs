// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System.Text.Json.Nodes;
using Azure.Mcp.Tools.HealthModels.Options.Model;
using Azure.Mcp.Tools.HealthModels.Services;

namespace Azure.Mcp.Tools.HealthModels.Commands.Model;

public sealed class HealthModelDeleteCommand(ILogger<HealthModelDeleteCommand> logger)
    : BaseHealthModelsCommand<HealthModelDeleteOptions>(logger)
{
    public override string Id => "d4e5f6a7-b8c9-0123-defa-234567890123";
    public override string Name => "delete";
    public override string Description =>
        """
        Delete an Azure Monitor health model. This permanently removes the health
        model and all its entities, relationships, signal definitions, and alert
        configurations. This is a long-running operation that cannot be undone.
        """;
    public override string Title => "Delete Health Model";

    public override ToolMetadata Metadata => new()
    {
        Destructive = true, Idempotent = true, OpenWorld = false,
        ReadOnly = false, LocalRequired = false, Secret = false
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
            await service.DeleteHealthModelAsync(
                options.HealthModelName!, options.ResourceGroup!, options.Subscription!,
                options.Tenant, options.RetryPolicy, cancellationToken);
            var result = new JsonObject { ["message"] = $"Health model '{options.HealthModelName}' deletion initiated." };
            context.Response.Results = ResponseResult.Create(result, HealthModelsJsonContext.Default.JsonNode);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error deleting health model '{Model}'", options.HealthModelName);
            HandleException(context, ex);
        }
        return context.Response;
    }
}

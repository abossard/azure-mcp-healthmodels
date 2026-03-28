// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System.Text.Json.Nodes;
using Azure.Mcp.Tools.HealthModels.Options;
using Azure.Mcp.Tools.HealthModels.Options.Entity;
using Azure.Mcp.Tools.HealthModels.Services;

namespace Azure.Mcp.Tools.HealthModels.Commands.Entity;

public sealed class EntityDeleteCommand(ILogger<EntityDeleteCommand> logger)
    : BaseHealthModelsCommand<EntityDeleteOptions>(logger)
{
    public override string Id => "b8c9d0e1-f2a3-4567-bcda-678901234567";
    public override string Name => "delete";
    public override string Description =>
        """
        Delete an entity from a health model. This removes the entity and
        all its signal assignments and relationships. Cannot be undone.
        """;
    public override string Title => "Delete Entity";

    public override ToolMetadata Metadata => new()
    {
        Destructive = true, Idempotent = true, OpenWorld = false,
        ReadOnly = false, LocalRequired = false, Secret = false
    };

    protected override void RegisterOptions(Command command)
    {
        base.RegisterOptions(command);
        command.Options.Add(HealthModelsOptionDefinitions.Entity.EntityName.AsRequired());
    }

    protected override EntityDeleteOptions BindOptions(ParseResult parseResult)
    {
        var options = base.BindOptions(parseResult);
        options.EntityName = parseResult.GetValueOrDefault<string>(HealthModelsOptionDefinitions.Entity.EntityText);
        return options;
    }

    public override async Task<CommandResponse> ExecuteAsync(
        CommandContext context, ParseResult parseResult, CancellationToken cancellationToken)
    {
        if (!Validate(parseResult.CommandResult, context.Response).IsValid)
            return context.Response;

        var options = BindOptions(parseResult);
        try
        {
            var service = context.GetService<IHealthModelsService>();
            await service.DeleteEntityAsync(
                options.EntityName!, options.HealthModelName!, options.ResourceGroup!,
                options.Subscription!, options.Tenant, options.RetryPolicy, cancellationToken);
            var result = new JsonObject { ["message"] = $"Entity '{options.EntityName}' deleted." };
            context.Response.Results = ResponseResult.Create(result, HealthModelsJsonContext.Default.JsonNode);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error deleting entity '{Entity}'", options.EntityName);
            HandleException(context, ex);
        }
        return context.Response;
    }
}

// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System.Text.Json.Nodes;
using Azure.Mcp.Tools.HealthModels.Options;
using Azure.Mcp.Tools.HealthModels.Options.Relationship;
using Azure.Mcp.Tools.HealthModels.Services;

namespace Azure.Mcp.Tools.HealthModels.Commands.Relationship;

public sealed class RelationshipDeleteCommand(ILogger<RelationshipDeleteCommand> logger)
    : BaseHealthModelsCommand<RelationshipDeleteOptions>(logger)
{
    public override string Id => "e1f2a3b4-c5d6-7890-eabc-901234567890";
    public override string Name => "delete";
    public override string Description => "Delete a relationship between two entities in a health model.";
    public override string Title => "Delete Relationship";

    public override ToolMetadata Metadata => new()
    {
        Destructive = true, Idempotent = true, OpenWorld = false,
        ReadOnly = false, LocalRequired = false, Secret = false
    };

    protected override void RegisterOptions(Command command)
    {
        base.RegisterOptions(command);
        command.Options.Add(HealthModelsOptionDefinitions.Relationship.RelationshipName.AsRequired());
    }

    protected override RelationshipDeleteOptions BindOptions(ParseResult parseResult)
    {
        var options = base.BindOptions(parseResult);
        options.RelationshipName = parseResult.GetValueOrDefault<string>(HealthModelsOptionDefinitions.Relationship.RelationshipText);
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
            await service.DeleteRelationshipAsync(
                options.RelationshipName!, options.HealthModelName!, options.ResourceGroup!,
                options.Subscription!, options.Tenant, options.RetryPolicy, cancellationToken);
            var result = new JsonObject { ["message"] = $"Relationship '{options.RelationshipName}' deleted." };
            context.Response.Results = ResponseResult.Create(result, HealthModelsJsonContext.Default.JsonNode);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error deleting relationship '{Rel}'", options.RelationshipName);
            HandleException(context, ex);
        }
        return context.Response;
    }
}

// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System.Text.Json.Nodes;
using Azure.Mcp.Tools.HealthModels.Options;
using Azure.Mcp.Tools.HealthModels.Options.Relationship;
using Azure.Mcp.Tools.HealthModels.Services;

namespace Azure.Mcp.Tools.HealthModels.Commands.Relationship;

public sealed class RelationshipCreateOrUpdateCommand(ILogger<RelationshipCreateOrUpdateCommand> logger)
    : BaseHealthModelsCommand<RelationshipCreateOrUpdateOptions>(logger)
{
    public override string Id => "d0e1f2a3-b4c5-6789-dabc-890123456789";
    public override string Name => "create-or-update";
    public override string Description =>
        """
        Create or update a parent-child relationship between two entities.
        Health state propagates from child to parent based on impact settings.
        For example: "Payment Flow" (parent) depends on "SQL Database" (child).
        """;
    public override string Title => "Create or Update Relationship";

    public override ToolMetadata Metadata => new()
    {
        Destructive = true, Idempotent = true, OpenWorld = false,
        ReadOnly = false, LocalRequired = false, Secret = false
    };

    protected override void RegisterOptions(Command command)
    {
        base.RegisterOptions(command);
        command.Options.Add(HealthModelsOptionDefinitions.Relationship.RelationshipName.AsRequired());
        command.Options.Add(HealthModelsOptionDefinitions.Relationship.ParentEntity.AsRequired());
        command.Options.Add(HealthModelsOptionDefinitions.Relationship.ChildEntity.AsRequired());
    }

    protected override RelationshipCreateOrUpdateOptions BindOptions(ParseResult parseResult)
    {
        var options = base.BindOptions(parseResult);
        options.RelationshipName = parseResult.GetValueOrDefault<string>(HealthModelsOptionDefinitions.Relationship.RelationshipText);
        options.ParentEntity = parseResult.GetValueOrDefault<string>(HealthModelsOptionDefinitions.Relationship.ParentEntityText);
        options.ChildEntity = parseResult.GetValueOrDefault<string>(HealthModelsOptionDefinitions.Relationship.ChildEntityText);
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
            var body = new JsonObject
            {
                ["properties"] = new JsonObject
                {
                    ["parentEntityName"] = options.ParentEntity,
                    ["childEntityName"] = options.ChildEntity
                }
            };

            var service = context.GetService<IHealthModelsService>();
            var result = await service.CreateOrUpdateRelationshipAsync(
                options.RelationshipName!, options.HealthModelName!, options.ResourceGroup!,
                options.Subscription!, body, options.Tenant, options.RetryPolicy, cancellationToken);
            context.Response.Results = ResponseResult.Create(result, HealthModelsJsonContext.Default.JsonNode);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error creating relationship '{Rel}'", options.RelationshipName);
            HandleException(context, ex);
        }
        return context.Response;
    }
}

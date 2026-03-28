// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using Azure.Mcp.Tools.HealthModels.Options;
using Azure.Mcp.Tools.HealthModels.Options.Relationship;
using Azure.Mcp.Tools.HealthModels.Services;

namespace Azure.Mcp.Tools.HealthModels.Commands.Relationship;

public sealed class RelationshipListCommand(ILogger<RelationshipListCommand> logger)
    : BaseHealthModelsCommand<RelationshipListOptions>(logger)
{
    public override string Id => "c9d0e1f2-a3b4-5678-cdab-789012345678";
    public override string Name => "list";
    public override string Description =>
        """
        List all relationships (parent-child dependencies) in a health model.
        Relationships define health propagation: when a child entity becomes
        unhealthy, it affects its parent. Supports --timestamp for point-in-time view.
        """;
    public override string Title => "List Relationships";

    public override ToolMetadata Metadata => new()
    {
        Destructive = false, Idempotent = true, OpenWorld = false,
        ReadOnly = true, LocalRequired = false, Secret = false
    };

    protected override void RegisterOptions(Command command)
    {
        base.RegisterOptions(command);
        command.Options.Add(HealthModelsOptionDefinitions.Common.Timestamp.AsOptional());
    }

    protected override RelationshipListOptions BindOptions(ParseResult parseResult)
    {
        var options = base.BindOptions(parseResult);
        options.Timestamp = parseResult.GetValueOrDefault<string>(HealthModelsOptionDefinitions.Common.TimestampText);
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
            var result = await service.ListRelationshipsAsync(
                options.HealthModelName!, options.ResourceGroup!, options.Subscription!,
                options.Timestamp, options.Tenant, options.RetryPolicy, cancellationToken);
            context.Response.Results = ResponseResult.Create(result, HealthModelsJsonContext.Default.JsonNode);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error listing relationships in '{Model}'", options.HealthModelName);
            HandleException(context, ex);
        }
        return context.Response;
    }
}

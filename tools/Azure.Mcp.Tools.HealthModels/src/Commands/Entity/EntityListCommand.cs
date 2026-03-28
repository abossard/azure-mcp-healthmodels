// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using Azure.Mcp.Tools.HealthModels.Options;
using Azure.Mcp.Tools.HealthModels.Options.Entity;
using Azure.Mcp.Tools.HealthModels.Services;

namespace Azure.Mcp.Tools.HealthModels.Commands.Entity;

public sealed class EntityListCommand(ILogger<EntityListCommand> logger)
    : BaseHealthModelsCommand<EntityListOptions>(logger)
{
    public override string Id => "e5f6a7b8-c9d0-1234-efab-345678901234";
    public override string Name => "list";
    public override string Description =>
        """
        List all entities in a health model including Azure resources, generic
        entities (business flows, tiers, regions), and the root entity. Supports
        point-in-time queries via --timestamp to see the model state at a specific time.
        """;
    public override string Title => "List Entities";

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

    protected override EntityListOptions BindOptions(ParseResult parseResult)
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
            var result = await service.ListEntitiesAsync(
                options.HealthModelName!, options.ResourceGroup!, options.Subscription!,
                options.Timestamp, options.Tenant, options.RetryPolicy, cancellationToken);
            context.Response.Results = ResponseResult.Create(result, HealthModelsJsonContext.Default.JsonNode);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error listing entities in '{Model}'", options.HealthModelName);
            HandleException(context, ex);
        }
        return context.Response;
    }
}

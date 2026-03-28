// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using Azure.Mcp.Tools.HealthModels.Options;
using Azure.Mcp.Tools.HealthModels.Options.Entity;
using Azure.Mcp.Tools.HealthModels.Services;

namespace Azure.Mcp.Tools.HealthModels.Commands.Entity;

public sealed class EntityGetCommand(ILogger<EntityGetCommand> logger)
    : BaseHealthModelsCommand<EntityGetOptions>(logger)
{
    public override string Id => "f6a7b8c9-d0e1-2345-fabc-456789012345";
    public override string Name => "get";
    public override string Description =>
        """
        Get details of a specific entity in a health model including its
        configuration (impact, health objective, labels, canvas position),
        signal assignments, alert configuration, and live health state with
        history from the dataplane API.
        """;
    public override string Title => "Get Entity";

    public override ToolMetadata Metadata => new()
    {
        Destructive = false, Idempotent = true, OpenWorld = false,
        ReadOnly = true, LocalRequired = false, Secret = false
    };

    protected override void RegisterOptions(Command command)
    {
        base.RegisterOptions(command);
        command.Options.Add(HealthModelsOptionDefinitions.Entity.EntityName.AsRequired());
    }

    protected override EntityGetOptions BindOptions(ParseResult parseResult)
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
            var result = await service.GetEntityAsync(
                options.EntityName!, options.HealthModelName!, options.ResourceGroup!,
                options.Subscription!, options.Tenant, options.RetryPolicy, cancellationToken);
            context.Response.Results = ResponseResult.Create(result, HealthModelsJsonContext.Default.JsonNode);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error getting entity '{Entity}' in '{Model}'", options.EntityName, options.HealthModelName);
            HandleException(context, ex);
        }
        return context.Response;
    }
}

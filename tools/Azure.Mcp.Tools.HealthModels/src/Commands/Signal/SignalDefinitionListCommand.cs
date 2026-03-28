// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using Azure.Mcp.Tools.HealthModels.Options;
using Azure.Mcp.Tools.HealthModels.Options.Signal;
using Azure.Mcp.Tools.HealthModels.Services;

namespace Azure.Mcp.Tools.HealthModels.Commands.Signal;

public sealed class SignalDefinitionListCommand(ILogger<SignalDefinitionListCommand> logger)
    : BaseHealthModelsCommand<SignalDefinitionListOptions>(logger)
{
    public override string Id => "f2a3b4c5-d6e7-8901-fabc-012345678901";
    public override string Name => "list";
    public override string Description =>
        """
        List all signal definitions in a health model. Signals are metric,
        KQL, or PromQL queries with thresholds that determine entity health states.
        Shows signal type, thresholds, and entity assignments.
        """;
    public override string Title => "List Signal Definitions";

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

    protected override SignalDefinitionListOptions BindOptions(ParseResult parseResult)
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
            var result = await service.ListSignalDefinitionsAsync(
                options.HealthModelName!, options.ResourceGroup!, options.Subscription!,
                options.Timestamp, options.Tenant, options.RetryPolicy, cancellationToken);
            context.Response.Results = ResponseResult.Create(result, HealthModelsJsonContext.Default.JsonNode);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error listing signal definitions in '{Model}'", options.HealthModelName);
            HandleException(context, ex);
        }
        return context.Response;
    }
}

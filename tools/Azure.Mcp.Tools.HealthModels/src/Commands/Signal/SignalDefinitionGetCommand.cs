// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using Azure.Mcp.Tools.HealthModels.Options;
using Azure.Mcp.Tools.HealthModels.Options.Signal;
using Azure.Mcp.Tools.HealthModels.Services;

namespace Azure.Mcp.Tools.HealthModels.Commands.Signal;

public sealed class SignalDefinitionGetCommand(ILogger<SignalDefinitionGetCommand> logger)
    : BaseHealthModelsCommand<SignalDefinitionGetOptions>(logger)
{
    public override string Id => "a3b4c5d6-e7f8-9012-abcd-123456789abc";
    public override string Name => "get";
    public override string Description => "Get details of a specific signal definition including thresholds, metric/query config, and entity assignments.";
    public override string Title => "Get Signal Definition";

    public override ToolMetadata Metadata => new()
    {
        Destructive = false, Idempotent = true, OpenWorld = false,
        ReadOnly = true, LocalRequired = false, Secret = false
    };

    protected override void RegisterOptions(Command command)
    {
        base.RegisterOptions(command);
        command.Options.Add(HealthModelsOptionDefinitions.Signal.SignalDefinitionName.AsRequired());
    }

    protected override SignalDefinitionGetOptions BindOptions(ParseResult parseResult)
    {
        var options = base.BindOptions(parseResult);
        options.SignalDefinitionName = parseResult.GetValueOrDefault<string>(HealthModelsOptionDefinitions.Signal.SignalDefinitionText);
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
            var result = await service.GetSignalDefinitionAsync(
                options.SignalDefinitionName!, options.HealthModelName!, options.ResourceGroup!,
                options.Subscription!, options.Tenant, options.RetryPolicy, cancellationToken);
            context.Response.Results = ResponseResult.Create(result, HealthModelsJsonContext.Default.JsonNode);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error getting signal definition '{Signal}'", options.SignalDefinitionName);
            HandleException(context, ex);
        }
        return context.Response;
    }
}

// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System.Text.Json.Nodes;
using Azure.Mcp.Tools.HealthModels.Options;
using Azure.Mcp.Tools.HealthModels.Options.Signal;
using Azure.Mcp.Tools.HealthModels.Services;

namespace Azure.Mcp.Tools.HealthModels.Commands.Signal;

public sealed class SignalDefinitionDeleteCommand(ILogger<SignalDefinitionDeleteCommand> logger)
    : BaseHealthModelsCommand<SignalDefinitionDeleteOptions>(logger)
{
    public override string Id => "c5d6e7f8-a9b0-1234-cdab-345678901cde";
    public override string Name => "delete";
    public override string Description => "Delete a signal definition from a health model.";
    public override string Title => "Delete Signal Definition";

    public override ToolMetadata Metadata => new()
    {
        Destructive = true, Idempotent = true, OpenWorld = false,
        ReadOnly = false, LocalRequired = false, Secret = false
    };

    protected override void RegisterOptions(Command command)
    {
        base.RegisterOptions(command);
        command.Options.Add(HealthModelsOptionDefinitions.Signal.SignalDefinitionName.AsRequired());
    }

    protected override SignalDefinitionDeleteOptions BindOptions(ParseResult parseResult)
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
            await service.DeleteSignalDefinitionAsync(
                options.SignalDefinitionName!, options.HealthModelName!, options.ResourceGroup!,
                options.Subscription!, options.Tenant, options.RetryPolicy, cancellationToken);
            var result = new JsonObject { ["message"] = $"Signal definition '{options.SignalDefinitionName}' deleted." };
            context.Response.Results = ResponseResult.Create(result, HealthModelsJsonContext.Default.JsonNode);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error deleting signal definition '{Signal}'", options.SignalDefinitionName);
            HandleException(context, ex);
        }
        return context.Response;
    }
}

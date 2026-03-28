// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System.Text.Json.Nodes;
using Azure.Mcp.Tools.HealthModels.Options;
using Azure.Mcp.Tools.HealthModels.Options.Signal;
using Azure.Mcp.Tools.HealthModels.Services;

namespace Azure.Mcp.Tools.HealthModels.Commands.Signal;

public sealed class SignalDefinitionCreateOrUpdateCommand(ILogger<SignalDefinitionCreateOrUpdateCommand> logger)
    : BaseHealthModelsCommand<SignalDefinitionCreateOrUpdateOptions>(logger)
{
    public override string Id => "b4c5d6e7-f8a9-0123-bcda-234567890bcd";
    public override string Name => "create-or-update";
    public override string Description =>
        """
        Create or update a signal definition. Signals determine entity health by
        comparing metric values or query results against thresholds.
        Signal types: AzureResource (platform metrics), LogAnalytics (KQL),
        AzureMonitorWorkspace (PromQL).
        """;
    public override string Title => "Create or Update Signal Definition";

    public override ToolMetadata Metadata => new()
    {
        Destructive = true, Idempotent = true, OpenWorld = false,
        ReadOnly = false, LocalRequired = false, Secret = false
    };

    protected override void RegisterOptions(Command command)
    {
        base.RegisterOptions(command);
        command.Options.Add(HealthModelsOptionDefinitions.Signal.SignalDefinitionName.AsRequired());
        command.Options.Add(HealthModelsOptionDefinitions.Signal.SignalType.AsRequired());
        command.Options.Add(HealthModelsOptionDefinitions.Signal.UnhealthyThreshold.AsRequired());
        command.Options.Add(HealthModelsOptionDefinitions.Signal.ThresholdOperator.AsRequired());
        command.Options.Add(HealthModelsOptionDefinitions.Signal.MetricNamespace.AsOptional());
        command.Options.Add(HealthModelsOptionDefinitions.Signal.Metric.AsOptional());
        command.Options.Add(HealthModelsOptionDefinitions.Signal.Aggregation.AsOptional());
        command.Options.Add(HealthModelsOptionDefinitions.Signal.TimeGrain.AsOptional());
        command.Options.Add(HealthModelsOptionDefinitions.Signal.RefreshInterval.AsOptional());
        command.Options.Add(HealthModelsOptionDefinitions.Signal.DegradedThreshold.AsOptional());
        command.Options.Add(HealthModelsOptionDefinitions.Signal.Query.AsOptional());
        command.Options.Add(HealthModelsOptionDefinitions.Signal.WorkspaceId.AsOptional());
    }

    protected override SignalDefinitionCreateOrUpdateOptions BindOptions(ParseResult parseResult)
    {
        var options = base.BindOptions(parseResult);
        options.SignalDefinitionName = parseResult.GetValueOrDefault<string>(HealthModelsOptionDefinitions.Signal.SignalDefinitionText);
        options.SignalType = parseResult.GetValueOrDefault<string>(HealthModelsOptionDefinitions.Signal.SignalTypeText);
        options.MetricNamespace = parseResult.GetValueOrDefault<string>(HealthModelsOptionDefinitions.Signal.MetricNamespaceText);
        options.Metric = parseResult.GetValueOrDefault<string>(HealthModelsOptionDefinitions.Signal.MetricText);
        options.Aggregation = parseResult.GetValueOrDefault<string>(HealthModelsOptionDefinitions.Signal.AggregationText);
        options.TimeGrain = parseResult.GetValueOrDefault<string>(HealthModelsOptionDefinitions.Signal.TimeGrainText);
        options.RefreshInterval = parseResult.GetValueOrDefault<string>(HealthModelsOptionDefinitions.Signal.RefreshIntervalText);
        options.DegradedThreshold = parseResult.GetValueOrDefault<double?>(HealthModelsOptionDefinitions.Signal.DegradedThresholdText);
        options.UnhealthyThreshold = parseResult.GetValueOrDefault<double?>(HealthModelsOptionDefinitions.Signal.UnhealthyThresholdText);
        options.ThresholdOperator = parseResult.GetValueOrDefault<string>(HealthModelsOptionDefinitions.Signal.ThresholdOperatorText);
        options.Query = parseResult.GetValueOrDefault<string>(HealthModelsOptionDefinitions.Signal.QueryText);
        options.WorkspaceId = parseResult.GetValueOrDefault<string>(HealthModelsOptionDefinitions.Signal.WorkspaceIdText);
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
            var body = BuildSignalBody(options);
            var service = context.GetService<IHealthModelsService>();
            var result = await service.CreateOrUpdateSignalDefinitionAsync(
                options.SignalDefinitionName!, options.HealthModelName!, options.ResourceGroup!,
                options.Subscription!, body, options.Tenant, options.RetryPolicy, cancellationToken);
            context.Response.Results = ResponseResult.Create(result, HealthModelsJsonContext.Default.JsonNode);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error creating signal '{Signal}'", options.SignalDefinitionName);
            HandleException(context, ex);
        }
        return context.Response;
    }

    private static JsonNode BuildSignalBody(SignalDefinitionCreateOrUpdateOptions options)
    {
        var properties = new JsonObject
        {
            ["signalType"] = options.SignalType
        };

        if (options.UnhealthyThreshold.HasValue)
        {
            var unhealthyThreshold = new JsonObject
            {
                ["value"] = options.UnhealthyThreshold.Value,
                ["operator"] = options.ThresholdOperator
            };
            properties["unhealthyThreshold"] = unhealthyThreshold;
        }

        if (options.DegradedThreshold.HasValue)
        {
            var degradedThreshold = new JsonObject
            {
                ["value"] = options.DegradedThreshold.Value,
                ["operator"] = options.ThresholdOperator
            };
            properties["degradedThreshold"] = degradedThreshold;
        }

        if (!string.IsNullOrEmpty(options.MetricNamespace))
            properties["metricNamespace"] = options.MetricNamespace;
        if (!string.IsNullOrEmpty(options.Metric))
            properties["metric"] = options.Metric;
        if (!string.IsNullOrEmpty(options.Aggregation))
            properties["aggregationType"] = options.Aggregation;
        if (!string.IsNullOrEmpty(options.TimeGrain))
            properties["timeGrain"] = options.TimeGrain;
        if (!string.IsNullOrEmpty(options.RefreshInterval))
            properties["refreshInterval"] = options.RefreshInterval;
        if (!string.IsNullOrEmpty(options.Query))
            properties["query"] = options.Query;
        if (!string.IsNullOrEmpty(options.WorkspaceId))
            properties["workspaceId"] = options.WorkspaceId;

        return new JsonObject { ["properties"] = properties };
    }
}

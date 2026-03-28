// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System.Text.Json.Nodes;
using Azure.Mcp.Tools.HealthModels.Options;
using Azure.Mcp.Tools.HealthModels.Options.Entity;
using Azure.Mcp.Tools.HealthModels.Services;

namespace Azure.Mcp.Tools.HealthModels.Commands.Entity;

public sealed class EntityCreateOrUpdateCommand(ILogger<EntityCreateOrUpdateCommand> logger)
    : BaseHealthModelsCommand<EntityCreateOrUpdateOptions>(logger)
{
    public override string Id => "a7b8c9d0-e1f2-3456-abcd-567890123456";
    public override string Name => "create-or-update";
    public override string Description =>
        """
        Create or update an entity in a health model. Use this to add generic
        entities representing business flows, architectural tiers, or regions.
        Also use to update entity properties like impact (Standard/Limited/Suppressed),
        health objective (target uptime %), labels, canvas position, and alert config.
        """;
    public override string Title => "Create or Update Entity";

    public override ToolMetadata Metadata => new()
    {
        Destructive = true, Idempotent = true, OpenWorld = false,
        ReadOnly = false, LocalRequired = false, Secret = false
    };

    protected override void RegisterOptions(Command command)
    {
        base.RegisterOptions(command);
        command.Options.Add(HealthModelsOptionDefinitions.Entity.EntityName.AsRequired());
        command.Options.Add(HealthModelsOptionDefinitions.Entity.DisplayName.AsOptional());
        command.Options.Add(HealthModelsOptionDefinitions.Entity.Impact.AsOptional());
        command.Options.Add(HealthModelsOptionDefinitions.Entity.HealthObjective.AsOptional());
        command.Options.Add(HealthModelsOptionDefinitions.Entity.Labels.AsOptional());
        command.Options.Add(HealthModelsOptionDefinitions.Entity.CanvasX.AsOptional());
        command.Options.Add(HealthModelsOptionDefinitions.Entity.CanvasY.AsOptional());
        command.Options.Add(HealthModelsOptionDefinitions.Alert.DegradedAlertSeverity.AsOptional());
        command.Options.Add(HealthModelsOptionDefinitions.Alert.UnhealthyAlertSeverity.AsOptional());
        command.Options.Add(HealthModelsOptionDefinitions.Alert.ActionGroup.AsOptional());
    }

    protected override EntityCreateOrUpdateOptions BindOptions(ParseResult parseResult)
    {
        var options = base.BindOptions(parseResult);
        options.EntityName = parseResult.GetValueOrDefault<string>(HealthModelsOptionDefinitions.Entity.EntityText);
        options.DisplayName = parseResult.GetValueOrDefault<string>(HealthModelsOptionDefinitions.Entity.DisplayNameText);
        options.Impact = parseResult.GetValueOrDefault<string>(HealthModelsOptionDefinitions.Entity.ImpactText);
        options.HealthObjective = parseResult.GetValueOrDefault<double?>(HealthModelsOptionDefinitions.Entity.HealthObjectiveText);
        options.Labels = parseResult.GetValueOrDefault<string>(HealthModelsOptionDefinitions.Entity.LabelsText);
        options.CanvasX = parseResult.GetValueOrDefault<double?>(HealthModelsOptionDefinitions.Entity.CanvasXText);
        options.CanvasY = parseResult.GetValueOrDefault<double?>(HealthModelsOptionDefinitions.Entity.CanvasYText);
        options.DegradedAlertSeverity = parseResult.GetValueOrDefault<string>(HealthModelsOptionDefinitions.Alert.DegradedAlertSeverityText);
        options.UnhealthyAlertSeverity = parseResult.GetValueOrDefault<string>(HealthModelsOptionDefinitions.Alert.UnhealthyAlertSeverityText);
        options.ActionGroups = parseResult.GetValueOrDefault<string[]>(HealthModelsOptionDefinitions.Alert.ActionGroupText);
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
            var body = BuildEntityBody(options);
            var service = context.GetService<IHealthModelsService>();
            var result = await service.CreateOrUpdateEntityAsync(
                options.EntityName!, options.HealthModelName!, options.ResourceGroup!,
                options.Subscription!, body, options.Tenant, options.RetryPolicy, cancellationToken);
            context.Response.Results = ResponseResult.Create(result, HealthModelsJsonContext.Default.JsonNode);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error creating/updating entity '{Entity}' in '{Model}'", options.EntityName, options.HealthModelName);
            HandleException(context, ex);
        }
        return context.Response;
    }

    private static JsonNode BuildEntityBody(EntityCreateOrUpdateOptions options)
    {
        var properties = new JsonObject();

        if (!string.IsNullOrEmpty(options.DisplayName))
            properties["displayName"] = options.DisplayName;
        if (!string.IsNullOrEmpty(options.Impact))
            properties["impact"] = options.Impact;
        if (options.HealthObjective.HasValue)
            properties["healthObjective"] = options.HealthObjective.Value;
        if (options.CanvasX.HasValue || options.CanvasY.HasValue)
        {
            properties["canvasPosition"] = new JsonObject
            {
                ["x"] = options.CanvasX ?? 0,
                ["y"] = options.CanvasY ?? 0
            };
        }

        if (!string.IsNullOrEmpty(options.Labels))
        {
            var labelsObj = new JsonObject();
            foreach (var pair in options.Labels.Split(',', StringSplitOptions.RemoveEmptyEntries))
            {
                var kv = pair.Split('=', 2);
                if (kv.Length == 2)
                    labelsObj[kv[0].Trim()] = kv[1].Trim();
            }

            properties["labels"] = labelsObj;
        }

        if (!string.IsNullOrEmpty(options.DegradedAlertSeverity) || !string.IsNullOrEmpty(options.UnhealthyAlertSeverity))
        {
            var alerts = new JsonObject();
            if (!string.IsNullOrEmpty(options.DegradedAlertSeverity))
            {
                var degradedAlert = new JsonObject { ["severity"] = options.DegradedAlertSeverity };
                if (options.ActionGroups?.Length > 0)
                {
                    var actionIds = new JsonArray();
                    foreach (var ag in options.ActionGroups)
                        actionIds.Add((JsonNode?)ag);
                    degradedAlert["actionGroupIds"] = actionIds;
                }

                alerts["degraded"] = degradedAlert;
            }

            if (!string.IsNullOrEmpty(options.UnhealthyAlertSeverity))
            {
                var unhealthyAlert = new JsonObject { ["severity"] = options.UnhealthyAlertSeverity };
                if (options.ActionGroups?.Length > 0)
                {
                    var actionIds = new JsonArray();
                    foreach (var ag in options.ActionGroups)
                        actionIds.Add((JsonNode?)ag);
                    unhealthyAlert["actionGroupIds"] = actionIds;
                }

                alerts["unhealthy"] = unhealthyAlert;
            }

            properties["alertConfiguration"] = alerts;
        }

        return new JsonObject { ["properties"] = properties };
    }
}

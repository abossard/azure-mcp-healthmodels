// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using Azure.Mcp.Tools.HealthModels.Options;
using Azure.Mcp.Tools.HealthModels.Options.Model;
using Azure.Mcp.Tools.HealthModels.Services;

namespace Azure.Mcp.Tools.HealthModels.Commands.Model;

public sealed class HealthModelCreateCommand(ILogger<HealthModelCreateCommand> logger)
    : SubscriptionCommand<HealthModelCreateOptions>
{
    public override string Id => "c3d4e5f6-a7b8-9012-cdef-123456789012";
    public override string Name => "create";
    public override string Description =>
        """
        Create a new Azure Monitor health model. A health model tracks workload
        health by combining monitoring signals with business context. Requires
        a Service Group (--discovery-scope) from which entities are discovered.
        This is a long-running operation.
        """;
    public override string Title => "Create Health Model";

    public override ToolMetadata Metadata => new()
    {
        Destructive = true, Idempotent = false, OpenWorld = false,
        ReadOnly = false, LocalRequired = false, Secret = false
    };

    protected override void RegisterOptions(Command command)
    {
        base.RegisterOptions(command);
        command.Options.Add(OptionDefinitions.Common.ResourceGroup.AsRequired());
        command.Options.Add(HealthModelsOptionDefinitions.Model.HealthModel.AsRequired());
        command.Options.Add(HealthModelsOptionDefinitions.Model.Location.AsRequired());
        command.Options.Add(HealthModelsOptionDefinitions.Model.DiscoveryScope.AsRequired());
        command.Options.Add(HealthModelsOptionDefinitions.Model.AddRecommendedSignals.AsRequired());
        command.Options.Add(HealthModelsOptionDefinitions.Model.IdentityType.AsOptional());
    }

    protected override HealthModelCreateOptions BindOptions(ParseResult parseResult)
    {
        var options = base.BindOptions(parseResult);
        options.ResourceGroup = parseResult.GetValueOrDefault<string>(OptionDefinitions.Common.ResourceGroup.Name);
        options.HealthModelName = parseResult.GetValueOrDefault<string>(HealthModelsOptionDefinitions.Model.HealthModelText);
        options.Location = parseResult.GetValueOrDefault<string>(HealthModelsOptionDefinitions.Model.LocationText);
        options.DiscoveryScope = parseResult.GetValueOrDefault<string>(HealthModelsOptionDefinitions.Model.DiscoveryScopeText);
        options.AddRecommendedSignals = parseResult.GetValueOrDefault<string>(HealthModelsOptionDefinitions.Model.AddRecommendedSignalsText);
        options.IdentityType = parseResult.GetValueOrDefault<string>(HealthModelsOptionDefinitions.Model.IdentityTypeText);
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
            var result = await service.CreateHealthModelAsync(
                options.HealthModelName!, options.ResourceGroup!, options.Subscription!,
                options.Location!, options.DiscoveryScope!, options.AddRecommendedSignals!,
                options.IdentityType, options.Tenant, options.RetryPolicy, cancellationToken);
            context.Response.Results = ResponseResult.Create(result, HealthModelsJsonContext.Default.JsonNode);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error creating health model '{Model}'", options.HealthModelName);
            HandleException(context, ex);
        }
        return context.Response;
    }
}

// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using Azure.Mcp.Tools.HealthModels.Options.Model;
using Azure.Mcp.Tools.HealthModels.Services;

namespace Azure.Mcp.Tools.HealthModels.Commands.Model;

/// <summary>
/// List health models in a subscription or resource group.
/// </summary>
public sealed class HealthModelListCommand(ILogger<HealthModelListCommand> logger)
    : SubscriptionCommand<HealthModelListOptions>
{
    public override string Id => "a1b2c3d4-e5f6-7890-abcd-ef1234567890";
    public override string Name => "list";
    public override string Description =>
        """
        List Azure Monitor health models in a subscription or resource group.
        Health models track the health of your Azure workloads by combining
        monitoring signals with business context. Use --resource-group to
        scope the list to a specific resource group.
        """;
    public override string Title => "List Health Models";

    public override ToolMetadata Metadata => new()
    {
        Destructive = false,
        Idempotent = true,
        OpenWorld = false,
        ReadOnly = true,
        LocalRequired = false,
        Secret = false
    };

    protected override void RegisterOptions(Command command)
    {
        base.RegisterOptions(command);
        command.Options.Add(OptionDefinitions.Common.ResourceGroup.AsOptional());
    }

    protected override HealthModelListOptions BindOptions(ParseResult parseResult)
    {
        var options = base.BindOptions(parseResult);
        options.ResourceGroup = parseResult.GetValueOrDefault<string>(OptionDefinitions.Common.ResourceGroup.Name);
        return options;
    }

    public override async Task<CommandResponse> ExecuteAsync(
        CommandContext context, ParseResult parseResult, CancellationToken cancellationToken)
    {
        if (!Validate(parseResult.CommandResult, context.Response).IsValid)
        {
            return context.Response;
        }

        var options = BindOptions(parseResult);

        try
        {
            var service = context.GetService<IHealthModelsService>();
            var result = await service.ListHealthModelsAsync(
                options.Subscription!,
                options.ResourceGroup,
                options.Tenant,
                options.RetryPolicy,
                cancellationToken);

            context.Response.Results = ResponseResult.Create(result, HealthModelsJsonContext.Default.JsonNode);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error listing health models. Subscription: {Subscription}", options.Subscription);
            HandleException(context, ex);
        }

        return context.Response;
    }
}

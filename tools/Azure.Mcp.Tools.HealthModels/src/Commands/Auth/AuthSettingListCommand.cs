// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using Azure.Mcp.Tools.HealthModels.Options.Auth;
using Azure.Mcp.Tools.HealthModels.Services;

namespace Azure.Mcp.Tools.HealthModels.Commands.Auth;

public sealed class AuthSettingListCommand(ILogger<AuthSettingListCommand> logger)
    : BaseHealthModelsCommand<AuthSettingListOptions>(logger)
{
    public override string Id => "d6e7f8a9-b0c1-2345-deab-456789012def";
    public override string Name => "list";
    public override string Description =>
        """
        List authentication settings for a health model. Authentication settings
        define which managed identities are used by entities to access telemetry
        data from Azure resources.
        """;
    public override string Title => "List Authentication Settings";

    public override ToolMetadata Metadata => new()
    {
        Destructive = false, Idempotent = true, OpenWorld = false,
        ReadOnly = true, LocalRequired = false, Secret = false
    };

    public override async Task<CommandResponse> ExecuteAsync(
        CommandContext context, ParseResult parseResult, CancellationToken cancellationToken)
    {
        if (!Validate(parseResult.CommandResult, context.Response).IsValid)
            return context.Response;

        var options = BindOptions(parseResult);
        try
        {
            var service = context.GetService<IHealthModelsService>();
            var result = await service.ListAuthenticationSettingsAsync(
                options.HealthModelName!, options.ResourceGroup!, options.Subscription!,
                options.Tenant, options.RetryPolicy, cancellationToken);
            context.Response.Results = ResponseResult.Create(result, HealthModelsJsonContext.Default.JsonNode);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error listing auth settings in '{Model}'", options.HealthModelName);
            HandleException(context, ex);
        }
        return context.Response;
    }
}

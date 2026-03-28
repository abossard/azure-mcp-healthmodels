// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System.Text.Json.Nodes;
using Azure.Mcp.Tools.HealthModels.Options;
using Azure.Mcp.Tools.HealthModels.Options.Auth;
using Azure.Mcp.Tools.HealthModels.Services;

namespace Azure.Mcp.Tools.HealthModels.Commands.Auth;

public sealed class AuthSettingCreateOrUpdateCommand(ILogger<AuthSettingCreateOrUpdateCommand> logger)
    : BaseHealthModelsCommand<AuthSettingCreateOrUpdateOptions>(logger)
{
    public override string Id => "e7f8a9b0-c1d2-3456-efab-567890123efa";
    public override string Name => "create-or-update";
    public override string Description =>
        """
        Create or update an authentication setting for a health model. Use this when
        different entities need different managed identities to access their telemetry data.
        """;
    public override string Title => "Create or Update Authentication Setting";

    public override ToolMetadata Metadata => new()
    {
        Destructive = true, Idempotent = true, OpenWorld = false,
        ReadOnly = false, LocalRequired = false, Secret = false
    };

    protected override void RegisterOptions(Command command)
    {
        base.RegisterOptions(command);
        command.Options.Add(HealthModelsOptionDefinitions.Auth.AuthSettingName.AsRequired());
        command.Options.Add(HealthModelsOptionDefinitions.Auth.IdentityResourceId.AsRequired());
    }

    protected override AuthSettingCreateOrUpdateOptions BindOptions(ParseResult parseResult)
    {
        var options = base.BindOptions(parseResult);
        options.AuthSettingName = parseResult.GetValueOrDefault<string>(HealthModelsOptionDefinitions.Auth.AuthSettingText);
        options.IdentityResourceId = parseResult.GetValueOrDefault<string>(HealthModelsOptionDefinitions.Auth.IdentityResourceIdText);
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
            var body = new JsonObject
            {
                ["properties"] = new JsonObject
                {
                    ["kind"] = "ManagedIdentity",
                    ["managedIdentityResourceId"] = options.IdentityResourceId
                }
            };

            var service = context.GetService<IHealthModelsService>();
            var result = await service.CreateOrUpdateAuthenticationSettingAsync(
                options.AuthSettingName!, options.HealthModelName!, options.ResourceGroup!,
                options.Subscription!, body, options.Tenant, options.RetryPolicy, cancellationToken);
            context.Response.Results = ResponseResult.Create(result, HealthModelsJsonContext.Default.JsonNode);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error creating auth setting '{Auth}'", options.AuthSettingName);
            HandleException(context, ex);
        }
        return context.Response;
    }
}

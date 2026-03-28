// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System.Diagnostics.CodeAnalysis;
using System.Net;
using Azure.Mcp.Core.Commands;
using Azure.Mcp.Tools.HealthModels.Options;

namespace Azure.Mcp.Tools.HealthModels.Commands;

/// <summary>
/// Base command for all health model operations requiring subscription, resource group, and health model name.
/// </summary>
public abstract class BaseHealthModelsCommand<
    [DynamicallyAccessedMembers(TrimAnnotations.CommandAnnotations)] TOptions>(ILogger logger)
    : SubscriptionCommand<TOptions>
    where TOptions : BaseHealthModelsOptions, new()
{
    protected readonly ILogger Logger = logger;

    protected override void RegisterOptions(Command command)
    {
        base.RegisterOptions(command);
        command.Options.Add(OptionDefinitions.Common.ResourceGroup.AsRequired());
        command.Options.Add(HealthModelsOptionDefinitions.Model.HealthModel.AsRequired());
    }

    protected override TOptions BindOptions(ParseResult parseResult)
    {
        var options = base.BindOptions(parseResult);
        options.ResourceGroup ??= parseResult.GetValueOrDefault<string>(OptionDefinitions.Common.ResourceGroup.Name);
        options.HealthModelName = parseResult.GetValueOrDefault<string>(HealthModelsOptionDefinitions.Model.HealthModelText);
        return options;
    }

    protected override string GetErrorMessage(Exception ex) => ex switch
    {
        KeyNotFoundException => "Health model or resource not found. Verify the health model name, entity, and resource group.",
        ArgumentException argEx => $"Invalid argument: {argEx.Message}",
        HttpRequestException httpEx => $"Azure API request failed: {httpEx.Message}",
        _ => base.GetErrorMessage(ex)
    };

    protected override HttpStatusCode GetStatusCode(Exception ex) => ex switch
    {
        KeyNotFoundException => HttpStatusCode.NotFound,
        ArgumentException => HttpStatusCode.BadRequest,
        HttpRequestException => HttpStatusCode.BadGateway,
        _ => base.GetStatusCode(ex)
    };
}

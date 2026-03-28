// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using Azure.Mcp.Core.Options;

namespace Azure.Mcp.Tools.HealthModels.Options;

/// <summary>
/// Base options for all health model commands requiring subscription, resource group, and health model name.
/// </summary>
public class BaseHealthModelsOptions : SubscriptionOptions
{
    public string? HealthModelName { get; set; }
}

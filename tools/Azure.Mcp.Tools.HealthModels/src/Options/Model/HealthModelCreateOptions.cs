// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using Azure.Mcp.Core.Options;

namespace Azure.Mcp.Tools.HealthModels.Options.Model;

public class HealthModelCreateOptions : SubscriptionOptions
{
    public string? HealthModelName { get; set; }
    public string? Location { get; set; }
    public string? DiscoveryScope { get; set; }
    public string? AddRecommendedSignals { get; set; }
    public string? IdentityType { get; set; }
}

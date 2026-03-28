// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System.Text.Json.Nodes;

namespace Azure.Mcp.Tools.HealthModels.Models;

/// <summary>
/// Represents an Azure Monitor Health Model resource.
/// </summary>
public sealed class HealthModelInfo
{
    public string? Name { get; set; }
    public string? Id { get; set; }
    public string? Location { get; set; }
    public string? ProvisioningState { get; set; }
    public string? DataplaneEndpoint { get; set; }
    public string? DiscoveryScope { get; set; }
    public string? AddRecommendedSignals { get; set; }
    public string? IdentityType { get; set; }
    public IReadOnlyDictionary<string, string>? Tags { get; set; }
}

/// <summary>
/// Represents an entity in a health model.
/// </summary>
public sealed class EntityInfo
{
    public string? Name { get; set; }
    public string? DisplayName { get; set; }
    public string? Kind { get; set; }
    public string? Impact { get; set; }
    public double? HealthObjective { get; set; }
    public CanvasPosition? CanvasPosition { get; set; }
    public IReadOnlyDictionary<string, string>? Labels { get; set; }
    public string? AuthenticationSettingName { get; set; }
    public AlertConfiguration? DegradedAlertConfiguration { get; set; }
    public AlertConfiguration? UnhealthyAlertConfiguration { get; set; }
}

/// <summary>
/// Represents a relationship (dependency) between two entities.
/// </summary>
public sealed class RelationshipInfo
{
    public string? Name { get; set; }
    public string? ParentEntityName { get; set; }
    public string? ChildEntityName { get; set; }
}

/// <summary>
/// Represents a signal definition in a health model.
/// </summary>
public sealed class SignalDefinitionInfo
{
    public string? Name { get; set; }
    public string? DisplayName { get; set; }
    public string? SignalType { get; set; }
    public string? MetricNamespace { get; set; }
    public string? Metric { get; set; }
    public string? AggregationType { get; set; }
    public string? TimeGrain { get; set; }
    public string? RefreshInterval { get; set; }
    public double? DegradedThreshold { get; set; }
    public double? UnhealthyThreshold { get; set; }
    public string? ThresholdOperator { get; set; }
    public string? Query { get; set; }
    public string? WorkspaceId { get; set; }
}

/// <summary>
/// Represents an authentication setting in a health model.
/// </summary>
public sealed class AuthenticationSettingInfo
{
    public string? Name { get; set; }
    public string? Kind { get; set; }
    public string? ManagedIdentityResourceId { get; set; }
}

// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

namespace Azure.Mcp.Tools.HealthModels.Models;

/// <summary>
/// Health states for entities in a health model.
/// </summary>
public enum HealthState
{
    Healthy,
    Degraded,
    Unhealthy,
    Unknown
}

/// <summary>
/// Impact setting controlling health state propagation from child to parent.
/// </summary>
public enum EntityImpact
{
    Standard,
    Limited,
    Suppressed
}

/// <summary>
/// Alert severity levels.
/// </summary>
public enum AlertSeverity
{
    Sev0,
    Sev1,
    Sev2,
    Sev3,
    Sev4
}

/// <summary>
/// Canvas position for entity layout in the designer.
/// </summary>
public sealed class CanvasPosition
{
    public double X { get; set; }
    public double Y { get; set; }
}

/// <summary>
/// Alert configuration for an entity.
/// </summary>
public sealed class AlertConfiguration
{
    public AlertSeverity? Severity { get; set; }
    public string? Description { get; set; }
    public IReadOnlyList<string>? ActionGroupIds { get; set; }
}

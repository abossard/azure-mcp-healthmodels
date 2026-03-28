// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using Azure.Mcp.Tools.HealthModels.Options;

namespace Azure.Mcp.Tools.HealthModels.Options.Entity;

public class EntityCreateOrUpdateOptions : BaseHealthModelsOptions
{
    public string? EntityName { get; set; }
    public string? DisplayName { get; set; }
    public string? Impact { get; set; }
    public double? HealthObjective { get; set; }
    public string? Labels { get; set; }
    public double? CanvasX { get; set; }
    public double? CanvasY { get; set; }
    public string? DegradedAlertSeverity { get; set; }
    public string? UnhealthyAlertSeverity { get; set; }
    public string[]? ActionGroups { get; set; }
}

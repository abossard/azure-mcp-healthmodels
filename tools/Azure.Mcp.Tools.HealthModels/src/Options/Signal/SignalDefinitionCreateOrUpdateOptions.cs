// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using Azure.Mcp.Tools.HealthModels.Options;

namespace Azure.Mcp.Tools.HealthModels.Options.Signal;

public class SignalDefinitionCreateOrUpdateOptions : BaseHealthModelsOptions
{
    public string? SignalDefinitionName { get; set; }
    public string? SignalType { get; set; }
    public string? MetricNamespace { get; set; }
    public string? Metric { get; set; }
    public string? Aggregation { get; set; }
    public string? TimeGrain { get; set; }
    public string? RefreshInterval { get; set; }
    public double? DegradedThreshold { get; set; }
    public double? UnhealthyThreshold { get; set; }
    public string? ThresholdOperator { get; set; }
    public string? Query { get; set; }
    public string? WorkspaceId { get; set; }
}

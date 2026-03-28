// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

namespace Azure.Mcp.Tools.HealthModels.Options;

/// <summary>
/// Centralized option definitions for health model commands.
/// </summary>
public static class HealthModelsOptionDefinitions
{
    public static class Model
    {
        public const string HealthModelText = "health-model";
        public const string LocationText = "location";
        public const string DiscoveryScopeText = "discovery-scope";
        public const string AddRecommendedSignalsText = "add-recommended-signals";
        public const string IdentityTypeText = "identity-type";

        public static readonly Option<string> HealthModel = new($"--{HealthModelText}")
        {
            Description = "The name of the health model.",
        };

        public static readonly Option<string> Location = new($"--{LocationText}")
        {
            Description = "The Azure region where the health model is deployed.",
        };

        public static readonly Option<string> DiscoveryScope = new($"--{DiscoveryScopeText}")
        {
            Description = "The ARM resource ID of the Service Group for entity discovery.",
        };

        public static readonly Option<string> AddRecommendedSignals = new($"--{AddRecommendedSignalsText}")
        {
            Description = "Whether to add recommended signals to discovered entities. Values: Enabled, Disabled.",
        };

        public static readonly Option<string> IdentityType = new($"--{IdentityTypeText}")
        {
            Description = "Managed identity type. Values: SystemAssigned, UserAssigned, SystemAssigned,UserAssigned.",
        };
    }

    public static class Entity
    {
        public const string EntityText = "entity";
        public const string DisplayNameText = "display-name";
        public const string ImpactText = "impact";
        public const string HealthObjectiveText = "health-objective";
        public const string LabelsText = "labels";
        public const string CanvasXText = "canvas-x";
        public const string CanvasYText = "canvas-y";
        public const string IconText = "icon";
        public const string EntityKindText = "entity-kind";

        public static readonly Option<string> EntityName = new($"--{EntityText}")
        {
            Description = "The name of the entity in the health model.",
        };

        public static readonly Option<string> DisplayName = new($"--{DisplayNameText}")
        {
            Description = "Display name of the entity as shown in the health model.",
        };

        public static readonly Option<string> Impact = new($"--{ImpactText}")
        {
            Description = "How entity health propagates to parent. Values: Standard, Limited, Suppressed.",
        };

        public static readonly Option<double?> HealthObjective = new($"--{HealthObjectiveText}")
        {
            Description = "Target health objective percentage (e.g., 99.9).",
        };

        public static readonly Option<string> Labels = new($"--{LabelsText}")
        {
            Description = "Entity labels as comma-separated key=value pairs (e.g., tier=frontend,region=eastus).",
        };

        public static readonly Option<double?> CanvasX = new($"--{CanvasXText}")
        {
            Description = "X coordinate for entity position on the designer canvas.",
        };

        public static readonly Option<double?> CanvasY = new($"--{CanvasYText}")
        {
            Description = "Y coordinate for entity position on the designer canvas.",
        };
    }

    public static class Relationship
    {
        public const string RelationshipText = "relationship";
        public const string ParentEntityText = "parent-entity";
        public const string ChildEntityText = "child-entity";

        public static readonly Option<string> RelationshipName = new($"--{RelationshipText}")
        {
            Description = "The name of the relationship (must be unique within the health model).",
        };

        public static readonly Option<string> ParentEntity = new($"--{ParentEntityText}")
        {
            Description = "Name of the parent entity in the relationship.",
        };

        public static readonly Option<string> ChildEntity = new($"--{ChildEntityText}")
        {
            Description = "Name of the child entity in the relationship.",
        };
    }

    public static class Signal
    {
        public const string SignalDefinitionText = "signal-definition";
        public const string SignalTypeText = "signal-type";
        public const string MetricNamespaceText = "metric-namespace";
        public const string MetricText = "metric";
        public const string AggregationText = "aggregation";
        public const string TimeGrainText = "time-grain";
        public const string RefreshIntervalText = "refresh-interval";
        public const string DegradedThresholdText = "degraded-threshold";
        public const string UnhealthyThresholdText = "unhealthy-threshold";
        public const string ThresholdOperatorText = "threshold-operator";
        public const string QueryText = "query";
        public const string WorkspaceIdText = "workspace-id";

        public static readonly Option<string> SignalDefinitionName = new($"--{SignalDefinitionText}")
        {
            Description = "The name of the signal definition.",
        };

        public static readonly Option<string> SignalType = new($"--{SignalTypeText}")
        {
            Description = "Type of signal. Values: AzureResource, LogAnalytics, AzureMonitorWorkspace.",
        };

        public static readonly Option<string> MetricNamespace = new($"--{MetricNamespaceText}")
        {
            Description = "Metric namespace for Azure Resource signals.",
        };

        public static readonly Option<string> Metric = new($"--{MetricText}")
        {
            Description = "Metric name for Azure Resource signals.",
        };

        public static readonly Option<string> Aggregation = new($"--{AggregationText}")
        {
            Description = "Aggregation type (Average, Maximum, Minimum, Total, Count).",
        };

        public static readonly Option<string> TimeGrain = new($"--{TimeGrainText}")
        {
            Description = "Time grain for metric sampling (e.g., PT1M, PT5M, PT1H).",
        };

        public static readonly Option<string> RefreshInterval = new($"--{RefreshIntervalText}")
        {
            Description = "Interval at which the signal is refreshed (e.g., PT1M).",
        };

        public static readonly Option<double?> DegradedThreshold = new($"--{DegradedThresholdText}")
        {
            Description = "Threshold value for Degraded health state.",
        };

        public static readonly Option<double?> UnhealthyThreshold = new($"--{UnhealthyThresholdText}")
        {
            Description = "Threshold value for Unhealthy health state.",
        };

        public static readonly Option<string> ThresholdOperator = new($"--{ThresholdOperatorText}")
        {
            Description = "Comparison operator for thresholds (GreaterThan, LessThan, GreaterThanOrEqual, LessThanOrEqual).",
        };

        public static readonly Option<string> Query = new($"--{QueryText}")
        {
            Description = "KQL or PromQL query for Log Analytics or Azure Monitor Workspace signals.",
        };

        public static readonly Option<string> WorkspaceId = new($"--{WorkspaceIdText}")
        {
            Description = "ARM resource ID of the Log Analytics or Azure Monitor workspace.",
        };
    }

    public static class Alert
    {
        public const string DegradedAlertSeverityText = "degraded-alert-severity";
        public const string UnhealthyAlertSeverityText = "unhealthy-alert-severity";
        public const string ActionGroupText = "action-group";

        public static readonly Option<string> DegradedAlertSeverity = new($"--{DegradedAlertSeverityText}")
        {
            Description = "Alert severity when entity is Degraded (Sev0-Sev4).",
        };

        public static readonly Option<string> UnhealthyAlertSeverity = new($"--{UnhealthyAlertSeverityText}")
        {
            Description = "Alert severity when entity is Unhealthy (Sev0-Sev4).",
        };

        public static readonly Option<string[]> ActionGroup = new($"--{ActionGroupText}")
        {
            Description = "ARM resource IDs of action groups to notify (up to 5).",
            AllowMultipleArgumentsPerToken = true,
        };
    }

    public static class Auth
    {
        public const string AuthSettingText = "auth-setting";
        public const string IdentityResourceIdText = "identity-resource-id";

        public static readonly Option<string> AuthSettingName = new($"--{AuthSettingText}")
        {
            Description = "The name of the authentication setting.",
        };

        public static readonly Option<string> IdentityResourceId = new($"--{IdentityResourceIdText}")
        {
            Description = "ARM resource ID of the managed identity to use for telemetry access.",
        };
    }

    public static class Common
    {
        public const string TimestampText = "timestamp";

        public static readonly Option<string> Timestamp = new($"--{TimestampText}")
        {
            Description = "ISO 8601 timestamp for point-in-time queries. If omitted, latest version is used.",
        };
    }
}

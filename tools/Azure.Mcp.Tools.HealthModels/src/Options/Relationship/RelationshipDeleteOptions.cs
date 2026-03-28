// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using Azure.Mcp.Tools.HealthModels.Options;

namespace Azure.Mcp.Tools.HealthModels.Options.Relationship;

public class RelationshipDeleteOptions : BaseHealthModelsOptions
{
    public string? RelationshipName { get; set; }
}

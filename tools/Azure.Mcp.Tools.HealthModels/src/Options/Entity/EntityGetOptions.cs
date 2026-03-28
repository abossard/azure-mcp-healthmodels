// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using Azure.Mcp.Tools.HealthModels.Options;

namespace Azure.Mcp.Tools.HealthModels.Options.Entity;

public class EntityGetOptions : BaseHealthModelsOptions
{
    public string? EntityName { get; set; }
}

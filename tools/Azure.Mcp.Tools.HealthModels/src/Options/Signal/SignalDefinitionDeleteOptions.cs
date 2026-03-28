// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using Azure.Mcp.Tools.HealthModels.Options;

namespace Azure.Mcp.Tools.HealthModels.Options.Signal;

public class SignalDefinitionDeleteOptions : BaseHealthModelsOptions
{
    public string? SignalDefinitionName { get; set; }
}

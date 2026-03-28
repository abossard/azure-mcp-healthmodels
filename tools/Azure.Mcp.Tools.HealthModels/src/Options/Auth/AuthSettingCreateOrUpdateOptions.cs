// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using Azure.Mcp.Tools.HealthModels.Options;

namespace Azure.Mcp.Tools.HealthModels.Options.Auth;

public class AuthSettingCreateOrUpdateOptions : BaseHealthModelsOptions
{
    public string? AuthSettingName { get; set; }
    public string? IdentityResourceId { get; set; }
}

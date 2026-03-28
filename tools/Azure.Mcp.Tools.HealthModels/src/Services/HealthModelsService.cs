// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System.Net.Http.Headers;
using System.Text.Json.Nodes;
using Azure.Core;
using Azure.Mcp.Core.Options;
using Azure.Mcp.Core.Services.Azure;
using Azure.Mcp.Core.Services.Azure.Authentication;
using Azure.Mcp.Core.Services.Azure.Tenant;
using Microsoft.Extensions.Logging;

namespace Azure.Mcp.Tools.HealthModels.Services;

/// <summary>
/// Service implementation for Azure Monitor Health Model operations.
/// Uses ARM control plane for configuration CRUD and dataplane for live health queries.
/// </summary>
public sealed class HealthModelsService(
    ITenantService tenantService,
    IHttpClientFactory httpClientFactory,
    ILogger<HealthModelsService> logger)
    : BaseAzureService(tenantService), IHealthModelsService
{
    private const string ApiVersion = "2025-05-01-preview";
    private readonly ILogger<HealthModelsService> _logger = logger;

    private string BuildControlPlaneUrl(string subscriptionId, string? resourceGroup, string? resourcePath = null)
    {
        var managementEndpoint = TenantService.CloudConfiguration.ArmEnvironment.Endpoint.ToString().TrimEnd('/');
        var basePath = string.IsNullOrEmpty(resourceGroup)
            ? $"{managementEndpoint}/subscriptions/{subscriptionId}/providers/Microsoft.CloudHealth/healthmodels"
            : $"{managementEndpoint}/subscriptions/{subscriptionId}/resourceGroups/{resourceGroup}/providers/Microsoft.CloudHealth/healthmodels";

        if (!string.IsNullOrEmpty(resourcePath))
        {
            basePath = $"{basePath}/{resourcePath}";
        }

        return $"{basePath}?api-version={ApiVersion}";
    }

    private async Task<string> GetControlPlaneTokenAsync(CancellationToken cancellationToken)
    {
        return (await GetArmAccessTokenAsync(null, cancellationToken)).Token;
    }

    private string GetDataplaneScope()
    {
        return TenantService.CloudConfiguration.CloudType switch
        {
            AzureCloudConfiguration.AzureCloud.AzurePublicCloud =>
                "https://data.healthmodels.azure.com/.default",
            AzureCloudConfiguration.AzureCloud.AzureChinaCloud =>
                "https://data.healthmodels.azure.cn/.default",
            AzureCloudConfiguration.AzureCloud.AzureUSGovernmentCloud =>
                "https://data.healthmodels.azure.us/.default",
            _ => "https://data.healthmodels.azure.com/.default"
        };
    }

    private async Task<JsonNode> ExecuteArmRequestAsync(
        HttpMethod method,
        string url,
        JsonNode? body = null,
        CancellationToken cancellationToken = default)
    {
        var token = await GetControlPlaneTokenAsync(cancellationToken);
        using var client = httpClientFactory.CreateClient();
        using var request = new HttpRequestMessage(method, url);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        if (body is not null)
        {
            request.Content = new StringContent(body.ToJsonString(), System.Text.Encoding.UTF8, "application/json");
        }

        var response = await client.SendAsync(request, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
            _logger.LogError("ARM request failed. Status: {Status}, URL: {Url}, Body: {Error}", response.StatusCode, url, errorContent);
            throw new HttpRequestException($"ARM request failed with status {response.StatusCode}: {errorContent}");
        }

        var content = await response.Content.ReadAsStringAsync(cancellationToken);
        if (string.IsNullOrWhiteSpace(content))
        {
            return new JsonObject();
        }

        return JsonNode.Parse(content) ?? new JsonObject();
    }

    private async Task ExecuteArmDeleteAsync(string url, CancellationToken cancellationToken)
    {
        var token = await GetControlPlaneTokenAsync(cancellationToken);
        using var client = httpClientFactory.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Delete, url);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await client.SendAsync(request, cancellationToken);

        if (!response.IsSuccessStatusCode && response.StatusCode != System.Net.HttpStatusCode.NoContent)
        {
            var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
            _logger.LogError("ARM delete failed. Status: {Status}, URL: {Url}, Body: {Error}", response.StatusCode, url, errorContent);
            throw new HttpRequestException($"ARM delete failed with status {response.StatusCode}: {errorContent}");
        }
    }

    // Health Model CRUD

    public async Task<JsonNode> ListHealthModelsAsync(
        string subscription, string? resourceGroup, string? tenant,
        RetryPolicyOptions? retryPolicy, CancellationToken cancellationToken)
    {
        var url = BuildControlPlaneUrl(subscription, resourceGroup);
        return await ExecuteArmRequestAsync(HttpMethod.Get, url, cancellationToken: cancellationToken);
    }

    public async Task<JsonNode> GetHealthModelAsync(
        string healthModelName, string resourceGroup, string subscription,
        string? tenant, RetryPolicyOptions? retryPolicy, CancellationToken cancellationToken)
    {
        var url = BuildControlPlaneUrl(subscription, resourceGroup, healthModelName);
        return await ExecuteArmRequestAsync(HttpMethod.Get, url, cancellationToken: cancellationToken);
    }

    public async Task<JsonNode> CreateHealthModelAsync(
        string healthModelName, string resourceGroup, string subscription,
        string location, string discoveryScope, string addRecommendedSignals,
        string? identityType, string? tenant, RetryPolicyOptions? retryPolicy,
        CancellationToken cancellationToken)
    {
        var url = BuildControlPlaneUrl(subscription, resourceGroup, healthModelName);
        var body = new JsonObject
        {
            ["location"] = location,
            ["identity"] = new JsonObject
            {
                ["type"] = identityType ?? "SystemAssigned"
            },
            ["properties"] = new JsonObject
            {
                ["discovery"] = new JsonObject
                {
                    ["scope"] = discoveryScope,
                    ["addRecommendedSignals"] = addRecommendedSignals
                }
            }
        };

        return await ExecuteArmRequestAsync(HttpMethod.Put, url, body, cancellationToken);
    }

    public async Task DeleteHealthModelAsync(
        string healthModelName, string resourceGroup, string subscription,
        string? tenant, RetryPolicyOptions? retryPolicy, CancellationToken cancellationToken)
    {
        var url = BuildControlPlaneUrl(subscription, resourceGroup, healthModelName);
        await ExecuteArmDeleteAsync(url, cancellationToken);
    }

    // Entity operations

    public async Task<JsonNode> ListEntitiesAsync(
        string healthModelName, string resourceGroup, string subscription,
        string? timestamp, string? tenant, RetryPolicyOptions? retryPolicy,
        CancellationToken cancellationToken)
    {
        var url = BuildControlPlaneUrl(subscription, resourceGroup, $"{healthModelName}/entities");
        if (!string.IsNullOrEmpty(timestamp))
        {
            url += $"&timestamp={Uri.EscapeDataString(timestamp)}";
        }

        return await ExecuteArmRequestAsync(HttpMethod.Get, url, cancellationToken: cancellationToken);
    }

    public async Task<JsonNode> GetEntityAsync(
        string entityName, string healthModelName, string resourceGroup,
        string subscription, string? tenant, RetryPolicyOptions? retryPolicy,
        CancellationToken cancellationToken)
    {
        var url = BuildControlPlaneUrl(subscription, resourceGroup, $"{healthModelName}/entities/{entityName}");
        return await ExecuteArmRequestAsync(HttpMethod.Get, url, cancellationToken: cancellationToken);
    }

    public async Task<JsonNode> GetEntityHealthAsync(
        string entityName, string healthModelName, string resourceGroup,
        string subscription, string? tenant, RetryPolicyOptions? retryPolicy,
        CancellationToken cancellationToken)
    {
        // Get the dataplane endpoint from the health model
        var modelUrl = BuildControlPlaneUrl(subscription, resourceGroup, healthModelName);
        var model = await ExecuteArmRequestAsync(HttpMethod.Get, modelUrl, cancellationToken: cancellationToken);
        var dataplaneEndpoint = model["properties"]?["dataplaneEndpoint"]?.GetValue<string>()
            ?? throw new KeyNotFoundException($"Health model '{healthModelName}' not found or missing dataplane endpoint.");

        // Query the dataplane for entity health history
        var historyUrl = $"{dataplaneEndpoint.TrimEnd('/')}api/entities/{entityName}/history";
        TokenCredential credential = await GetCredential(cancellationToken);
        AccessToken accessToken = await credential.GetTokenAsync(new([GetDataplaneScope()]), cancellationToken);

        using var client = httpClientFactory.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Get, historyUrl);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken.Token);

        var response = await client.SendAsync(request, cancellationToken);
        var content = await response.Content.ReadAsStringAsync(cancellationToken);
        return JsonNode.Parse(content) ?? new JsonObject();
    }

    public async Task<JsonNode> CreateOrUpdateEntityAsync(
        string entityName, string healthModelName, string resourceGroup,
        string subscription, JsonNode entityBody, string? tenant,
        RetryPolicyOptions? retryPolicy, CancellationToken cancellationToken)
    {
        var url = BuildControlPlaneUrl(subscription, resourceGroup, $"{healthModelName}/entities/{entityName}");
        return await ExecuteArmRequestAsync(HttpMethod.Put, url, entityBody, cancellationToken);
    }

    public async Task DeleteEntityAsync(
        string entityName, string healthModelName, string resourceGroup,
        string subscription, string? tenant, RetryPolicyOptions? retryPolicy,
        CancellationToken cancellationToken)
    {
        var url = BuildControlPlaneUrl(subscription, resourceGroup, $"{healthModelName}/entities/{entityName}");
        await ExecuteArmDeleteAsync(url, cancellationToken);
    }

    // Relationship operations

    public async Task<JsonNode> ListRelationshipsAsync(
        string healthModelName, string resourceGroup, string subscription,
        string? timestamp, string? tenant, RetryPolicyOptions? retryPolicy,
        CancellationToken cancellationToken)
    {
        var url = BuildControlPlaneUrl(subscription, resourceGroup, $"{healthModelName}/relationships");
        if (!string.IsNullOrEmpty(timestamp))
        {
            url += $"&timestamp={Uri.EscapeDataString(timestamp)}";
        }

        return await ExecuteArmRequestAsync(HttpMethod.Get, url, cancellationToken: cancellationToken);
    }

    public async Task<JsonNode> CreateOrUpdateRelationshipAsync(
        string relationshipName, string healthModelName, string resourceGroup,
        string subscription, JsonNode relationshipBody, string? tenant,
        RetryPolicyOptions? retryPolicy, CancellationToken cancellationToken)
    {
        var url = BuildControlPlaneUrl(subscription, resourceGroup, $"{healthModelName}/relationships/{relationshipName}");
        return await ExecuteArmRequestAsync(HttpMethod.Put, url, relationshipBody, cancellationToken);
    }

    public async Task DeleteRelationshipAsync(
        string relationshipName, string healthModelName, string resourceGroup,
        string subscription, string? tenant, RetryPolicyOptions? retryPolicy,
        CancellationToken cancellationToken)
    {
        var url = BuildControlPlaneUrl(subscription, resourceGroup, $"{healthModelName}/relationships/{relationshipName}");
        await ExecuteArmDeleteAsync(url, cancellationToken);
    }

    // Signal definition operations

    public async Task<JsonNode> ListSignalDefinitionsAsync(
        string healthModelName, string resourceGroup, string subscription,
        string? timestamp, string? tenant, RetryPolicyOptions? retryPolicy,
        CancellationToken cancellationToken)
    {
        var url = BuildControlPlaneUrl(subscription, resourceGroup, $"{healthModelName}/signaldefinitions");
        if (!string.IsNullOrEmpty(timestamp))
        {
            url += $"&timestamp={Uri.EscapeDataString(timestamp)}";
        }

        return await ExecuteArmRequestAsync(HttpMethod.Get, url, cancellationToken: cancellationToken);
    }

    public async Task<JsonNode> GetSignalDefinitionAsync(
        string signalDefinitionName, string healthModelName, string resourceGroup,
        string subscription, string? tenant, RetryPolicyOptions? retryPolicy,
        CancellationToken cancellationToken)
    {
        var url = BuildControlPlaneUrl(subscription, resourceGroup, $"{healthModelName}/signaldefinitions/{signalDefinitionName}");
        return await ExecuteArmRequestAsync(HttpMethod.Get, url, cancellationToken: cancellationToken);
    }

    public async Task<JsonNode> CreateOrUpdateSignalDefinitionAsync(
        string signalDefinitionName, string healthModelName, string resourceGroup,
        string subscription, JsonNode signalBody, string? tenant,
        RetryPolicyOptions? retryPolicy, CancellationToken cancellationToken)
    {
        var url = BuildControlPlaneUrl(subscription, resourceGroup, $"{healthModelName}/signaldefinitions/{signalDefinitionName}");
        return await ExecuteArmRequestAsync(HttpMethod.Put, url, signalBody, cancellationToken);
    }

    public async Task DeleteSignalDefinitionAsync(
        string signalDefinitionName, string healthModelName, string resourceGroup,
        string subscription, string? tenant, RetryPolicyOptions? retryPolicy,
        CancellationToken cancellationToken)
    {
        var url = BuildControlPlaneUrl(subscription, resourceGroup, $"{healthModelName}/signaldefinitions/{signalDefinitionName}");
        await ExecuteArmDeleteAsync(url, cancellationToken);
    }

    // Authentication setting operations

    public async Task<JsonNode> ListAuthenticationSettingsAsync(
        string healthModelName, string resourceGroup, string subscription,
        string? tenant, RetryPolicyOptions? retryPolicy, CancellationToken cancellationToken)
    {
        var url = BuildControlPlaneUrl(subscription, resourceGroup, $"{healthModelName}/authenticationsettings");
        return await ExecuteArmRequestAsync(HttpMethod.Get, url, cancellationToken: cancellationToken);
    }

    public async Task<JsonNode> CreateOrUpdateAuthenticationSettingAsync(
        string authSettingName, string healthModelName, string resourceGroup,
        string subscription, JsonNode authBody, string? tenant,
        RetryPolicyOptions? retryPolicy, CancellationToken cancellationToken)
    {
        var url = BuildControlPlaneUrl(subscription, resourceGroup, $"{healthModelName}/authenticationsettings/{authSettingName}");
        return await ExecuteArmRequestAsync(HttpMethod.Put, url, authBody, cancellationToken);
    }
}

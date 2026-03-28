// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System.Text.Json.Nodes;
using Azure.Mcp.Core.Options;

namespace Azure.Mcp.Tools.HealthModels.Services;

/// <summary>
/// Service interface for Azure Monitor Health Model operations.
/// Uses ARM control plane (2025-05-01-preview) for CRUD and dataplane for live health queries.
/// </summary>
public interface IHealthModelsService
{
    // Health Model CRUD
    Task<JsonNode> ListHealthModelsAsync(
        string subscription,
        string? resourceGroup = null,
        string? tenant = null,
        RetryPolicyOptions? retryPolicy = null,
        CancellationToken cancellationToken = default);

    Task<JsonNode> GetHealthModelAsync(
        string healthModelName,
        string resourceGroup,
        string subscription,
        string? tenant = null,
        RetryPolicyOptions? retryPolicy = null,
        CancellationToken cancellationToken = default);

    Task<JsonNode> CreateHealthModelAsync(
        string healthModelName,
        string resourceGroup,
        string subscription,
        string location,
        string discoveryScope,
        string addRecommendedSignals,
        string? identityType = null,
        string? tenant = null,
        RetryPolicyOptions? retryPolicy = null,
        CancellationToken cancellationToken = default);

    Task DeleteHealthModelAsync(
        string healthModelName,
        string resourceGroup,
        string subscription,
        string? tenant = null,
        RetryPolicyOptions? retryPolicy = null,
        CancellationToken cancellationToken = default);

    // Entity operations
    Task<JsonNode> ListEntitiesAsync(
        string healthModelName,
        string resourceGroup,
        string subscription,
        string? timestamp = null,
        string? tenant = null,
        RetryPolicyOptions? retryPolicy = null,
        CancellationToken cancellationToken = default);

    Task<JsonNode> GetEntityAsync(
        string entityName,
        string healthModelName,
        string resourceGroup,
        string subscription,
        string? tenant = null,
        RetryPolicyOptions? retryPolicy = null,
        CancellationToken cancellationToken = default);

    Task<JsonNode> GetEntityHealthAsync(
        string entityName,
        string healthModelName,
        string resourceGroup,
        string subscription,
        string? tenant = null,
        RetryPolicyOptions? retryPolicy = null,
        CancellationToken cancellationToken = default);

    Task<JsonNode> CreateOrUpdateEntityAsync(
        string entityName,
        string healthModelName,
        string resourceGroup,
        string subscription,
        JsonNode entityBody,
        string? tenant = null,
        RetryPolicyOptions? retryPolicy = null,
        CancellationToken cancellationToken = default);

    Task DeleteEntityAsync(
        string entityName,
        string healthModelName,
        string resourceGroup,
        string subscription,
        string? tenant = null,
        RetryPolicyOptions? retryPolicy = null,
        CancellationToken cancellationToken = default);

    // Relationship operations
    Task<JsonNode> ListRelationshipsAsync(
        string healthModelName,
        string resourceGroup,
        string subscription,
        string? timestamp = null,
        string? tenant = null,
        RetryPolicyOptions? retryPolicy = null,
        CancellationToken cancellationToken = default);

    Task<JsonNode> CreateOrUpdateRelationshipAsync(
        string relationshipName,
        string healthModelName,
        string resourceGroup,
        string subscription,
        JsonNode relationshipBody,
        string? tenant = null,
        RetryPolicyOptions? retryPolicy = null,
        CancellationToken cancellationToken = default);

    Task DeleteRelationshipAsync(
        string relationshipName,
        string healthModelName,
        string resourceGroup,
        string subscription,
        string? tenant = null,
        RetryPolicyOptions? retryPolicy = null,
        CancellationToken cancellationToken = default);

    // Signal definition operations
    Task<JsonNode> ListSignalDefinitionsAsync(
        string healthModelName,
        string resourceGroup,
        string subscription,
        string? timestamp = null,
        string? tenant = null,
        RetryPolicyOptions? retryPolicy = null,
        CancellationToken cancellationToken = default);

    Task<JsonNode> GetSignalDefinitionAsync(
        string signalDefinitionName,
        string healthModelName,
        string resourceGroup,
        string subscription,
        string? tenant = null,
        RetryPolicyOptions? retryPolicy = null,
        CancellationToken cancellationToken = default);

    Task<JsonNode> CreateOrUpdateSignalDefinitionAsync(
        string signalDefinitionName,
        string healthModelName,
        string resourceGroup,
        string subscription,
        JsonNode signalBody,
        string? tenant = null,
        RetryPolicyOptions? retryPolicy = null,
        CancellationToken cancellationToken = default);

    Task DeleteSignalDefinitionAsync(
        string signalDefinitionName,
        string healthModelName,
        string resourceGroup,
        string subscription,
        string? tenant = null,
        RetryPolicyOptions? retryPolicy = null,
        CancellationToken cancellationToken = default);

    // Authentication setting operations
    Task<JsonNode> ListAuthenticationSettingsAsync(
        string healthModelName,
        string resourceGroup,
        string subscription,
        string? tenant = null,
        RetryPolicyOptions? retryPolicy = null,
        CancellationToken cancellationToken = default);

    Task<JsonNode> CreateOrUpdateAuthenticationSettingAsync(
        string authSettingName,
        string healthModelName,
        string resourceGroup,
        string subscription,
        JsonNode authBody,
        string? tenant = null,
        RetryPolicyOptions? retryPolicy = null,
        CancellationToken cancellationToken = default);
}

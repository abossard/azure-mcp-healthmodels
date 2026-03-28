// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using Azure.Mcp.Tools.HealthModels.Models;

namespace Azure.Mcp.Tools.HealthModels.Commands;

[JsonSerializable(typeof(JsonNode))]
[JsonSerializable(typeof(JsonObject))]
[JsonSerializable(typeof(JsonArray))]
[JsonSerializable(typeof(HealthModelInfo))]
[JsonSerializable(typeof(List<HealthModelInfo>))]
[JsonSerializable(typeof(EntityInfo))]
[JsonSerializable(typeof(List<EntityInfo>))]
[JsonSerializable(typeof(RelationshipInfo))]
[JsonSerializable(typeof(List<RelationshipInfo>))]
[JsonSerializable(typeof(SignalDefinitionInfo))]
[JsonSerializable(typeof(List<SignalDefinitionInfo>))]
[JsonSerializable(typeof(AuthenticationSettingInfo))]
[JsonSerializable(typeof(List<AuthenticationSettingInfo>))]
[JsonSerializable(typeof(AlertConfiguration))]
[JsonSerializable(typeof(CanvasPosition))]
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
internal sealed partial class HealthModelsJsonContext : JsonSerializerContext;

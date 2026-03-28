// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System.CommandLine;
using System.Net;
using System.Text.Json.Nodes;
using Azure.Mcp.Core.Models;
using Azure.Mcp.Tools.HealthModels.Commands.Entity;
using Azure.Mcp.Tools.HealthModels.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Mcp.Core.Models.Command;
using ModelContextProtocol.Server;
using NSubstitute;
using Xunit;

namespace Azure.Mcp.Tools.HealthModels.UnitTests.Entity;

public class EntityCreateOrUpdateCommandTests
{
    private readonly IHealthModelsService _service;
    private readonly EntityCreateOrUpdateCommand _command;
    private readonly CommandContext _context;
    private readonly Command _commandDefinition;

    private const string TestSubscription = "sub123";
    private const string TestResourceGroup = "rg1";
    private const string TestHealthModel = "model1";
    private const string TestEntity = "payment-flow";

    public EntityCreateOrUpdateCommandTests()
    {
        var mcpServer = Substitute.For<McpServer>();
        _service = Substitute.For<IHealthModelsService>();
        var logger = Substitute.For<ILogger<EntityCreateOrUpdateCommand>>();

        var serviceProvider = new ServiceCollection()
            .AddSingleton(mcpServer)
            .AddSingleton(_service)
            .BuildServiceProvider();

        _command = new EntityCreateOrUpdateCommand(logger);
        _context = new CommandContext(serviceProvider);
        _commandDefinition = _command.GetCommand();
    }

    [Fact]
    public async Task ExecuteAsync_WithDisplayNameAndImpact_CreatesEntity()
    {
        JsonNode mockResponse = JsonNode.Parse(@"{""name"": ""payment-flow"", ""properties"": {""displayName"": ""Payment Flow""}}") ?? "";
        _service.CreateOrUpdateEntityAsync(
                TestEntity, TestHealthModel, TestResourceGroup, TestSubscription,
                Arg.Any<JsonNode>(), null, null, Arg.Any<CancellationToken>())
            .Returns(mockResponse);

        var args = _commandDefinition.Parse(
            $"--subscription {TestSubscription} --resource-group {TestResourceGroup} " +
            $"--health-model {TestHealthModel} --entity {TestEntity} " +
            $"--display-name \"Payment Flow\" --impact Standard");

        var result = await _command.ExecuteAsync(_context, args, TestContext.Current.CancellationToken);

        Assert.NotNull(result);
        Assert.Equal(HttpStatusCode.OK, result.Status);
        await _service.Received(1).CreateOrUpdateEntityAsync(
            TestEntity, TestHealthModel, TestResourceGroup, TestSubscription,
            Arg.Any<JsonNode>(), null, null, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ExecuteAsync_WithCanvasPosition_SetsCoordinates()
    {
        JsonNode mockResponse = JsonNode.Parse(@"{""name"": ""entity1""}") ?? "";
        _service.CreateOrUpdateEntityAsync(
                TestEntity, TestHealthModel, TestResourceGroup, TestSubscription,
                Arg.Is<JsonNode>(body => body["properties"]!["canvasPosition"]!["x"]!.GetValue<double>() == 100),
                null, null, Arg.Any<CancellationToken>())
            .Returns(mockResponse);

        var args = _commandDefinition.Parse(
            $"--subscription {TestSubscription} --resource-group {TestResourceGroup} " +
            $"--health-model {TestHealthModel} --entity {TestEntity} " +
            $"--canvas-x 100 --canvas-y 200");

        var result = await _command.ExecuteAsync(_context, args, TestContext.Current.CancellationToken);

        Assert.NotNull(result);
        Assert.Equal(HttpStatusCode.OK, result.Status);
    }

    [Fact]
    public async Task ExecuteAsync_MissingEntity_ReturnsBadRequest()
    {
        var args = _commandDefinition.Parse(
            $"--subscription {TestSubscription} --resource-group {TestResourceGroup} " +
            $"--health-model {TestHealthModel}");

        var result = await _command.ExecuteAsync(_context, args, TestContext.Current.CancellationToken);

        Assert.NotNull(result);
        Assert.Equal(HttpStatusCode.BadRequest, result.Status);
    }

    [Fact]
    public async Task ExecuteAsync_ServiceNotFound_Returns404()
    {
        _service.CreateOrUpdateEntityAsync(
                TestEntity, TestHealthModel, TestResourceGroup, TestSubscription,
                Arg.Any<JsonNode>(), null, null, Arg.Any<CancellationToken>())
            .Returns(Task.FromException<JsonNode>(new KeyNotFoundException("Not found")));

        var args = _commandDefinition.Parse(
            $"--subscription {TestSubscription} --resource-group {TestResourceGroup} " +
            $"--health-model {TestHealthModel} --entity {TestEntity}");

        var result = await _command.ExecuteAsync(_context, args, TestContext.Current.CancellationToken);

        Assert.NotNull(result);
        Assert.Equal(HttpStatusCode.NotFound, result.Status);
    }
}

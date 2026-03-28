// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System.CommandLine;
using System.Net;
using System.Text.Json.Nodes;
using Azure.Mcp.Core.Models;
using Azure.Mcp.Tools.HealthModels.Commands.Signal;
using Azure.Mcp.Tools.HealthModels.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Mcp.Core.Models.Command;
using ModelContextProtocol.Server;
using NSubstitute;
using Xunit;

namespace Azure.Mcp.Tools.HealthModels.UnitTests.Signal;

public class SignalDefinitionCreateOrUpdateCommandTests
{
    private readonly IHealthModelsService _service;
    private readonly SignalDefinitionCreateOrUpdateCommand _command;
    private readonly CommandContext _context;
    private readonly Command _commandDefinition;

    private const string TestSubscription = "sub123";
    private const string TestResourceGroup = "rg1";
    private const string TestHealthModel = "model1";
    private const string TestSignal = "cpu-threshold";

    public SignalDefinitionCreateOrUpdateCommandTests()
    {
        var mcpServer = Substitute.For<McpServer>();
        _service = Substitute.For<IHealthModelsService>();
        var logger = Substitute.For<ILogger<SignalDefinitionCreateOrUpdateCommand>>();

        var serviceProvider = new ServiceCollection()
            .AddSingleton(mcpServer)
            .AddSingleton(_service)
            .BuildServiceProvider();

        _command = new SignalDefinitionCreateOrUpdateCommand(logger);
        _context = new CommandContext(serviceProvider);
        _commandDefinition = _command.GetCommand();
    }

    [Fact]
    public async Task ExecuteAsync_AzureResourceSignal_CreatesWithMetricConfig()
    {
        JsonNode mockResponse = JsonNode.Parse(@"{""name"": ""cpu-threshold""}") ?? "";
        _service.CreateOrUpdateSignalDefinitionAsync(
                TestSignal, TestHealthModel, TestResourceGroup, TestSubscription,
                Arg.Any<JsonNode>(), null, null, Arg.Any<CancellationToken>())
            .Returns(mockResponse);

        var args = _commandDefinition.Parse(
            $"--subscription {TestSubscription} --resource-group {TestResourceGroup} " +
            $"--health-model {TestHealthModel} --signal-definition {TestSignal} " +
            $"--signal-type AzureResource --metric-namespace Microsoft.Compute/virtualMachines " +
            $"--metric \"Percentage CPU\" --aggregation Average --time-grain PT5M " +
            $"--degraded-threshold 80 --unhealthy-threshold 95 --threshold-operator GreaterThan");

        var result = await _command.ExecuteAsync(_context, args, TestContext.Current.CancellationToken);

        Assert.NotNull(result);
        Assert.Equal(HttpStatusCode.OK, result.Status);
    }

    [Fact]
    public async Task ExecuteAsync_MissingSignalType_ReturnsBadRequest()
    {
        var args = _commandDefinition.Parse(
            $"--subscription {TestSubscription} --resource-group {TestResourceGroup} " +
            $"--health-model {TestHealthModel} --signal-definition {TestSignal} " +
            $"--unhealthy-threshold 95 --threshold-operator GreaterThan");

        var result = await _command.ExecuteAsync(_context, args, TestContext.Current.CancellationToken);

        Assert.NotNull(result);
        Assert.Equal(HttpStatusCode.BadRequest, result.Status);
    }
}

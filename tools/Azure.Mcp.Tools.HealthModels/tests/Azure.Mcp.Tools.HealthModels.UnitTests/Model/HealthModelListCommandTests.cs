// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System.CommandLine;
using System.Net;
using System.Text.Json.Nodes;
using Azure.Mcp.Core.Models;
using Azure.Mcp.Tools.HealthModels.Commands.Model;
using Azure.Mcp.Tools.HealthModels.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Mcp.Core.Models.Command;
using ModelContextProtocol.Server;
using NSubstitute;
using Xunit;

namespace Azure.Mcp.Tools.HealthModels.UnitTests.Model;

public class HealthModelListCommandTests
{
    private readonly IHealthModelsService _service;
    private readonly HealthModelListCommand _command;
    private readonly CommandContext _context;
    private readonly Command _commandDefinition;

    private const string TestSubscription = "sub123";

    public HealthModelListCommandTests()
    {
        var mcpServer = Substitute.For<McpServer>();
        _service = Substitute.For<IHealthModelsService>();
        var logger = Substitute.For<ILogger<HealthModelListCommand>>();

        var serviceProvider = new ServiceCollection()
            .AddSingleton(mcpServer)
            .AddSingleton(_service)
            .BuildServiceProvider();

        _command = new HealthModelListCommand(logger);
        _context = new CommandContext(serviceProvider);
        _commandDefinition = _command.GetCommand();
    }

    [Fact]
    public async Task ExecuteAsync_WithValidParameters_ReturnsHealthModels()
    {
        JsonNode mockResponse = JsonNode.Parse(@"{""value"": [{""name"": ""model1"", ""location"": ""eastus""}]}") ?? "";
        _service.ListHealthModelsAsync(TestSubscription, null, null, null, Arg.Any<CancellationToken>())
            .Returns(mockResponse);

        var args = _commandDefinition.Parse($"--subscription {TestSubscription}");
        var result = await _command.ExecuteAsync(_context, args, TestContext.Current.CancellationToken);

        Assert.NotNull(result);
        Assert.Equal(HttpStatusCode.OK, result.Status);
        Assert.NotNull(result.Results);
    }

    [Fact]
    public async Task ExecuteAsync_WithResourceGroup_PassesResourceGroupToService()
    {
        JsonNode mockResponse = JsonNode.Parse(@"{""value"": []}") ?? "";
        _service.ListHealthModelsAsync(TestSubscription, "myRg", null, null, Arg.Any<CancellationToken>())
            .Returns(mockResponse);

        var args = _commandDefinition.Parse($"--subscription {TestSubscription} --resource-group myRg");
        var result = await _command.ExecuteAsync(_context, args, TestContext.Current.CancellationToken);

        Assert.NotNull(result);
        Assert.Equal(HttpStatusCode.OK, result.Status);
    }

    [Fact]
    public async Task ExecuteAsync_ServiceThrows_ReturnsError()
    {
        _service.ListHealthModelsAsync(TestSubscription, null, null, null, Arg.Any<CancellationToken>())
            .Returns(Task.FromException<JsonNode>(new HttpRequestException("API unavailable")));

        var args = _commandDefinition.Parse($"--subscription {TestSubscription}");
        var result = await _command.ExecuteAsync(_context, args, TestContext.Current.CancellationToken);

        Assert.NotNull(result);
        Assert.NotEqual(HttpStatusCode.OK, result.Status);
    }
}

// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using Azure.Mcp.Tools.HealthModels.Commands.Auth;
using Azure.Mcp.Tools.HealthModels.Commands.Entity;
using Azure.Mcp.Tools.HealthModels.Commands.Model;
using Azure.Mcp.Tools.HealthModels.Commands.Relationship;
using Azure.Mcp.Tools.HealthModels.Commands.Signal;
using Azure.Mcp.Tools.HealthModels.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Mcp.Core.Areas;
using Microsoft.Mcp.Core.Commands;

namespace Azure.Mcp.Tools.HealthModels;

public sealed class HealthModelsSetup : IAreaSetup
{
    public string Name => "healthmodels";
    public string Title => "Azure Monitor Health Models";

    public void ConfigureServices(IServiceCollection services)
    {
        services.AddSingleton<IHealthModelsService, HealthModelsService>();

        // Model commands
        services.AddSingleton<HealthModelListCommand>();
        services.AddSingleton<HealthModelGetCommand>();
        services.AddSingleton<HealthModelCreateCommand>();
        services.AddSingleton<HealthModelDeleteCommand>();

        // Entity commands
        services.AddSingleton<EntityListCommand>();
        services.AddSingleton<EntityGetCommand>();
        services.AddSingleton<EntityCreateOrUpdateCommand>();
        services.AddSingleton<EntityDeleteCommand>();

        // Relationship commands
        services.AddSingleton<RelationshipListCommand>();
        services.AddSingleton<RelationshipCreateOrUpdateCommand>();
        services.AddSingleton<RelationshipDeleteCommand>();

        // Signal definition commands
        services.AddSingleton<SignalDefinitionListCommand>();
        services.AddSingleton<SignalDefinitionGetCommand>();
        services.AddSingleton<SignalDefinitionCreateOrUpdateCommand>();
        services.AddSingleton<SignalDefinitionDeleteCommand>();

        // Auth setting commands
        services.AddSingleton<AuthSettingListCommand>();
        services.AddSingleton<AuthSettingCreateOrUpdateCommand>();
    }

    public CommandGroup RegisterCommands(IServiceProvider serviceProvider)
    {
        var healthmodels = new CommandGroup(
            Name,
            "Azure Monitor Health Models - Create, manage, and monitor health models that track workload health with business context.",
            Title);

        // Model lifecycle commands
        healthmodels.AddCommand("list", serviceProvider.GetRequiredService<HealthModelListCommand>());
        healthmodels.AddCommand("get", serviceProvider.GetRequiredService<HealthModelGetCommand>());
        healthmodels.AddCommand("create", serviceProvider.GetRequiredService<HealthModelCreateCommand>());
        healthmodels.AddCommand("delete", serviceProvider.GetRequiredService<HealthModelDeleteCommand>());

        // Entity commands
        var entity = new CommandGroup("entity", "Entity operations - Manage entities (resources, business flows, regions) in a health model.");
        entity.AddCommand("list", serviceProvider.GetRequiredService<EntityListCommand>());
        entity.AddCommand("get", serviceProvider.GetRequiredService<EntityGetCommand>());
        entity.AddCommand("create-or-update", serviceProvider.GetRequiredService<EntityCreateOrUpdateCommand>());
        entity.AddCommand("delete", serviceProvider.GetRequiredService<EntityDeleteCommand>());
        healthmodels.AddSubGroup(entity);

        // Relationship commands
        var relationship = new CommandGroup("relationship", "Relationship operations - Manage parent-child dependencies between entities.");
        relationship.AddCommand("list", serviceProvider.GetRequiredService<RelationshipListCommand>());
        relationship.AddCommand("create-or-update", serviceProvider.GetRequiredService<RelationshipCreateOrUpdateCommand>());
        relationship.AddCommand("delete", serviceProvider.GetRequiredService<RelationshipDeleteCommand>());
        healthmodels.AddSubGroup(relationship);

        // Signal definition commands
        var signaldefinition = new CommandGroup("signaldefinition", "Signal definition operations - Configure metric, log, and PromQL signals with health thresholds.");
        signaldefinition.AddCommand("list", serviceProvider.GetRequiredService<SignalDefinitionListCommand>());
        signaldefinition.AddCommand("get", serviceProvider.GetRequiredService<SignalDefinitionGetCommand>());
        signaldefinition.AddCommand("create-or-update", serviceProvider.GetRequiredService<SignalDefinitionCreateOrUpdateCommand>());
        signaldefinition.AddCommand("delete", serviceProvider.GetRequiredService<SignalDefinitionDeleteCommand>());
        healthmodels.AddSubGroup(signaldefinition);

        // Auth setting commands
        var auth = new CommandGroup("auth", "Authentication setting operations - Manage managed identity configurations for telemetry access.");
        auth.AddCommand("list", serviceProvider.GetRequiredService<AuthSettingListCommand>());
        auth.AddCommand("create-or-update", serviceProvider.GetRequiredService<AuthSettingCreateOrUpdateCommand>());
        healthmodels.AddSubGroup(auth);

        return healthmodels;
    }
}

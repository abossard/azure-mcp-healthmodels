// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

// This Bicep template provisions test infrastructure for Azure Monitor Health Models live tests.
// Prerequisites: An existing Service Group must be provided as a parameter.

@description('The location for the health model resource')
param location string = resourceGroup().location

@description('Base name for resources')
param baseName string = 'hm${uniqueString(resourceGroup().id)}'

@description('The ARM resource ID of an existing Service Group for entity discovery')
param serviceGroupScope string

@description('Whether to add recommended signals to discovered entities')
@allowed([
  'Enabled'
  'Disabled'
])
param addRecommendedSignals string = 'Enabled'

resource healthModel 'Microsoft.CloudHealth/healthmodels@2025-05-01-preview' = {
  name: '${baseName}-healthmodel'
  location: location
  identity: {
    type: 'SystemAssigned'
  }
  properties: {
    discovery: {
      scope: serviceGroupScope
      addRecommendedSignals: addRecommendedSignals
    }
  }
  tags: {
    purpose: 'live-test'
  }
}

output healthModelName string = healthModel.name
output healthModelId string = healthModel.id
output healthModelLocation string = healthModel.location

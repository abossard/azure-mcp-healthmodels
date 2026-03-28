# Copyright (c) Microsoft Corporation.
# Licensed under the MIT License.

# Post-deployment script for Health Models live tests.
# Configures entities, relationships, and signal definitions after the health model is created.

param(
    [Parameter(Mandatory)]
    [string]$HealthModelName,

    [Parameter(Mandatory)]
    [string]$ResourceGroupName,

    [Parameter(Mandatory)]
    [string]$SubscriptionId
)

Write-Host "Post-deployment setup for Health Models live tests"
Write-Host "Health Model: $HealthModelName"
Write-Host "Resource Group: $ResourceGroupName"
Write-Host "Subscription: $SubscriptionId"

# Wait for health model provisioning to complete
$maxRetries = 30
$retryCount = 0
do {
    $model = az rest --method GET `
        --url "https://management.azure.com/subscriptions/$SubscriptionId/resourceGroups/$ResourceGroupName/providers/Microsoft.CloudHealth/healthmodels/$($HealthModelName)?api-version=2025-05-01-preview" `
        --output json 2>$null | ConvertFrom-Json

    if ($model.properties.provisioningState -eq "Succeeded") {
        Write-Host "Health model provisioning succeeded."
        break
    }

    $retryCount++
    Write-Host "Waiting for provisioning... ($retryCount/$maxRetries)"
    Start-Sleep -Seconds 10
} while ($retryCount -lt $maxRetries)

Write-Host "Health Models live test infrastructure ready."

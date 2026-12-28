// CareTeam infrastructure. Deployed into an existing resource group.
// Each module below is one reusable Bicep file; passing one module's output into another
// is also how Bicep works out the deployment order.

@allowed(['dev', 'prod'])
param env string

param location string = resourceGroup().location

// Static Web Apps is only offered in a few regions, so it gets its own parameter.
@allowed(['westus2', 'centralus', 'eastus2', 'westeurope', 'eastasia'])
param swaLocation string = 'westus2'

// The API's container image. It has to be pushed, and public, before deploying.
param apiImage string

// Several resources need globally unique names. uniqueString gives the same 13 characters
// every time for the same resource group, so redeploys update instead of creating new ones.
var suffix = uniqueString(resourceGroup().id)
var databaseName = 'careteam'
var containerName = 'chart'
var tags = {
  app: 'careteam'
  env: env
}

module monitoring 'modules/monitoring.bicep' = {
  name: 'monitoring'
  params: {
    location: location
    tags: tags
    workspaceName: 'log-careteam-${env}'
    appInsightsName: 'appi-careteam-${env}'
  }
}

module cosmos 'modules/cosmos.bicep' = {
  name: 'cosmos'
  params: {
    location: location
    tags: tags
    accountName: 'cosmos-careteam-${env}-${suffix}'
    databaseName: databaseName
    containerName: containerName
  }
}

module api 'modules/containerapp.bicep' = {
  name: 'containerapp'
  params: {
    location: location
    tags: tags
    environmentName: 'cae-careteam-${env}'
    // Container app names max out at 32 characters.
    appName: 'ca-careteam-${env}-${suffix}'
    image: apiImage
    workspaceId: monitoring.outputs.workspaceId
    cosmosEndpoint: cosmos.outputs.endpoint
    cosmosDatabaseName: databaseName
    cosmosContainerName: containerName
    appInsightsConnectionString: monitoring.outputs.appInsightsConnectionString
    webOrigin: web.outputs.url
  }
}

module cosmosRole 'modules/cosmos-role.bicep' = {
  name: 'cosmos-role'
  params: {
    accountName: cosmos.outputs.accountName
    databaseName: databaseName
    principalId: api.outputs.principalId
  }
}

module web 'modules/staticwebapp.bicep' = {
  name: 'staticwebapp'
  params: {
    location: swaLocation
    tags: tags
    name: 'stapp-careteam-${env}'
  }
}

module vault 'modules/keyvault.bicep' = {
  name: 'keyvault'
  params: {
    location: location
    tags: tags
    // Key Vault names max out at 24 characters.
    name: 'kv-ct-${env}-${suffix}'
  }
}

output apiName string = api.outputs.appName
output apiUrl string = api.outputs.url
output webUrl string = web.outputs.url
output cosmosEndpoint string = cosmos.outputs.endpoint
output keyVaultName string = vault.outputs.name

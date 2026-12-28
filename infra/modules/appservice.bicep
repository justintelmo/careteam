param location string
param tags object
param planName string
param appName string
param cosmosEndpoint string
param cosmosDatabaseName string
param cosmosContainerName string
param appInsightsConnectionString string

// The plan is the compute you rent; web apps run on it. F1 is the free size.
resource plan 'Microsoft.Web/serverfarms@2024-04-01' = {
  name: planName
  location: location
  tags: tags
  kind: 'linux'
  sku: {
    name: 'F1'
    tier: 'Free'
  }
  properties: {
    reserved: true // required for Linux
  }
}

resource app 'Microsoft.Web/sites@2024-04-01' = {
  name: appName
  location: location
  tags: tags
  kind: 'app,linux'
  // Azure creates an identity for this app and handles its credentials.
  // DefaultAzureCredential in the API picks it up.
  identity: {
    type: 'SystemAssigned'
  }
  properties: {
    serverFarmId: plan.id
    httpsOnly: true
    siteConfig: {
      linuxFxVersion: 'DOTNETCORE|10.0'
      alwaysOn: false // not available on F1
      minTlsVersion: '1.2'
      ftpsState: 'Disabled'
      // App settings become environment variables. ASP.NET Core reads "__" as the
      // section separator, so Cosmos__AccountEndpoint fills CosmosOptions.AccountEndpoint.
      appSettings: [
        {
          name: 'Cosmos__AccountEndpoint'
          value: cosmosEndpoint
        }
        {
          name: 'Cosmos__DatabaseName'
          value: cosmosDatabaseName
        }
        {
          name: 'Cosmos__ContainerName'
          value: cosmosContainerName
        }
        {
          name: 'APPLICATIONINSIGHTS_CONNECTION_STRING'
          value: appInsightsConnectionString
        }
      ]
    }
  }
}

// Turn off username/password publishing. Deployments have to sign in with Entra ID.
resource ftpPublishing 'Microsoft.Web/sites/basicPublishingCredentialsPolicies@2024-04-01' = {
  parent: app
  name: 'ftp'
  properties: {
    allow: false
  }
}

resource scmPublishing 'Microsoft.Web/sites/basicPublishingCredentialsPolicies@2024-04-01' = {
  parent: app
  name: 'scm'
  properties: {
    allow: false
  }
}

output appName string = app.name
output url string = 'https://${app.properties.defaultHostName}'
output principalId string = app.identity.principalId

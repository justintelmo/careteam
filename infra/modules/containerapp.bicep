param location string
param tags object
param environmentName string
param appName string
param image string
param workspaceId string
param cosmosEndpoint string
param cosmosDatabaseName string
param cosmosContainerName string
param appInsightsConnectionString string
param webOrigin string

// The shared space that container apps run in.
resource environment 'Microsoft.App/managedEnvironments@2024-03-01' = {
  name: environmentName
  location: location
  tags: tags
  properties: {
    // Hand logs to Azure Monitor. The other option, 'log-analytics', needs the workspace key.
    appLogsConfiguration: {
      destination: 'azure-monitor'
    }
  }
}

// Routes the environment's logs into the Log Analytics workspace.
resource diagnostics 'Microsoft.Insights/diagnosticSettings@2021-05-01-preview' = {
  name: 'to-log-analytics'
  scope: environment
  properties: {
    workspaceId: workspaceId
    logs: [
      {
        categoryGroup: 'allLogs'
        enabled: true
      }
    ]
  }
}

resource app 'Microsoft.App/containerApps@2024-03-01' = {
  name: appName
  location: location
  tags: tags
  // Azure creates an identity for this app and handles its credentials.
  // DefaultAzureCredential in the API picks it up.
  identity: {
    type: 'SystemAssigned'
  }
  properties: {
    environmentId: environment.id
    configuration: {
      // Ingress is the public HTTPS front door. It ends TLS and forwards to the container.
      ingress: {
        external: true
        targetPort: 8080 // the port .NET container images listen on
        allowInsecure: false
      }
    }
    template: {
      containers: [
        {
          name: 'api'
          image: image
          resources: {
            cpu: json('0.25')
            memory: '0.5Gi'
          }
          // ASP.NET Core reads "__" as the section separator, so Cosmos__AccountEndpoint
          // fills CosmosOptions.AccountEndpoint.
          env: [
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
              name: 'Cors__AllowedOrigins__0'
              value: webOrigin
            }
            {
              name: 'APPLICATIONINSIGHTS_CONNECTION_STRING'
              value: appInsightsConnectionString
            }
          ]
        }
      ]
      // Scales to zero when idle, which keeps usage inside the free grant.
      scale: {
        minReplicas: 0
        maxReplicas: 1
      }
    }
  }
}

output appName string = app.name
output url string = 'https://${app.properties.configuration.ingress.fqdn}'
output principalId string = app.identity.principalId

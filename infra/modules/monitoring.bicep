param location string
param tags object
param workspaceName string
param appInsightsName string

// Where the logs are actually stored.
resource workspace 'Microsoft.OperationalInsights/workspaces@2023-09-01' = {
  name: workspaceName
  location: location
  tags: tags
  properties: {
    sku: {
      name: 'PerGB2018'
    }
    retentionInDays: 30
    workspaceCapping: {
      // About 5 GB a month, the free allowance. Bicep has no decimal literals, hence json().
      dailyQuotaGb: json('0.16')
    }
  }
}

// Application monitoring (requests, errors, traces) on top of the workspace.
resource appInsights 'Microsoft.Insights/components@2020-02-02' = {
  name: appInsightsName
  location: location
  tags: tags
  kind: 'web'
  properties: {
    Application_Type: 'web'
    WorkspaceResourceId: workspace.id
  }
}

output workspaceId string = workspace.id
output appInsightsConnectionString string = appInsights.properties.ConnectionString

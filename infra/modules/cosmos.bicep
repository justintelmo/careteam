param location string
param tags object
param accountName string
param databaseName string
param containerName string

// The server. One free-tier account is allowed per subscription.
resource account 'Microsoft.DocumentDB/databaseAccounts@2024-11-15' = {
  name: accountName
  location: location
  tags: tags
  kind: 'GlobalDocumentDB'
  properties: {
    databaseAccountOfferType: 'Standard'
    enableFreeTier: true
    // No account keys: every data request must come from an Entra ID identity.
    disableLocalAuth: true
    minimalTlsVersion: 'Tls12'
    // Refuses any throughput above the free 1000 RU/s, so it cannot start billing by accident.
    capacity: {
      totalThroughputLimit: 1000
    }
    consistencyPolicy: {
      defaultConsistencyLevel: 'Session'
    }
    locations: [
      {
        locationName: location
        failoverPriority: 0
      }
    ]
  }
}

resource database 'Microsoft.DocumentDB/databaseAccounts/sqlDatabases@2024-11-15' = {
  parent: account
  name: databaseName
  properties: {
    resource: {
      id: databaseName
    }
    options: {
      throughput: 1000
    }
  }
}

// Must match CosmosSetup.EnsureCreatedAsync, which creates the same thing in the emulator.
resource container 'Microsoft.DocumentDB/databaseAccounts/sqlDatabases/containers@2024-11-15' = {
  parent: database
  name: containerName
  properties: {
    resource: {
      id: containerName
      partitionKey: {
        paths: ['/participantId']
        kind: 'Hash'
      }
    }
  }
}

output accountName string = account.name
output endpoint string = account.properties.documentEndpoint

param location string
param tags object
param name string

// Secret store. Empty until the summarizer Function needs an API key.
resource vault 'Microsoft.KeyVault/vaults@2023-07-01' = {
  name: name
  location: location
  tags: tags
  properties: {
    tenantId: tenant().tenantId
    sku: {
      family: 'A'
      name: 'standard'
    }
    // Access is granted with Azure role assignments instead of vault access policies.
    enableRbacAuthorization: true
    // Deleted vaults stay recoverable for this long, and hold on to their name meanwhile.
    softDeleteRetentionInDays: 7
  }
}

output name string = vault.name

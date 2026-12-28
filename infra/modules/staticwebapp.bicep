param location string
param tags object
param name string

// Hosts the built React files. No repository settings here: the CI workflow uploads the build.
resource site 'Microsoft.Web/staticSites@2024-04-01' = {
  name: name
  location: location
  tags: tags
  sku: {
    name: 'Free'
    tier: 'Free'
  }
  properties: {}
}

output url string = 'https://${site.properties.defaultHostname}'

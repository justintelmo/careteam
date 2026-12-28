param accountName string
param databaseName string
param principalId string

resource account 'Microsoft.DocumentDB/databaseAccounts@2024-11-15' existing = {
  name: accountName
}

// Cosmos has its own role system for data access, separate from Azure RBAC.
// This built-in role can read and write items but cannot create databases or containers.
var dataContributorRoleId = '00000000-0000-0000-0000-000000000002'

resource assignment 'Microsoft.DocumentDB/databaseAccounts/sqlRoleAssignments@2024-11-15' = {
  parent: account
  // Role assignment names are GUIDs. Deriving it from the inputs makes redeploys a no-op.
  name: guid(account.id, databaseName, principalId, dataContributorRoleId)
  properties: {
    principalId: principalId
    roleDefinitionId: '${account.id}/sqlRoleDefinitions/${dataContributorRoleId}'
    scope: '${account.id}/dbs/${databaseName}'
  }
}

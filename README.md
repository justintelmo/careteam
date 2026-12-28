# CareTeam

A prototype care-coordination app for a PACE-style care team. It uses synthetic data only.

So far there is an ASP.NET Core (.NET 10) API on Cosmos DB with NUnit tests, and a React web app.

## Run it locally

You need the .NET 10 SDK and Docker.

```sh
docker run -d --name cosmos -p 8081:8081 -p 8080:8080 -p 1234:1234 \
  mcr.microsoft.com/cosmosdb/linux/azure-cosmos-emulator:vnext-latest --protocol https

dotnet run --project src/CareTeam.Api -- --seed   # creates the database and 10 fake participants
dotnet run --project src/CareTeam.Api             # http://localhost:5141
dotnet test
```

## Web app

You need Node 22 or newer. Start the API first, then in a second terminal:

```sh
cd web
npm install
npm run dev            # http://localhost:5173
npm test -- --run
```

The dev server forwards `/api` to the API on port 5141, so local development needs no CORS setup.

## Endpoints

All under `/api/participants`.

| Method | Route |
|---|---|
| GET, POST | `/` |
| GET | `/{id}` |
| GET, POST | `/{id}/tasks` (`?status=open` or `done`) |
| PATCH | `/{id}/tasks/{taskId}` |
| GET, POST | `/{id}/notes` |

Errors come back as ProblemDetails.

## CI/CD

Pull requests build and test .NET and the web app, lint the Bicep and post a what-if to the run summary. A push to `main` runs the same checks, publishes the API image, deploys the Bicep and uploads the web app. CodeQL scans the code and Dependabot opens weekly updates.

GitHub logs in to Azure with OIDC: each run gets a short-lived token, so there is no client secret to store or leak. There are two identities. Pull requests can only read and run what-if. Only `main` can deploy.

### One-time setup

Run in PowerShell from the repo root, after `az login` and `gh auth login`. The resource group has to exist already.

```powershell
$rg    = "rg-careteam-dev"   # change if yours differs
$sub   = az account show --query id -o tsv
$ten   = az account show --query tenantId -o tsv
$scope = az group show -n $rg --query id -o tsv
# This repo uses GitHub's ID-based subject format. For a fork, get yours with:
#   gh api repos/OWNER/REPO/actions/oidc/customization/sub --jq .sub_claim_prefix
$repo  = "repo:justintelmo@5210209/careteam@1514976595"

# Custom role: read the resource group and run what-if, nothing else
@{ Name = "CareTeam What-If"; IsCustom = $true; Description = "Read and run what-if"
   Actions = @("*/read", "Microsoft.Resources/deployments/validate/action", "Microsoft.Resources/deployments/whatIf/action")
   AssignableScopes = @($scope) } | ConvertTo-Json | Set-Content role.json
az role definition create --role-definition role.json

function New-CareTeamIdentity($name, $subject, $role) {
    $appId = az ad app create --display-name $name --query appId -o tsv
    $spId  = az ad sp create --id $appId --query id -o tsv
    @{ name = "github"; issuer = "https://token.actions.githubusercontent.com"
       subject = $subject; audiences = @("api://AzureADTokenExchange") } | ConvertTo-Json | Set-Content cred.json
    az ad app federated-credential create --id $appId --parameters cred.json | Out-Null
    az role assignment create --assignee-object-id $spId --assignee-principal-type ServicePrincipal --role $role --scope $scope | Out-Null
    $appId
}

$prId     = New-CareTeamIdentity "careteam-github-pr"     "${repo}:pull_request"        "CareTeam What-If"
$deployId = New-CareTeamIdentity "careteam-github-deploy" "${repo}:ref:refs/heads/main" "Contributor"
Remove-Item role.json, cred.json

# Identifiers, not secrets, so they are repository variables
gh variable set AZURE_TENANT_ID        --body $ten
gh variable set AZURE_SUBSCRIPTION_ID  --body $sub
gh variable set AZURE_RESOURCE_GROUP   --body $rg
gh variable set AZURE_PR_CLIENT_ID     --body $prId
gh variable set AZURE_DEPLOY_CLIENT_ID --body $deployId
```

If a role assignment fails with "role not found", wait a minute and run that line again.

Then, on GitHub, open the `careteam-api` package, go to Package settings, Manage Actions access, and give this repo Write. Keep the package public so Container Apps can pull it.

## Design notes

**One container, partitioned by participant.** A participant's tasks and notes share a partition, so loading a chart stays cheap. Listing all participants has to cross partitions, which is fine at care-team scale.

**No keys outside local dev.** In Azure the API signs in with its managed identity. A connection string is accepted only in Development and only for localhost.

**Not done yet.** The API has no authentication.

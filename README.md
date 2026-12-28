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

## Design notes

**One container, partitioned by participant.** A participant's tasks and notes share a partition, so loading a chart stays cheap. Listing all participants has to cross partitions, which is fine at care-team scale.

**No keys outside local dev.** In Azure the API signs in with its managed identity. A connection string is accepted only in Development and only for localhost.

**Not done yet.** The API has no authentication.

# Testing

## Unit tests

`Pulsant.Api.Test` needs no network and runs in CI on every push and pull request:

```shell
dotnet test --project Pulsant.Api.Test/Pulsant.Api.Test.csproj
```

Every operation has a test that pins its exact HTTP method, path, query string and body, and one that maps a
response captured from the live API (sanitised: no real ticket text, service names or addresses). Skipped tests fail
the run (`failSkips`). `InventoryTests` keeps `docs/endpoints/*.md` and the Refit interfaces in step.

Coverage, as CI collects it:

```shell
dotnet build Pulsant.Api.Test/Pulsant.Api.Test.csproj
./Pulsant.Api.Test/bin/Debug/net11.0/Pulsant.Api.Test --coverage --coverage-settings "$PWD/coverage.config" --coverage-output-format cobertura --coverage-output coverage.cobertura.xml
```

(`--coverage-settings` must be an absolute path.)

## Integration tests

`Pulsant.Api.IntegrationTest` runs against the live Pulsant Customer API with a customer's own API key. Pulsant has no
sandbox, so the account is a production one:

```powershell
dotnet user-secrets set Pulsant:ApiKey <your API key> --project Pulsant.Api.IntegrationTest
dotnet test --project Pulsant.Api.IntegrationTest/Pulsant.Api.IntegrationTest.csproj
```

- Generate the key in the Pulsant customer portal. Generating a new key expires the old one at once.
- `Pulsant:BaseUrl` is optional and defaults to `https://portal.pulsant.com/api/`.
- The settings can also be environment variables (`Pulsant__ApiKey`). A missing key fails the tests with a message
  naming it; nothing is skipped.
- Never print, log or commit the API key.

### Safety rules

- The fixture's client is **read-only** (`IsReadOnly = true`): it refuses every POST, PUT and DELETE before sending it.
- **Never** run live: raising a ticket, replying to one, or adding or removing a ticket subscriber. Each reaches
  Pulsant's support staff (or emails the subscriber), and ticket creation is rate-limited. These are unit-verified only.
- The one live write is the service description round trip: it reads a service's description, sets a marked test
  value, reads it back, and restores the original in a `finally` block.

CI does not run the integration tests: that would need a customer's API key in every build.

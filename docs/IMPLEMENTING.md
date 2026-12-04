# Implementing endpoints

This is the contract for adding Pulsant Customer API operations to Pulsant.Api. The `info` category (`IInfo`,
`Models/Info/ApiVersion`, `PulsantClient.Info.cs`, `Groups/InfoTests`, `Info/InfoIntegrationTests`) is the worked
example; copy its shape.

## Source of truth

- The Pulsant Customer API documentation (in the customer portal at `https://portal.pulsant.com/api/`, signed in). It
  documents parameters and error codes but not response bodies, so response models come from responses captured from
  the live API (sanitised before they go into a test).
- `docs/endpoints/<category>.md` lists every documented operation, one row per path and method. When an operation is
  implemented, fill its row: `Client method` = `` `IInterface.Method` ``, `Test` = `` `TestClass.TestMethod` `` of the
  unit test that pins its request. `InventoryTests` checks that each named method exists with the row's verb and path
  (placeholder names ignored), each named test exists, every Refit method appears in a row, and every row of a category
  not in `docs/pending-categories.txt` is filled.
- A category leaves `docs/pending-categories.txt` once every row is filled.
- Two operations have documented POST aliases for clients that cannot send DELETE or PUT
  (`POST tickets/{id}/subscribers/{subscriber}/delete`, `POST services/{id}/edit`). Each alias is its own method, named
  `<Operation>ViaPostAsync`, documented as the POST form of the main method.

## What you may edit

Each category agent works only in its own files:

- `Pulsant.Api/Interfaces/I<Family>.cs`, `Pulsant.Api/Models/<Category>/`, `Pulsant.Api/PulsantClient.<Category>.cs`
- `Pulsant.Api.Test/Groups/<Family>Tests*.cs` and, if needed, `Pulsant.Api.Test/Support/<Category>TestKit.cs`
- `Pulsant.Api.IntegrationTest/<Category>/`
- the rows of `docs/endpoints/<category>.md`, and your category's line in `docs/pending-categories.txt`

Do **not** edit the core: `PulsantClient.cs`, `PulsantClientOptions*.cs`, `PulsantJson.cs`, the exceptions and error
mapper, `Handlers/`, `Serialization/`, the shared models in `Models/*.cs`, the shared test `Support/` files or `Core/`
tests. If you need a core change, stop and ask the lead, saying exactly what and why.

## Layout and naming

- Namespace root `Pulsant.Api`. Interfaces in `Pulsant.Api.Interfaces`; models in `Pulsant.Api.Models.<Category>`
  (`Info`, `Tickets`, `Services`), one public type per file. Never give a type the same name as its namespace's last
  segment (no `Tickets.Ticket`... is fine, but no `Models.Tickets.Tickets`).
- One interface per category: `ITickets`, `IServices`. `PulsantClient.<Category>.cs` holds one line per interface with
  an XML summary naming the path: `public ITickets Tickets => field ??= For<ITickets>();`.
- **Shared models in `Pulsant.Api.Models`** (reuse, do not duplicate): `PulsantObject` (keeps unmodelled properties in
  `AdditionalProperties`), `PulsantPage` (`Results`, `PreviousOffset`, `NextOffset`: derive each list response from it
  and add the list property, such as `IReadOnlyList<Ticket> Tickets`), `PageOptions` (`Limit`, `Offset`: derive each
  list's options from it).

## Interface methods

- Refit attribute paths are relative to the `api/` base URL, with no leading or trailing slash: `[Get("tickets/{id}")]`.
- Every method returns `Task` or `Task<T>`, takes a **required** `CancellationToken cancellationToken` last, and has no
  optional parameters (Sonar S2360). Optional query parameters travel in one nullable options object
  (`[Query] TicketListOptions? options`), optional body fields in the request model.
- Path values are escaped as one segment by Refit (`ops@example.com` becomes `ops%40example.com`); never build URLs by
  hand.
- Comma-separated list parameters (`status`, `filter`, `type`) are `IReadOnlyList<T>?` properties; Refit sends them as
  one comma-separated value. Small closed sets (ticket status, filter, order, team) are enums with `Unknown = 0` first
  and `[JsonStringEnumMemberName("wire")]` on the rest; the URL formatter uses those names too.
- Writes that return a model return it nullable (`Task<X?>`), since the API may answer without a body.
- Never return `HttpResponseMessage` or `ApiResponse<T>`: they bypass the error mapping.
- XML documentation on every public member: what the operation does, the verb and path in `<c>...</c>`, the documented
  defaults and limits, side effects (a new ticket or reply notifies Pulsant support; ticket creation is rate-limited and
  answers 403 when the limit is hit), and the documented error codes in `<remarks>`.

## Request and response models

- Request bodies are JSON (the API also takes form posts, which this library does not use). Put
  `[JsonPropertyName("wire")]` on **every** model property, request and response (`ApiSurfaceTests` enforces it), or
  `[AliasAs("wire")]` on query options. Required fields use `required`; everything else is nullable and omitted when
  `null`.
- Response models derive from `PulsantObject`. Model every field the live API returned; anything else stays in
  `AdditionalProperties`. IDs `long`, counts `int?`, booleans `bool?`, timestamps `DateTimeOffset?`, lists
  `IReadOnlyList<T>` defaulting to `[]`, strings `string?`. `PulsantJson.Options` reads loose types (`"1"`, `"true"`,
  quoted numbers, empty strings, epoch seconds), so do not add converters.

## What the live API returns (captured 2026-12-03, read-only GETs)

The documentation gives no response bodies; these shapes were captured from the live API. Field names are exact.

- **Errors:** `{"error": "<text>"}` with the documented status (the error mapper already reads it). Examples:
  404 `Ticket with given ID does not exist or you are not permitted to view`, 404
  `Service with given ID does not exist or you are not permitted to view`, 400
  `Invalid status given, must be one or more of: open, resolved, closed`, 400
  `Invalid order given, must be one of: updated, created`, 400
  `Invalid filter given, must be one or more of: mine, awaiting`, 400 `Limit is set too low`. An invalid API key gets
  400 with an empty `text/html` body (not 401).
- **Timestamps:** `created` and `updated` are `yyyy-MM-dd HH:mm:ss` in **UK local time**; `created-iso8601` is the same
  instant with its offset (`+00:00` or `+01:00`). Model `Created` from `created-iso8601` (the naive `created` stays in
  `AdditionalProperties`) and `Updated` from `updated` with
  `[JsonConverter(typeof(UkLocalDateTimeOffsetConverter))]`.
- **`GET tickets`:** `{results, previousoffset, nextoffset, tickets: [Ticket]}`. The `status` filter applies only to tickets
  with numeric IDs: `CS` tickets are listed whatever their status (verified 2026-12-04; `filter`, `search` and `order`
  were not checked for them). A comma-separated `status=resolved,closed` is accepted.
- **Ticket:** `id` (an integer such as `12345678`, **or** a string such as `CS1234567`: model it `string`,
  and take ticket IDs as `string ticketId` everywhere), `subject` string, `created`, `created-iso8601`, `status`
  (`open`, `resolved`, `closed`), `subscribers` (array of email strings), `awaiting` bool, `mine` bool, `updated`
  (absent on some tickets).
- **`GET tickets/{id}`:** `{results?, previousoffset?, nextoffset?, ticket: Ticket, events: [TicketEvent]}`. Tickets with
  numeric IDs carry the paging fields and honour `limit`, `offset` and `order` (verified); `CS` tickets omit the paging
  fields and ignore all three, returning every event in a fixed order (verified). Derive the response from `PulsantPage` (its `Results` is nullable for this reason).
- **TicketEvent:** `id` (an integer or a 32-character string: model it `string`), `created`, `created-iso8601`,
  `message` (string or null), `staff` (string or null), `customer` (string or null), `type` (only `Message` seen: keep it
  a `string`).
- **`GET services`:** `{results, previousoffset, nextoffset, services: [Service]}`; `type` filter is comma-separated
  (`services?type=crossconnect,cl_colo` works).
- **Service:** `id` integer, `type` string (for example `crossconnect`, `cl_colo`:
  an open set, keep it `string`), `title`, `description` (may be empty), `solution`, `state` (`live` seen: `string`),
  `canview` bool, `canedit` bool.
- **`GET services/{id}`:** `{service: Service, message: string, details: []}`. `message` was
  `This service type has no extra details to display` and `details` empty in every response seen, so
  model `Details` as `IReadOnlyList<JsonElement>` (documented as unmodelled).
- **Writes** were not run (tickets reach Pulsant staff). The documentation's PHP example reads the new ticket's ID from
  `response['ticket']['id']`, so `POST tickets` returns at least `{ticket: {id}}`: return a nullable model with a
  `Ticket` property. For replies, subscriber changes and description edits the body is unknown: return a nullable
  `PulsantObject`-derived result model whose `AdditionalProperties` hold whatever comes back, and say so in `<remarks>`.

## Tests (Pulsant.Api.Test, xUnit v3 + AwesomeAssertions)

- One test class per interface: `Pulsant.Api.Test/Groups/<Interface without I>Tests.cs`, split into partial files when
  it grows past about 300 lines.
- **Every operation** has a request test asserting the exact method, escaped path, query and body:

  ```csharp
  var call = await TestClient.CaptureAsync((client, ct) => client.Tickets.GetAsync(5, null, ct), TicketJson);
  call.ShouldBe(HttpMethod.Get, "/api/tickets/5");
  call.ShouldBe(HttpMethod.Post, "/api/tickets/5", body: """{"message":"x"}""");
  ```

  `ShouldBe` also checks the `Auth`, `Accept` and `User-Agent` headers.
- Every response model has a mapping test asserting **every** modelled field, from a sanitised live response (no real
  ticket text, names, emails, service names, addresses or IDs). Use `TestClient.ReadAsync`.
- Each interface has at least one error test per documented error code (`TestClient.ShouldFailAsync`).
- Every write has a read-only refusal test (`ShouldBeRefusedWhenReadOnlyAsync`), and every read a
  `ReadWhenReadOnlyAsync` test.
- Line and branch coverage of what you add must be 100%. No skipped tests, no `Thread.Sleep`, no network.
- Throwaway scripts and captured responses go under `temp/<your category>/` (git-ignored).

## Live verification (Pulsant.Api.IntegrationTest)

- Tests go under `Pulsant.Api.IntegrationTest/<Category>/` with `[Collection(PulsantTestGroup.Name)]` and
  `PulsantFixture`; `fixture.Client` is **read-only**. Cover every read.
- **Never** live: adding a ticket, replying, adding or removing a subscriber. They reach Pulsant's support staff.
- The only live write is the service description round trip (`fixture.CreateOptions(o => o.IsReadOnly = false)`):
  read the description, set a marked test value, read it back, restore the original in `finally`.
- Never print, log or commit the API key or real response bodies.

## Code quality

- Zero warnings (`TreatWarningsAsErrors`), XML docs on all public API, file-scoped namespaces, tabs, CRLF. Files written
  by tools are LF: run `dotnet format whitespace <project>` before building. Write C# with an editor tool, never a shell
  heredoc.
- Build only the projects you touched, then run the whole unit suite:
  `dotnet test --project Pulsant.Api.Test/Pulsant.Api.Test.csproj` (exit code 0 = all passed).

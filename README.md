# Pulsant.Api

[![NuGet](https://img.shields.io/nuget/v/Pulsant.Api.svg)](https://www.nuget.org/packages/Pulsant.Api)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)
[![.NET 11.0](https://img.shields.io/badge/.NET-11.0-512BD4.svg)](https://dotnet.microsoft.com/)
[![CI](https://github.com/panoramicdata/Pulsant.Api/actions/workflows/ci.yml/badge.svg)](https://github.com/panoramicdata/Pulsant.Api/actions/workflows/ci.yml)
[![Codacy Badge](https://app.codacy.com/project/badge/Grade/cd0d894caaff4773b1ee761a27392e46)](https://app.codacy.com/gh/panoramicdata/Pulsant.Api/dashboard)
[![Codacy Coverage](https://app.codacy.com/project/badge/Coverage/cd0d894caaff4773b1ee761a27392e46)](https://app.codacy.com/gh/panoramicdata/Pulsant.Api/dashboard)

> **Need help with APIs or .NET?** Panoramic Data are experts in APIs and .NET, and we can help with your development. [Contact us](https://www.panoramicdata.com/contact-us) or see our [software services](https://www.panoramicdata.com/services/software).

A typed, modern .NET client for the Pulsant Customer API (`https://portal.pulsant.com/api/`, version 2), built on Refit
and System.Text.Json: support tickets and the services on your account.

Supports .NET 11.0.

Pulsant.Api is an independent open-source project by Panoramic Data Limited. It is not made, endorsed or supported by
Pulsant Limited. Pulsant is a trademark of Pulsant Limited.

## Installation

```shell
dotnet add package Pulsant.Api
```

The package version line is 2.0, matching version 2 of the Pulsant Customer API.

## Quick start

```csharp
using Pulsant.Api;
using Pulsant.Api.Models.Tickets;

using var client = new PulsantClient(new PulsantClientOptions { ApiKey = apiKey });

var tickets = await client.Tickets.ListAsync(
	new TicketListOptions { Statuses = [TicketStatus.Open], Filters = [TicketFilter.Awaiting] },
	cancellationToken);

foreach (var ticket in tickets.Tickets)
{
	Console.WriteLine($"{ticket.Id} {ticket.Status} {ticket.Subject}");
}
```

Every group of operations is a property of `PulsantClient` (`Info`, `Tickets`, `Services`) that returns a Refit
interface. The client owns its `HttpClient`, is thread-safe and is meant to be long-lived; dispose it when you are done.

## Authentication

Generate an API key in the Pulsant customer portal. Generating a new key expires the old one at once, and a key cannot
be shown again afterwards, so store it somewhere safe such as a secrets manager.

The key is sent in the `Auth` header of every request, never in the URL. Every request also carries the
`Accept: application/json` and `User-Agent` headers the API requires; set `UserAgent` to identify your application.

```csharp
var options = new PulsantClientOptions
{
	ApiKey = apiKey,
	UserAgent = "MyApp/1.0",
	Timeout = TimeSpan.FromSeconds(30)
};
```

An invalid or expired key is answered with `400 Bad Request` and an empty body, not `401`.

## Examples

### Tickets

```csharp
using Pulsant.Api.Models.Tickets;

// One ticket, with its events (messages), newest first.
var details = await client.Tickets.GetAsync(
	"12345678",
	new TicketDetailsOptions { Order = TicketEventOrder.Newest, Limit = 20 },
	cancellationToken);

foreach (var ticketEvent in details.Events)
{
	Console.WriteLine($"{ticketEvent.Created:u} {ticketEvent.Staff ?? ticketEvent.Customer}: {ticketEvent.Message}");
}

// Raise a ticket: this reaches Pulsant's support team.
var created = await client.Tickets.CreateAsync(
	new TicketCreateRequest
	{
		Subject = "Cross connect down",
		Message = "The cross connect to rack A12 has been down since 09:00.",
		Team = TicketTeam.Support,
		Email = "ops@example.com;noc@example.com",
		ServiceId = 1000001
	},
	cancellationToken);
Console.WriteLine($"Raised ticket {created?.Ticket?.Id}");

await client.Tickets.ReplyAsync("12345678", new TicketReplyRequest { Message = "Thanks, all working now." }, cancellationToken);
await client.Tickets.AddSubscriberAsync("12345678", new TicketSubscriberRequest { Subscriber = "noc@example.com" }, cancellationToken);
await client.Tickets.RemoveSubscriberAsync("12345678", "noc@example.com", cancellationToken);
```

Ticket IDs are strings: Pulsant uses both numbers (`12345678`) and prefixed IDs (`CS1234567`). Tickets with prefixed IDs
return every event whatever the order and paging options, and are listed whatever the status filter.

### Services

```csharp
using Pulsant.Api.Models.Services;

var services = await client.Services.ListAsync(new ServiceListOptions { Types = ["crossconnect"] }, cancellationToken);

var service = await client.Services.GetAsync(services.Services[0].Id, cancellationToken);
Console.WriteLine($"{service.Service?.Title}: {service.Service?.Description}");

await client.Services.UpdateDescriptionAsync(
	service.Service!.Id,
	new ServiceDescriptionRequest { Description = "Primary uplink" },
	cancellationToken);
```

### API version

```csharp
var version = await client.Info.GetVersionAsync(cancellationToken);
Console.WriteLine(version.Version);
```

### Paging

List responses carry `Results`, `PreviousOffset` and `NextOffset`. Pass `NextOffset` back as `Offset` until it is
`null`:

```csharp
var options = new TicketListOptions { Statuses = [TicketStatus.Open, TicketStatus.Resolved, TicketStatus.Closed], Limit = 100 };
while (true)
{
	var page = await client.Tickets.ListAsync(options, cancellationToken);
	foreach (var ticket in page.Tickets)
	{
		Console.WriteLine(ticket.Id);
	}

	if (page.NextOffset is not { } next)
	{
		break;
	}

	options.Offset = next;
}
```

### Timestamps

Pulsant sends some timestamps without an offset, in UK local time. The client reads those as UK time (GMT or BST), so
every `DateTimeOffset` it returns is the correct instant.

## Read-only mode

Set `IsReadOnly = true` to have the client refuse, before anything is sent, every request other than a GET: raising a
ticket, replying, changing subscribers and editing a service description. A refused request raises
`PulsantReadOnlyException`.

```csharp
using var readOnly = new PulsantClient(new PulsantClientOptions { ApiKey = apiKey, IsReadOnly = true });
```

## Errors and retries

- A non-success response raises `PulsantApiException`, with `StatusCode` and Pulsant's error text as the message (for
  example `404`: `Ticket with given ID does not exist or you are not permitted to view`).
- Redirects are raised as `PulsantApiException`, not followed, so the API key never travels to another host.
- 429 and 503 are retried for any verb, honouring `Retry-After` up to `MaxRetryDelay`; other 5xx responses only for
  idempotent verbs; connections that could not be established for any verb. 403, which Pulsant also uses when ticket
  creation is rate-limited, is never retried.
- A request that exceeds `Timeout` raises `TimeoutException`; cancellation raises `OperationCanceledException`.

## Coverage

Every operation in the Pulsant Customer API documentation is implemented. The two documented POST alternatives are
methods of their own, for networks that block DELETE or PUT.

| Area | Operation | Method |
|---|---|---|
| Info | `GET version` | `Info.GetVersionAsync` |
| Tickets | `GET tickets` | `Tickets.ListAsync` |
| | `POST tickets` | `Tickets.CreateAsync` |
| | `GET tickets/{id}` | `Tickets.GetAsync` |
| | `POST tickets/{id}` | `Tickets.ReplyAsync` |
| | `POST tickets/{id}/subscribers` | `Tickets.AddSubscriberAsync` |
| | `DELETE tickets/{id}/subscribers/{subscriber}` | `Tickets.RemoveSubscriberAsync` |
| | `POST tickets/{id}/subscribers/{subscriber}/delete` | `Tickets.RemoveSubscriberViaPostAsync` |
| Services | `GET services` | `Services.ListAsync` |
| | `GET services/{id}` | `Services.GetAsync` |
| | `PUT services/{id}` | `Services.UpdateDescriptionAsync` |
| | `POST services/{id}/edit` | `Services.UpdateDescriptionViaPostAsync` |

### Verification status

- Every read, and editing a service description (both the PUT and the POST form), is verified against the live API.
- Raising a ticket, replying and changing subscribers are unit-verified only: each reaches Pulsant's support staff, so
  they are never run in tests. Their response models keep anything unexpected in `AdditionalProperties`.

## Quality

- 100% line and branch coverage by unit tests, which pin every request's method, path, query and body.
- Zero warnings with `TreatWarningsAsErrors`, nullable reference types, and analysed by Codacy and CodeQL.
- See [docs/TESTING.md](docs/TESTING.md) to run the integration tests against your own account.

## Contributing

See [CONTRIBUTING.md](CONTRIBUTING.md). Security issues: see [SECURITY.md](SECURITY.md).

## License

MIT. See [LICENSE](LICENSE).

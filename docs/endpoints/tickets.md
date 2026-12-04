# Tickets

From the Pulsant Customer API documentation (portal.pulsant.com/api, Tickets section).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `tickets` | `ITickets.ListAsync` | `TicketsTests.ListAsync_SendsTheFiltersOrderAndPaging` |
| POST | `tickets` | `ITickets.CreateAsync` | `TicketsTests.CreateAsync_SendsPostWithEveryField` |
| GET | `tickets/{id}` | `ITickets.GetAsync` | `TicketsTests.GetAsync_SendsTheOrderAndPaging` |
| POST | `tickets/{id}` | `ITickets.ReplyAsync` | `TicketsTests.ReplyAsync_SendsPostWithTheMessage` |
| POST | `tickets/{id}/subscribers` | `ITickets.AddSubscriberAsync` | `TicketsTests.AddSubscriberAsync_SendsPostWithTheAddress` |
| DELETE | `tickets/{id}/subscribers/{subscriber}` | `ITickets.RemoveSubscriberAsync` | `TicketsTests.RemoveSubscriberAsync_SendsDeleteWithTheEscapedAddress` |
| POST | `tickets/{id}/subscribers/{subscriber}/delete` | `ITickets.RemoveSubscriberViaPostAsync` | `TicketsTests.RemoveSubscriberViaPostAsync_SendsPostToDelete` |

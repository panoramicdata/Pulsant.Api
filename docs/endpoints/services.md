# Services

From the Pulsant Customer API documentation (portal.pulsant.com/api, Services section).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `services` | `IServices.ListAsync` | `ServicesTests.ListAsync_SendsTheFiltersAndPaging` |
| GET | `services/{id}` | `IServices.GetAsync` | `ServicesTests.GetAsync_SendsGet_AndMapsTheDetails` |
| PUT | `services/{id}` | `IServices.UpdateDescriptionAsync` | `ServicesTests.UpdateDescriptionAsync_SendsPutWithTheDescription` |
| POST | `services/{id}/edit` | `IServices.UpdateDescriptionViaPostAsync` | `ServicesTests.UpdateDescriptionViaPostAsync_SendsPostToEdit` |

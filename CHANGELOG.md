# Changelog

## Unreleased

## 2.0

Initial release.

- Typed Refit client for the Pulsant Customer API (version 2) on System.Text.Json, covering every documented
  operation: the API version; tickets (list, view with events, raise, reply, add and remove subscribers); and services
  (list, view with details, edit the description). The two documented POST alternatives to DELETE and PUT are methods of
  their own.
- API key in the `Auth` header, never in the URL; the required `Accept` and `User-Agent` headers on every request;
  redirects raised rather than followed.
- Ticket IDs as strings (Pulsant uses both numeric and `CS`-prefixed IDs); offset-less UK local timestamps read as the
  correct instant.
- `IsReadOnly` mode that refuses every request other than a GET before it is sent.
- Retries for 429 and 503 (honouring `Retry-After`), other 5xx on idempotent verbs, and connection failures; 403 is never
  retried.
- Reads and editing a service description are verified against the live API; ticket writes are unit-verified only.

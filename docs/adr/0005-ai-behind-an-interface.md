# 0005. AI features behind a provider-neutral interface

Date: 2026-11-28 · Status: Accepted

## Context
Two AI features are planned: suggesting a category for an imported transaction, and a
plain-language monthly summary. AI must be optional, the API key must stay out of source
control, and the app must work when the provider is unavailable.

## Decision
Define an `IAiService` interface in Domain and implement it in
Infrastructure. Claude via the Anthropic API is the first implementation. A `NullAiService`
is registered when AI is disabled or no key is configured. The key comes from user secrets
locally and from environment variables or app settings in the cloud, never from
`appsettings.json`.

## Consequences
- Tests use a fake `IAiService`; no network calls in CI.
- Switching providers means adding an implementation, not changing callers.
- Cost and privacy risks: cap tokens per call, set a spend limit in the provider console,
  and send only the fields the feature needs (fake data only).

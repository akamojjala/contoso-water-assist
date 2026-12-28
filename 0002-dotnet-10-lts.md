# 2. Stay on .NET 10

- **Status:** accepted
- **Date:** 2026-12-27

## Context

.NET 11 was released in November 2026. .NET 10 is the current long-term support release.

## Decision

Target .NET 10, pinned in `global.json` and `Directory.Build.props`.

## Consequences

- Security fixes for the full support period without a forced upgrade.
- We review the choice when the next long-term support release ships.

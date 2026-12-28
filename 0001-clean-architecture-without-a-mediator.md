# 1. Clean Architecture, with plain handlers instead of a mediator library

- **Status:** accepted
- **Date:** 2026-12-27

## Context

The assistant depends on services that change often: AI models, search and identity. The rules about accounts and
claims change slowly and must be right. Both the API and other hosts (jobs, an MCP server) need the same rules.

## Decision

Four layers, with dependencies pointing inwards only:

- **Domain:** accounts, claims, conversations and their rules. No packages.
- **Application:** one handler per use case, and the interfaces it needs.
- **Infrastructure:** SQL, Azure OpenAI, Azure AI Search. Implements those interfaces.
- **Hosts:** API, web, MCP server and jobs. They translate the outside world into use cases.

Each use case is a plain class with a `HandleAsync` method, injected where it's needed. There is no mediator library.

## Consequences

- We can test every rule without a database or a model.
- Swapping a provider touches Infrastructure only.
- Go to Definition takes you straight from an endpoint to its handler. The cost: we write cross-cutting code
  (auditing, limits) explicitly instead of in a pipeline.
- Architecture tests fail the build if a layer points the wrong way.

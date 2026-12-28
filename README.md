# Contoso Water Assist

A customer assistant for a fictional water company. It answers policy questions with checked sources, and helps
signed-in customers with their own account. Anything that changes an account waits for the customer's approval.

## Run it

1. Open `ContosoWater.Assist.slnx` in Visual Studio 2026.
2. Build the solution (Ctrl+Shift+B).
3. Run the tests (Test > Run All Tests).

## Find your way around

| Folder | What's inside |
| --- | --- |
| `src` | The application: domain, use cases, infrastructure, API, web host, jobs |
| `web` | The React front end |
| `tests` | Unit, architecture, integration and answer-quality tests |
| `infra` | Azure resources as Bicep, and deployment scripts |
| `docs/adr` | Decisions we made, and why |

## Working agreement

- Work on a short branch and open a pull request. `main` is always releasable.
- A change to a rule comes with a test for that rule.
- A decision that is hard to reverse gets a record in `docs/adr`.
- Secrets never go in the repo. Locally they live in user secrets; in Azure, apps sign in with managed identities.

# Contoso Water Assist: the design

## Who it's for

- **Household customers** ask about bills, leaks, meters and water quality. Signed in, they also see their balance, send
  meter readings and claim a leak allowance.
- **Advisers in the contact centre** get fewer simple calls, and use our policy search in their own assistant.
- **The content team** owns the policies. A changed policy is live the same day, after a review.

## What "good" means

We chose these numbers before writing code. The last column says how we check each one.

| Quality | Target | How we know |
| --- | --- | --- |
| Speed | Half of the answers within 4 seconds, 95% within 8 | Workbook, alert `answers-are-slow` |
| Load | 5,000 questions a day, 50 at the same moment | Load check on test |
| Availability | 99.5% a month, which allows 3.6 hours down | Alert `customers-see-errors` |
| Answer quality | 85% of the test questions right, no invented source shown | Quality gate on every pull request |
| Cost | Under half a cent (US) per answer, with a hard daily limit | Workbook, alert `ai-spend-is-high` |
| Security | No secrets, no tokens in the browser, OWASP Top 10 for LLMs covered | `docs/security-review.md` |
| Privacy | Conversations deleted after 30 days, no customer text in telemetry | Nightly job, automated test |
| Recovery | Back to the previous version in 15 minutes, database restored within 4 hours | Practised on test, twice a year |
| Accessibility | WCAG 2.2, level AA | Automated checks, and a keyboard test before each release |

## The parts

| Part | What it does | Who can reach it |
| --- | --- | --- |
| Web host | Serves the React app, signs customers in, forwards calls to the API | Everyone |
| API | The rules, the answers and the assistant | The web host only |
| MCP server | Policy search for other teams' assistants | Applications we gave a role |
| Jobs | Database updates, indexing, clean-up, reports | Started by the pipeline or a schedule |
| Azure SQL | Accounts, claims, conversations, counters, sessions | Our apps, each with its own role |
| Azure AI Search | The published policies, in passages | Our apps |
| Azure OpenAI, Prompt Shields | The model, and the check for attacks | Our apps |

## What it costs

With 5,000 questions a day: about $13 a day for the model (2,000 tokens in and 250 out per answer), and about $10 a day for
everything else in production. The daily limit on the model is $20. These are our own estimates from list prices in
December 2026. The Azure pricing calculator has today's.

## Decisions

Each one that is hard to reverse has a record in [docs/adr](adr).

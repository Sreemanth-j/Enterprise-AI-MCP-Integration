# Security model for AI-facing tools

This sample deliberately starts with a read-only tool contract.

## Guardrails
- Treat tool arguments and model-generated content as untrusted input.
- Validate identifiers and apply authorization in the application service.
- Expose narrow business operations; never provide arbitrary SQL or shell execution.
- Return only the minimum data required for the task.
- Keep credentials in a secret manager and use workload identity where available.
- Record tool name, caller identity, outcome, and correlation ID without logging sensitive payloads.
- Require a human approval step before consequential writes or external side effects.

## Current status
The repository contains transport-independent C# contracts and a sample read-only tool class. It is not yet connected to an MCP server SDK or an AI client. The SDK and protocol version will be selected and pinned before the protocol host is implemented.

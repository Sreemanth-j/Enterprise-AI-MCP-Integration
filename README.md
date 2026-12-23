# Enterprise AI and MCP Integration with .NET

An exploratory portfolio project showing how a .NET application can expose carefully scoped business capabilities to AI clients through the Model Context Protocol (MCP).

## Goals
- Demonstrate MCP concepts using a .NET service.
- Expose narrowly scoped tools with validated inputs and outputs.
- Apply authentication, authorization, and least-privilege access.
- Separate AI-facing orchestration from core business logic.
- Document safety, auditability, and failure handling.

## Planned stack
C#, .NET, ASP.NET Core, an MCP-compatible SDK, structured logging, and automated tests. SDK and protocol versions will be pinned during implementation.

## Design principles
- Never expose secrets or unrestricted database access to an AI tool.
- Validate tool inputs and enforce authorization in the service.
- Return minimal, structured data.
- Avoid logging sensitive payloads.
- Require explicit approval for consequential external actions.

## Roadmap
- [ ] Select and document MCP SDK/protocol version
- [ ] Build a minimal read-only example tool
- [ ] Add validation and authorization
- [ ] Add audit logging and error handling
- [ ] Add tests and a local client walkthrough
- [ ] Document deployment and security boundaries

This is an educational sample, not a production-ready agent platform. All code will be original portfolio work.

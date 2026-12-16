# Stage 5 — Backend and integrations

The MVP is local-first: no hosted API server, database, or account system is required. A user configures an OpenAI-compatible vision endpoint and supplies their own API key. The key is encrypted with Windows DPAPI for the current user.

Only an explicit Capture & plan action sends a screenshot and instruction to the configured provider. Provider-side retention and processing are governed by that provider's policies. Future hosted features should be opt-in and documented separately.
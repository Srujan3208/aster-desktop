# Stage 2 — Architecture

The application is a local WPF desktop client targeting .NET Framework 4.8.1. Services are separated for screen capture, model planning, safety validation, input execution, speech recognition, and settings. There is no hosted backend or database in the MVP.

The model returns JSON with `message` and `actions`. Supported action shapes are click `{type,x,y}`, type `{type,text}`, press `{type,key}`, and wait `{type,milliseconds}`. Plans are validated before display and require explicit user approval before execution.
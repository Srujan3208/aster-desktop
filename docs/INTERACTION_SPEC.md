# Interaction specification

## Core task flow
```mermaid
flowchart TD
 A[User enters request] --> B[User chooses Capture & plan]
 B --> C[Capture one screen snapshot]
 C --> D[Show preview and disclose transmission]
 D --> E[Receive model proposal]
 E --> F[Validate schema and local policy]
 F -->|Invalid| G[Show blocked plan and reason]
 F -->|Valid| H[Show ordered actions]
 H --> I{User decision}
 I -->|Reject| J[Discard plan]
 I -->|Approve| K[Execute allowlisted actions]
 K --> L{Execution result}
 L -->|Complete| M[Show completion]
 L -->|Stop / cancel| N[Stop and show partial result]
 L -->|Error| O[Show error and safe recovery]
```

## Interaction contracts
| Control | Input | Expected behavior | Guard |
|---|---|---|---|
| New session | Click / keyboard | Clear transient conversation and pending plan | Never erase settings |
| Request composer | Text | Accept multi-line natural language | Enforce request length |
| Voice | Click | Start/stop speech recognition | Never record silently |
| Capture & plan | Click | Capture one screen and request a plan | Disclose transmission; prevent duplicate submission |
| Approve & run | Click | Execute displayed validated plan | Fresh explicit approval |
| Stop | Click / emergency shortcut | Cancel current execution | Works while running |
| Settings | Click | Open endpoint/model/key settings | Secret remains masked |
| Activity history | Click | Show only history actually implemented | Do not imply persistence if absent |

## Keyboard baseline
- Tab / Shift+Tab: traverse controls in logical reading order.
- Enter / Space: activate focused buttons.
- Shift+Enter: insert line break in composer.
- Escape: dismiss a non-destructive transient dialog or stop voice listening; never the only emergency stop.
- Ctrl+Alt+Pause: global emergency stop, with an in-app reminder.
- Focus is visible and not indicated by color alone.

## Error handling
Identify the failed operation, give a concise explanation, and state whether any desktop action may already have occurred. Never automatically retry a non-idempotent computer action. Network retries may be offered before execution; execution retries require a fresh plan review and approval.

## Consent boundaries
Keep four concepts distinct: (1) capture consent, (2) external model transmission disclosure, (3) plan approval, and (4) execution status. Consent for one operation is not consent for another.

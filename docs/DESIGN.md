# Stage 3 — Product and interaction design

## Design direction
Aster Desktop is an independent, local-first Windows assistant. Its visual language is original: graphite surfaces, restrained slate borders, warm-white text, and a lime action accent. It must not reproduce another product's exact screen composition, logo, icons, copy, or proprietary assets.

### Principles
1. Intent before action: request, captured context, proposed steps, and execution state remain distinct.
2. Visible consent: screen capture is explicit; external model transmission is disclosed; execution requires separate approval.
3. Explicit status: ready, capturing, planning, awaiting review, running, stopped, and failed are visibly labelled.
4. Nearby recovery: stop/cancel and error recovery remain available.
5. Desktop readability: resizable layouts, sensible minimum dimensions, scalable text, and scrollable content prevent clipping.
6. Keyboard/pointer parity: all primary operations are reachable without a mouse.
7. No false confidence: model output is an untrusted proposal, not verified fact or guaranteed-safe automation.

## Design tokens
| Token | Value | Usage |
|---|---|---|
| Canvas | `#101216` | Window background |
| Surface | `#191D24` | Main cards and work areas |
| Surface elevated | `#202631` | Messages and secondary panels |
| Border | `#2A323D` | Card boundaries |
| Border strong | `#394351` | Inputs and focus |
| Text primary | `#F4F6F8` | Main copy |
| Text secondary | `#AAB3BE` | Descriptions |
| Text muted | `#75808D` | Metadata only |
| Accent | `#B7F36B` | Primary action and positive status |
| Danger | `#C85B63` | Stop and blocked states |

Use accent sparingly. Danger is never decorative.

## Typography and spacing
- Segoe UI/system UI; no decorative display font.
- Window title 24 px semibold; card title 16–18 px; body 13–14 px; metadata 10–11 px.
- Never use metadata-sized text for warnings, instructions, or consent.
- Spacing scale: 4, 8, 12, 16, 24, 32 px.
- Interactive targets at least 36 px high; prefer 40–44 px for primary actions.
- Wrap long model output.

## Main workspace information architecture
1. Navigation rail: brand mark, New session, Computer control, Activity history, Settings, and approval explanation.
2. Workspace header: title, one-line guidance, textual system status paired with an indicator.
3. Conversation/request panel: history above a fixed composer with voice, capture-and-plan, and stop.
4. Screen snapshot panel: preview of last user-triggered capture and explicit empty/loading/error states.
5. Action plan panel: ordered actions, count, validation messages, and separate approval.
6. Safety footer: plain-language reminder and emergency-stop shortcut.

Preserve the two-column work area at desktop widths. At narrower widths, stack snapshot and plan below conversation rather than compressing text. Avoid horizontal scrolling during normal operation.

## Component behavior

### Navigation
- New session clears transient session UI only; it does not delete settings or user files.
- Active navigation uses contrast and text, not color alone.
- Settings is reachable from rail and workspace header.

### Composer
- Multi-line input grows to a bounded height, then scrolls internally.
- Shift+Enter inserts a newline. Any submit shortcut must be visible and documented.
- Disable duplicate submission while planning.
- Voice clearly indicates listening and offers stop.
- Capture disclosure stays adjacent to capture action and readable.

### Snapshot
- Empty, capturing, captured, and failed states have distinct messages.
- Preview the image before proceeding with a plan.
- No continuous capture/background upload is implied.
- Explain when the snapshot is transmitted to the configured provider.

### Plan review
- Actions are numbered and described in plain language.
- Show type and target; raw coordinates/key codes are secondary diagnostics.
- Invalid/unsupported actions are shown as blocked, not silently omitted.
- Approval is enabled only for a validated non-empty plan.
- Approval is separate from capture and planning.
- While running, show progress and keep Stop available.
- Completion, cancellation, and failure are explicit terminal states.

### Settings
- Explain that endpoint and model are user-configured.
- Mask API key; never render stored secret back into the UI.
- Explain DPAPI CurrentUser protection.
- Validate endpoint and model before saving; show actionable errors.

## Responsive behavior
- Default window approximately 1380 × 820 logical pixels.
- Validate minimum dimensions against the two-column layout; use a deliberate breakpoint if supporting narrower widths.
- Use star sizing and scroll viewers for growing content.
- Conversation and action plans scroll independently.
- Test Windows display scaling at 100%, 125%, 150%, and 200%.
- Avoid fixed heights for text-heavy content.

## Visual states
| State | Label | Primary affordance |
|---|---|---|
| Ready | Ready | Enter request / Capture & plan |
| Capturing | Capturing screen | Cancel if supported |
| Planning | Preparing plan | Cancel |
| Awaiting review | Review required | Inspect / approve or reject |
| Running | Running actions | Stop |
| Completed | Completed | New session |
| Stopped | Stopped | Review result / new session |
| Failed | Needs attention | Read error / safe retry |

## Acceptance criteria
- [ ] Primary controls have visible labels and keyboard focus.
- [ ] Capture disclosure is readable without hovering.
- [ ] Snapshot and action plan remain visible at normal desktop dimensions.
- [ ] Model response never executes without separate approval.
- [ ] Stop remains accessible during execution.
- [ ] Empty, loading, success, stopped, and error states are designed.
- [ ] Long text and large plans do not clip.
- [ ] UI is usable at supported Windows scaling settings.
- [ ] No copied product screen, logo, proprietary asset, or affiliation claim.

## Current implementation assessment
The existing WPF shell has navigation, composer, explicit capture, snapshot preview, action plan, approval, and emergency-stop reminder. This is a baseline, not release-ready UX. Responsive stacking, full status-state coverage, accessible names/focus treatment, per-action risk explanation, and robust keyboard navigation remain implementation and verification work for later build/test stages.

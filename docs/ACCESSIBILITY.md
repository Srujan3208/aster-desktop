# Accessibility and usability checklist

## Windows desktop accessibility
- Give every interactive control a meaningful AutomationProperties.Name and, where needed, HelpText.
- Preserve predictable Tab order and avoid focus traps.
- Provide visible keyboard focus with sufficient contrast.
- Do not use color as the only state signal; pair it with labels and/or icons.
- Ensure text contrast against graphite surfaces.
- Support Windows text scaling and high-DPI layout without clipped labels.
- Give images and non-text status indicators accessible descriptions.
- Announce changing status and errors through an appropriate WPF accessible status mechanism where supported.
- Prefer standard Windows controls so assistive technologies can identify them.
- Keep stop/cancellation reachable during long operations.

## Manual verification matrix
| Scenario | Expected result |
|---|---|
| Keyboard-only navigation | All actions reachable in logical order |
| Screen reader | Controls and status have useful names |
| 200% display scaling | No clipped or overlapping controls |
| Long request/response | Text wraps and scrolls |
| Large action plan | Plan remains independently scrollable |
| Dialog closes | Focus returns to invoking control |
| Error state | Error is visible and announced |
| Running state | Stop remains enabled and discoverable |

## UI Automation safety boundary
Aster exposes ephemeral identifiers only for visible, enabled, named foreground controls that support InvokePattern. It does not read text/value patterns and excludes password, edit and document subtrees. The identifier is valid only for the current foreground-window observation; stale or changed-window references must fail closed. This limited adapter does not replace keyboard accessibility testing.

## Known gaps
The current XAML has not been verified with Narrator or multiple display scale factors. Some controls rely on visible Content rather than explicit AutomationProperties. A dedicated responsive breakpoint and high-contrast theme are not yet implemented. These are engineering acceptance items, not claims of completion.

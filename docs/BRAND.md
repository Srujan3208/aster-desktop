# Stage 9 — Aster brand system

**Status:** Brand foundation complete. This defines an original identity; it is not trademark clearance or launch approval.

## Brand definition
- **Name:** Aster Desktop; short name: Aster.
- **Descriptor:** Independent Windows desktop assistant.
- **Tagline:** **Your desktop. Your call.**
- **Promise:** Turn a clear desktop task into a visible, reviewable action plan while keeping observation and consequential actions under user control.
- **Personality:** Calm, capable, direct, respectful, transparent and practical.
- **Brand idea:** An aster is a star. The four-point spark represents orientation and assistance—not omniscience or autonomous authority.

Aster is an independent community project, not an official OpenAI product and not affiliated with OpenAI. Never imply endorsement, certification or partnership without written authorization.

## Positioning and voice
**One-line introduction:** Aster is an independent Windows desktop assistant that helps you inspect a screen, review a proposed workflow and approve supported actions.

**Short description:** Describe a desktop task in your own words. Aster can capture a screen snapshot when you request it, prepare a structured action plan, and wait for your approval before supported actions run. You can stop execution at any time.

| Principle | Prefer | Avoid |
|---|---|---|
| Clear | “Review the proposed steps before running them.” | “Aster autonomously handles everything.” |
| Honest | “This action is not supported yet.” | “It can operate any application.” |
| In-control | “Capture screen” / “Approve & run” | Hidden consent or implied permission |
| Calm | “The provider returned HTTP 429. Try again later.” | Hype, blame or alarm |
| Specific | “A still screenshot is sent to your configured provider after consent.” | Vague “your data is safe” guarantees |

Use sentence case, short sentences, concrete verbs and plain-language safety explanations. A model-generated plan is an untrusted proposal, not a verified fact or guarantee.

## Visual identity

The visual system extends the existing WPF implementation and Stage 3 tokens. Do not create a competing palette.

| Token | Hex | Role |
|---|---|---|
| Night Canvas | `#101216` | Application background |
| Graphite Surface | `#191D24` | Main panels |
| Raised Slate | `#202631` | Secondary panels |
| Slate Border | `#2A323D` | Quiet boundaries |
| Strong Border | `#394351` | Inputs and focus |
| Starlight | `#F4F6F8` | Primary text |
| Moon Grey | `#AAB3BE` | Secondary text |
| Muted Slate | `#75808D` | Metadata |
| Aster Lime | `#B7F36B` | Primary action, focus, positive state |
| Signal Rose | `#C85B63` | Stop and blocked state |

Use lime purposefully, not as a large decorative fill. Never communicate status by color alone. Contrast must be verified in the actual app before release.

### Typography and layout
- Segoe UI/system UI; use installed system fonts.
- Wordmark: uppercase “ASTER”, restrained semibold; descriptor in small uppercase.
- Follow `docs/DESIGN.md`: 24 px window title, 16–18 px card titles, 13–14 px body, 10–11 px metadata.
- Use the existing 4/8/12/16/24/32 px spacing rhythm, rounded panels and visible keyboard focus.
- Avoid decorative display fonts, excessive glow and low-contrast gradients.

## Logo and mark
The original mark is a four-point spark with a central core inside a rounded graphite tile. It is an orientation metaphor, not a star-rating symbol.

- Master vector: [`../assets/aster-mark.svg`](../assets/aster-mark.svg).
- Pair the mark with “ASTER” for primary lockups; mark-only is for compact app-icon contexts where the product name appears elsewhere.
- Preserve aspect ratio and clear space equal to at least one central-core width.
- Do not stretch, rotate, redraw, add shadows or combine with third-party marks.
- Do not use OpenAI/ChatGPT marks, Skydive assets or treatments implying official affiliation.

## Product language

| Context | Preferred wording |
|---|---|
| Product | Aster Desktop |
| Observation | Capture screen |
| Consent | “A still screenshot and limited accessibility labels are sent to your configured provider after you consent.” |
| Model output | Proposed action plan |
| Execution | Approve & run |
| Cancellation | Stop |
| Manual takeover | “Execution stopped because you interacted with the computer.” |
| Maturity | Preview / early Windows foundation |

Do not claim “live vision”, “real-time video”, “full-duplex voice”, “works with every app”, “unattended”, “production-ready” or “secure by design” as current capabilities.

## Asset conventions
- Store original identity source files under `assets/`; document ownership, purpose, format and license.
- Prefer SVG for simple marks and PNG for raster exports.
- Do not commit unlicensed marks, copied product screenshots or synthetic UI images presented as real screenshots.
- Keep actual UI strings in source resources; this document is the copy reference.

## Acceptance checklist
- [x] Name, descriptor, promise and tagline defined.
- [x] Original vector mark created in the repository.
- [x] Palette and typography aligned with the current WPF theme.
- [x] Voice, UI language and unsupported claims documented.
- [x] Non-affiliation statement preserved.
- [ ] Trademark/name clearance before commercial use.
- [ ] App icon, installer artwork and screenshots reviewed in packaged app.
- [ ] Contrast and scaling verified on supported Windows devices.

The final three items are commercial/release gates, not missing brand-foundation work.

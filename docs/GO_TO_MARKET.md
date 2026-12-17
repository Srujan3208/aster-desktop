# Stage 8 — Entrepreneur and go-to-market strategy

**Status:** Strategy baseline complete. This is a validation plan and set of pricing hypotheses, not evidence of product-market fit, revenue, customer demand or legal approval.

## 1. Product thesis

**Aster Desktop helps Windows users complete repetitive, visible desktop workflows through natural-language instructions, with the user retaining control of observation and every consequential action.**

Aster should not launch as a generic “AI that can do anything on your PC.” That promise is too broad for the current capability set and creates avoidable trust and safety expectations.

### Initial problem to solve

People repeat small GUI workflows across desktop applications: navigate to a known place, locate visible information, fill low-risk text, organize a routine workflow, or carry out a sequence of reversible steps. Existing macro tools require users to design rigid scripts; general chat assistants may explain what to do without operating the user's desktop. Aster's intended wedge is a visible, reviewable plan followed by user-approved execution.

**Launch promise (only after the relevant capabilities pass acceptance):**
“Describe a routine desktop task. Review the proposed steps. Approve them—or stop at any time.”

Do not market continuous live perception, full-duplex voice, arbitrary app control, unattended operation, guaranteed task success or feature parity until those capabilities are implemented and independently tested.

## 2. Target customers and sequencing

### Beachhead — Windows power users and technical early adopters

- **Who:** developers, IT support staff, QA testers, analysts and technically confident Windows users.
- **Pain:** repetitive navigation and low-risk multi-step GUI actions; existing macro scripts are brittle or time-consuming to maintain.
- **Why first:** they can configure an API endpoint, understand model costs, report reproducible defects and tolerate an early product when limitations are clear.
- **Buying trigger:** reliable time savings on a recurring workflow, without surrendering control of the desktop.
- **Do not target initially:** users expecting unattended operation, regulated/high-impact workflows, or a no-setup consumer assistant.

### Second segment — Small teams with repeatable internal desktop processes

- **Who:** small operations, support, back-office and QA teams using Windows applications.
- **Pain:** repeated low-risk UI workflows and inconsistent manual execution.
- **Need before selling:** team policy profiles, managed configuration, signed installer, admin controls, support process, security review and documented update lifecycle.
- **Commercial motion:** design partners and paid onboarding/support, not a broad enterprise license promise today.

### Later segments

- General consumers: only after installation, accessibility, recovery and usability are substantially improved.
- Education: potential use for demonstrations and low-risk administrative tasks, but not a student surveillance or exam-proctoring product.
- Accessibility use cases: explore only with people who request and evaluate the product; do not make medical or accessibility compliance claims without formal testing.

## 3. Positioning and differentiation

| Alternative category | What users may already use | Aster's defensible angle to validate |
|---|---|---|
| Traditional macros/RPA | Power Automate Desktop, AutoHotkey and recorded macros | Natural-language task proposal with a human-readable approval step; avoid claiming it replaces mature RPA. |
| General AI assistants | Desktop chat and voice assistants | User-configured model endpoint, local credential protection and a deliberately narrow computer-control contract. |
| Browser automation | Browser extensions and scripted browser agents | Windows desktop scope, not just a browser tab; this is a future capability goal, not full parity today. |
| Custom scripts | Python/PowerShell and internal tools | Lower setup burden for simple visual tasks, with visible plan review; scripts remain more reliable for deterministic engineering workflows. |

**Positioning statement:** For technically confident Windows users who repeat low-risk GUI workflows, Aster is an independent, user-supervised desktop assistant that turns natural-language requests into visible, approval-gated actions. Unlike a black-box automation promise, its product principle is that the user can see what will happen and stop the run.

### Trust principles as product differentiation

1. Capture is explicit, visible and stoppable; no ambient recording.
2. The user configures the model provider and owns the provider relationship.
3. Credentials remain protected locally with Windows DPAPI.
4. Plans are validated locally and reviewed before execution.
5. Stop and manual takeover are first-class.
6. Activity history is metadata-only by default.
7. No hidden upload of prompts, screenshots, transcripts or credentials for product analytics.
8. Safety restrictions are not paywalled.

These are current design principles and partial implementation claims; each must remain aligned with actual runtime behavior and privacy documentation.

## 4. Business model

### Recommended starting model: open-source core + optional paid services

The repository currently carries an MIT license. Keep the core license and contribution obligations clear; do not describe the project as proprietary or assume MIT code can later be relicensed unilaterally.

- **Community edition:** source and self-built desktop app, local configuration, bring-your-own-provider key (BYOK), baseline features, community issue tracker.
- **Supporter tier (hypothesis):** optional sponsorship or a modest one-time contribution for users who want to support maintenance. No safety feature or basic functionality is withheld.
- **Professional support (hypothesis):** paid setup help, troubleshooting, workflow assessment and prioritized support for individuals or small teams.
- **Team/enterprise services (later):** managed deployment assistance, documented policy configuration, private integration work, onboarding and support commitments after the product has admin controls, signed distribution and security evidence.
- **Custom development:** scoped paid integrations for organizations, with changes upstreamed when appropriate and safe.

Avoid building a hosted account system, central credential proxy or telemetry backend just to create a subscription. Aster's local-first architecture is a differentiator; any future hosted service requires a separate privacy and threat-model review.

### Pricing hypotheses — test willingness to pay, do not publish as established prices

| Offer | Initial test range | What is included |
|---|---:|---|
| Community core | Free | MIT-licensed app/source, BYOK, community support. |
| Supporter contribution | ₹199–₹499 one-time | Voluntary support; no essential feature unlock. |
| Individual setup/support session | ₹999–₹2,999 per session | Clearly scoped installation/configuration/troubleshooting help. |
| Small-team onboarding | ₹10,000–₹30,000 pilot | Discovery, one low-risk workflow assessment, setup and feedback report; only after pilot readiness. |
| Ongoing team support | Quote after discovery | Defined response windows and support scope; do not promise 24/7 coverage without staffing. |

These are price-test ranges in INR, not researched market averages, validated willingness-to-pay or committed commercial offers. Interview prospects and run paid pilot proposals before choosing a list price. Model-provider usage is paid by the user directly to their chosen provider under BYOK; show that clearly and never imply API usage is included.

## 5. Distribution strategy

### Phase A — private alpha

- Recruit 5–10 technically confident Windows testers through developer communities and personal outreach.
- Share source, known limitations, supported Windows versions and manual test requirements.
- Distribute unsigned builds only to trusted testers with explicit Windows SmartScreen/security caveats; never instruct users to disable security protections.
- Collect opt-in, redacted bug reports; do not collect screenshots or prompts by default.
- Run the documented WIN-001 through WIN-015 protocol on physical Windows devices.

### Phase B — public open-source beta

Prerequisites:
- P0 safety and interruption gaps have an approved design and the critical paths are tested.
- Real Windows acceptance evidence exists for supported OS versions.
- Release artifacts are reproducible, checksummed and signed when signing infrastructure is available.
- Privacy notice, threat model, support policy, license and security-reporting process are published.
- Installation, upgrade, rollback and uninstall behavior is tested.

Channels:
- GitHub repository/releases and a concise product website.
- Windows package distribution only after package identity, signing and update behavior are reliable.
- Short product demonstrations using a disposable test desktop and synthetic data.
- Technical write-ups explaining the local-first architecture and safety model.
- Relevant developer, Windows productivity and automation communities; follow each community's promotion rules.

### Phase C — small-team pilots

- Work with 2–3 design partners with one narrow, low-risk workflow each.
- Measure baseline time, completion rate, correction rate, interruption rate and user trust.
- Do not automate regulated, financial, destructive, credential or message-submission workflows.
- Convert only repeatable pilot outcomes into supported product workflows.

## 6. Customer discovery and validation experiments

### First 30-day validation plan

| Experiment | Sample / method | Pass signal | Stop or revise signal |
|---|---|---|---|
| Problem interviews | 15–20 Windows power users; ask about last real repetitive workflow, frequency, current workaround and cost | At least 8 report a recurring workflow with meaningful friction and can demonstrate it | Most interest is novelty, not a repeated problem |
| Workflow observation | 5 consenting users; observe a harmless task on a disposable/test account | At least 3 workflows can be bounded, reversible and expressed as visible steps | Tasks depend on secrets, high-impact actions or unstable UI |
| Prototype usability | 5–8 users on a tested build | At least 4 can understand capture consent, review a plan, decline and stop without coaching | Users misunderstand what is captured or what approval authorizes |
| Paid-intent test | Offer 5 clearly scoped setup/support proposals | At least 2 accept a paid pilot or provide a concrete procurement path | Praise but no willingness to commit time, data or budget |
| Reliability diary | 5 testers, 1–2 weeks | Repeated tasks complete safely with low correction burden and no unresolved high-severity safety incident | Frequent wrong targets, unexpected input, privacy confusion or unbounded failures |

Do not treat sign-ups, stars, downloads or social likes as product-market fit. Track repeated use and completed outcomes.

### Core metrics

- **Activation:** percentage of testers who complete one safe task after installation and provider configuration.
- **Time-to-first-success:** elapsed time from first launch to first approved task completion.
- **Task success rate:** tasks completed to the user's stated acceptance condition without unsafe or unintended actions.
- **Correction rate:** runs requiring user correction or re-planning.
- **Stop latency:** time between Stop/manual takeover and automation ceasing.
- **Trust comprehension:** users correctly understand what is captured, where it is sent, and what approval means.
- **Retention:** users voluntarily repeat a workflow in week 2 and week 4.
- **Support burden:** support minutes per active tester and repeated issue categories.
- **Commercial validation:** paid pilots and renewal intent, not hypothetical survey willingness.

### Initial go/no-go thresholds

Before a wider beta, target:
- 100% pass on the defined safety-critical automated tests.
- All critical manual acceptance cases pass on at least one supported physical Windows configuration; publish any OS-specific exclusions.
- Zero known unresolved severity-1 privacy or unintended-action defects.
- At least 70% of usability participants can explain capture and approval boundaries correctly after onboarding.
- At least 60% of activated alpha testers voluntarily repeat a useful workflow within 14 days.

These are proposed internal release thresholds, not current measured results or industry benchmarks.

## 7. Cost and unit-economics guardrails

### Keep variable costs out of Aster's core operation

- BYOK means the user pays their provider directly; Aster should not proxy or subsidize model usage by default.
- Do not store API keys in Aster cloud infrastructure. The current local DPAPI design is the intended default.
- Keep analytics off by default; use opt-in, minimized diagnostic exports.
- Prefer GitHub-hosted source/releases and issue tracking during early validation; budget for code signing, domain, CI minutes, test hardware and support time.
- For any future hosted offering, calculate per-active-user inference, storage, bandwidth, support and payment costs before publishing a subscription price.

### Simple break-even model

For paid support/services:

`Contribution per engagement = Price - payment fees - direct delivery costs`

`Monthly break-even engagements = Fixed monthly operating costs / contribution per engagement`

Do not forecast recurring subscription revenue until the product actually provides recurring hosted value and the support/hosting costs are known. A one-time desktop download with BYOK does not automatically justify a monthly subscription.

## 8. Support and operations

### Support promise for an early open-source release

- GitHub Issues for reproducible bugs and feature requests.
- Security vulnerabilities reported privately through a published security contact/process; do not ask users to post secrets or screenshots publicly.
- Best-effort community response, with no guaranteed SLA for the free edition.
- Paid support, if offered, must define supported Windows versions, response window, included sessions, exclusions and refund/cancellation terms.
- Publish known issues, release notes, compatibility matrix and upgrade/rollback instructions.
- Never request a user's provider API key, Windows password, OTP, screen recording or unredacted diagnostic bundle.

### Incident response

1. Acknowledge and triage suspected unintended action, credential exposure or privacy issue.
2. Advise affected users to stop Aster and revoke/rotate exposed provider credentials if relevant.
3. Reproduce using synthetic data and a disposable Windows environment.
4. Disable or roll back the affected release when a serious defect is confirmed.
5. Publish a factual incident note and remediation.
6. Add a regression test before restoring the affected capability.

## 9. Legal, privacy and commercial checks before public launch

- Keep the independent product identity and clear non-affiliation statement; use no third-party protected logos, product assets or private APIs.
- Preserve MIT license notices and review dependencies and their licenses before distribution.
- Publish a plain-language privacy notice explaining screen capture, accessibility labels, provider transmission, local settings/history, provider retention responsibility and deletion steps.
- Obtain consent before any optional diagnostics, screenshots, crash dumps or user research recording.
- Do not claim compliance with GDPR, India's DPDP Act, SOC 2, ISO 27001, WCAG or other regimes without a documented assessment and evidence.
- Review applicable Indian business registration, tax/GST, consumer terms, payment, data protection and export obligations with a qualified professional before charging customers.
- Do not claim the app is safe for unattended or high-impact use. Keep explicit human approval and stop controls central to the product.

## 10. Stage 8 completion checklist

- [x] Define a narrow product thesis and launch promise aligned with actual capabilities.
- [x] Prioritize beachhead, second and later customer segments.
- [x] Define positioning and compare alternative categories without unsupported market-share claims.
- [x] Define an open-source/BYOK business model consistent with the current MIT license.
- [x] Record clearly labeled INR pricing hypotheses, not asserted market prices.
- [x] Define private alpha, public beta and team pilot distribution phases.
- [x] Define customer discovery experiments, measurable thresholds and go/no-go signals.
- [x] Define variable-cost, break-even and support guardrails.
- [x] Define privacy, legal, licensing and incident-response requirements.
- [x] Identify prerequisites that block a public launch until validated.

## 11. Stage exit decision

Stage 8 is complete as an entrepreneur strategy artifact. It does **not** mean Aster has customers, revenue, validated pricing, product-market fit, a public launch approval or a completed compliance review. Those outcomes require real interviews, pilot evidence, product hardening and appropriate professional review.

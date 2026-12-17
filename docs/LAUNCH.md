# Stage 10 — Launch readiness and release operations

**Status:** Launch-readiness plan complete. **NO-GO for public stable release.** This document is a release process and evidence checklist, not a launch announcement or a claim that blockers have passed.

## 1. Release posture
Aster is an early, independent Windows preview. The current product is a user-supervised, one-shot screen snapshot and action-plan foundation.

**Permitted preview description:** “Aster Desktop is an independent Windows assistant preview. It accepts text or optional Windows speech input, captures one screen snapshot after consent, requests a proposed plan from your configured vision provider, and executes supported actions only after explicit approval.”

Do not claim continuous video, streaming/full-duplex voice, overlays, robust mid-task redirection, universal app compatibility, unattended operation, signed installer availability, automatic updates, security certification or production readiness.

## 2. Go/no-go gates
A stable public release is **NO-GO** until every P0 gate below has evidence and maintainer sign-off.

| ID | Gate | Required evidence | Current status |
|---|---|---|---|
| REL-001 | Windows acceptance | WIN-001–WIN-015 executed on physical Windows; OS build, commit, result and sanitized evidence recorded | **Blocked — 15 pending** |
| REL-002 | CI for release SHA | Successful Windows restore, Release build and full tests for exact release commit | No release candidate SHA exists; every candidate must pass the Windows workflow on its exact SHA |
| REL-003 | Privacy disclosure | Consent, provider data flow and local retention manually verified | Docs present; interactive verification pending |
| REL-004 | Security review | Executor boundaries, cancellation, hooks, model output, secrets, dependencies and threat model reviewed; release blockers fixed | Pending |
| REL-005 | Installer/uninstall | Reproducible signed installer; clean install, upgrade and uninstall tests | Not implemented |
| REL-006 | Updates | Authenticated source, signature verification, rollback/recovery and user-visible notes | Not implemented |
| REL-007 | Accessibility | Keyboard-only, screen-reader names, 100/125/150/200% scaling, contrast and focus tests | Spec exists; device tests pending |
| REL-008 | License/dependencies | MIT and third-party notices checked; SBOM and vulnerability review archived | MIT present; full review pending |
| REL-009 | Support/incident response | Issue templates, private security-reporting route, triage owner and incident process | Process documented; rehearsal pending |
| REL-010 | Release communication | Accurate notes, limitations, setup, provider cost warning and privacy link | Template below; release-specific notes pending |

Hosted CI cannot close physical-device, accessibility, packaging or real-provider acceptance gates.

## 3. Privacy and security disclosures
Link `docs/PRIVACY.md` from README and setup/help surfaces before distribution. Keep these statements consistent:
- Screen capture is user-triggered and one-shot; no background screen recording is implemented.
- Screenshot and bounded foreground accessibility labels are sent to the user-configured endpoint only after consent.
- Provider processing, retention, training and regional handling are controlled by that provider's terms/settings, not Aster.
- API credentials use Windows DPAPI CurrentUser; local history is bounded metadata and excludes prompts, screenshots, model responses, action text and credentials.
- This MVP has no Aster-hosted account service, database, telemetry pipeline or credential relay.
- Users must not submit secrets or use the preview for passwords, OTPs, payments, transfers, message sending, destructive operations or security changes.
- Model plans are untrusted; inspect each plan and remain present during execution.
- Never promise “zero data collection”, “completely private”, “cannot be compromised” or “100% secure”.

## 4. Build, package and provenance
For every candidate:
1. Start from a clean checkout of a tagged commit.
2. Record exact SHA, version, build environment and workflow URL.
3. Run restore, Release build and full tests on Windows.
4. Execute the manual plan on supported Windows versions; retain sanitized evidence.
5. Produce and inspect reproducible win-x64 publish output.
6. Generate an SBOM/dependency inventory; review licenses and known vulnerabilities.
7. Sign the installer only after signing identity/infrastructure is available; verify signature and timestamp.
8. Test clean install, first launch, upgrade, rollback/recovery and uninstall.
9. Scan artifact, calculate hashes and publish checksums.
10. Archive notes, SBOM, test evidence, signatures, hashes and approval.

The current `scripts/publish.ps1` creates a self-contained publish folder, not a signed installer or secure auto-update mechanism.

## 5. Release channels
### Private alpha
Invite a small group of technically confident Windows users. Use controlled distribution, versioned checksums and clear preview warnings. Collect reproducible defects and voluntary usability feedback. Never request production credentials or sensitive screen content.

### Public preview
Open only after safety, privacy, install and support P0 gates pass. Publish source, build provenance, known limitations, privacy/provider data flow and setup instructions together. Label it experimental.

### Stable
Requires all P0 gates, maintainer sign-off, signed distribution, tested update/uninstall and rollback. Roll out gradually; pause distribution for safety or privacy defects.

## 6. Support and security response
- **General support:** GitHub Issues. Request version, Windows build, reproduction steps and sanitized logs.
- **Security:** use GitHub private vulnerability reporting / Security Advisories when enabled. Never ask users to publish credentials, private screenshots or exploit details publicly.
- **Triage:** prioritize unexpected input, consent failures, cancellation failures, data exposure and reproducible crashes.
- **Incident:** reproduce in isolation, preserve minimal evidence, pause distribution if needed, prepare a fix, publish an advisory and verify remediation before resuming.
- Do not promise response-time SLAs until a staffed support process exists.

## 7. Release notes template
- **Version / date / commit:** exact values.
- **Changes:** user-visible changes only.
- **Verified:** exact Windows versions, CI run, automated counts and completed manual cases.
- **Known limitations:** provider requirements, unsupported actions and platform constraints.
- **Privacy:** screenshot/accessibility transmission, local storage and provider responsibility.
- **Install/update/uninstall:** tested instructions and recovery.
- **Checksums/signature:** artifact hash and signature status.

Never publish a test count without workflow evidence or describe an untested capability as available.

## 8. Launch-day checklist
- [ ] Verify REL-001–REL-010 and archive evidence.
- [ ] Confirm tag points to the tested commit SHA.
- [ ] Verify signatures, checksums, SBOM and artifact scan.
- [ ] Check README, privacy, license and known-issues links.
- [ ] Confirm general support and private security-reporting routes.
- [ ] Publish release notes with accurate preview/stable status.
- [ ] Start with the smallest approved cohort.
- [ ] Watch safety, unexpected-input, consent and data-handling reports.
- [ ] Pause distribution and communicate clearly if a release blocker appears.

## 9. Current release decision
**NO-GO for public stable release.** WIN-001–WIN-015 remain unexecuted on a real interactive Windows desktop; installer/update/uninstall, accessibility, security and real-provider acceptance are not complete.

Stage 10 completes the launch process and release criteria. It does not waive them. Stage 11 may produce a verified preview artifact if packaging checks pass, but that is not permission for stable public distribution.

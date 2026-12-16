# Replica-skill methodology record

Aster Desktop follows an 11-stage clean-room process. Each stage must produce repository artifacts, implementation where appropriate, and evidence from available checks. This is not a claim of feature parity with any proprietary product.

| # | Stage | Status | Evidence / gate |
|---:|---|---|---|
| 1 | replica-recon | Complete (baseline) | docs/RECONNAISSANCE.md; public-source-only scope |
| 2 | replica-architect | Complete (design baseline) | docs/ARCHITECTURE.md, docs/ARCHITECTURE_DECISIONS.md, docs/THREAT_MODEL.md |
| 3 | replica-design | Complete (specification) | docs/DESIGN.md, docs/INTERACTION_SPEC.md, docs/ACCESSIBILITY.md |
| 4 | replica-build | In progress | WPF foundation, local voice output, safe text injection, stop handling, bounded local activity history, strict per-action schema validation and provider-error redaction; Windows CI verification pending |
| 5 | replica-backend | Pending | local-first model gateway and secure configuration |
| 6 | replica-test | Pending | automated tests plus Windows manual verification |
| 7 | replica-diff | Pending | evidence-based capability gap analysis |
| 8 | replica-entrepreneur | Pending | user, market, pricing, distribution, and support strategy |
| 9 | replica-brand | Pending | original identity and product language |
| 10 | replica-launch | Pending | release checklist, privacy, support, and communications |
| 11 | replica-deploy | Pending | verified Windows build and distributable release artifact |

## Stage 4 implementation notes

- Added `SessionHistoryService`: bounded to 200 records, stored under the current user's LocalAppData, written through a temporary file, and excludes prompts, screenshots, model output, action text and credentials.
- Connected lifecycle, request, planning, approval/decline, execution, cancellation, completion and failure events to the local history. The Activity History command now displays recent local metadata rather than claiming history is unavailable.
- Updated README to distinguish implemented behavior from required gaps.
- Recent Windows Actions run for the voice-output baseline passed (run 43). Windows Actions run 44 (commit `a70cf8a`) failed because the first history DTO used a C# record, which requires `IsExternalInit` on .NET Framework 4.8.1. Replaced that DTO with a conventional class and removed newer file/LINQ APIs that are not guaranteed by the target framework. Compatibility fix committed as `01ae1d4`; run 48 is building that correction. Runs 45–47 cover the intervening integration and documentation commits. No claim is made that the corrected commit has passed CI until run 48 completes.
- Still required in this stage: finish reliable build/runtime gates, improve core workspace behavior and complete the packaging foundation. Do not mark Stage 4 complete until evidence supports it.

## Execution rules

- Work on the first unfinished stage only in each scheduled run.
- Read current repository state before editing; do not rely on previous chat context alone.
- Commit completed stage artifacts to the default branch with descriptive messages.
- Run available checks and report exact outcomes; never claim build, test, or deployment success without evidence.
- Preserve existing user data and functionality; no destructive resets.
- Use public information and official, user-authorized interfaces only. Do not copy proprietary source, assets, branding, or private APIs.
- If a platform or permission blocks a stage, document the blocker and complete independent safe work.

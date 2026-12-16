# Replica-skill methodology record

Aster Desktop follows an 11-stage clean-room process. Each stage must produce repository artifacts, implementation where appropriate, and evidence from available checks. This is not a claim of feature parity with any proprietary product.

| # | Stage | Status | Evidence / gate |
|---:|---|---|---|
| 1 | replica-recon | Complete (baseline) | docs/RECONNAISSANCE.md; public-source-only scope |
| 2 | replica-architect | Complete (design baseline) | docs/ARCHITECTURE.md, docs/ARCHITECTURE_DECISIONS.md, docs/THREAT_MODEL.md |
| 3 | replica-design | Complete (specification) | docs/DESIGN.md, docs/INTERACTION_SPEC.md, docs/ACCESSIBILITY.md |
| 4 | replica-build | Pending | WPF implementation, packaging, CI build evidence |
| 5 | replica-backend | Pending | local-first model gateway and secure configuration |
| 6 | replica-test | Pending | automated tests plus Windows manual verification |
| 7 | replica-diff | Pending | evidence-based capability gap analysis |
| 8 | replica-entrepreneur | Pending | user, market, pricing, distribution, and support strategy |
| 9 | replica-brand | Pending | original identity and product language |
| 10 | replica-launch | Pending | release checklist, privacy, support, and communications |
| 11 | replica-deploy | Pending | verified Windows build and distributable release artifact |

## Execution rules
- Work on the first pending stage only in each scheduled run.
- Read current repository state before editing; do not rely on previous chat context alone.
- Commit completed stage artifacts to the default branch with descriptive messages.
- Run available checks and report exact outcomes; never claim build, test, or deployment success without evidence.
- Preserve existing user data and functionality; no destructive resets.
- Use public information and official, user-authorized interfaces only. Do not copy proprietary source, assets, branding, or private APIs.
- If a platform or permission blocks a stage, document the blocker and complete independent safe work.

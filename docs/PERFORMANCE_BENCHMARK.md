# Aster Desktop — performance benchmark protocol

**Status:** Measurement protocol only. No end-to-end performance figures have been collected from a physical Windows device yet. Targets in this document are not measured results.

## Why this exists

Aster is intended to feel immediate. Optimizing only pointer injection is insufficient: the user experiences microphone turn-taking, screen capture, image encoding, model time-to-first-action, desktop input, application response and verification as one workflow.

Do not claim that Aster is faster than Skydive without a same-platform, same-task comparison and repeatable evidence.

## Metrics

| Metric | Measurement boundary | Report |
|---|---|---|
| Voice endpointing | End of spoken utterance → finalized transcript | p50 / p95 |
| Capture latency | Capture request → bounded PNG ready | p50 / p95; dimensions; bytes |
| Provider first-action latency | Request start → first usable action plan | p50 / p95; provider/model/region |
| Local dispatch latency | Validated action → Windows SendInput return | p50 / p95 |
| Application settle latency | Input dispatch → visible UI state change | p50 / p95 |
| Replan latency | Previous batch completion → next usable plan | p50 / p95 |
| Cancellation latency | Stop/voice-stop event → no further Aster input dispatch | p50 / p95 and worst case |
| Task completion time | User instruction accepted → independently verified task end | median / p90 |
| Task success | Correct final application state | success rate, retries, false completion |
| Resource use | During a 15-minute task session | peak/average CPU, working set, GPU if applicable |

## Test procedure

1. Record Windows edition/build, CPU, RAM, GPU, display resolution/scaling, microphone, network type/latency and Aster commit SHA.
2. Pin the provider, model, endpoint region, model settings and application versions for the entire comparison.
3. Use a disposable local test account and synthetic data. Do not use personal documents, real messages, credentials or financial workflows.
4. Run each task at least 10 times after one warm-up run. Keep cold-start runs separate.
5. Capture event timestamps locally without storing screenshots, prompts, transcripts, credentials or provider response bodies.
6. Report p50 and p95, not only averages. Include failed runs and timeouts; do not silently discard them.
7. Repeat after each performance change and compare both latency and task success. A faster run that misses the target is a regression.

## Task suite

- **Short action:** open a harmless app, navigate to a known control and change a reversible setting.
- **Browser workflow:** open a public page, search a term, navigate to a result and verify the destination.
- **Document workflow:** create a disposable text document, enter synthetic text, save it to a test folder and verify the file exists.
- **Interruption:** redirect the task by voice during execution and confirm that no stale action is dispatched.
- **Cancellation:** stop during a wait and during a multi-action batch; measure time until all Aster input ceases.

## Comparison with Skydive

When Skydive is available on a supported Windows configuration, run the exact same task suite on the same machine and application versions. Use the same provider/model only if both products expose comparable settings. Otherwise label the comparison as non-equivalent.

Compare:
- time to first visible action,
- total successful task completion time,
- task success and recovery rate,
- interruption/cancellation responsiveness,
- user-visible progress and control.

Skydive's published macOS measurements are not a Windows baseline. They must not be used to claim Aster's Windows performance is faster.

## Optimization order

1. Measure before changing fixed delays or capture quality.
2. Keep local action dispatch fast, but preserve enough application-settle time for reliable state transitions.
3. Reduce capture cost with bounded dimensions and image encoding only when visual accuracy remains acceptable.
4. Reduce model round trips through supported streaming/realtime transports and state-aware batching, not by skipping verification.
5. Keep voice endpointing and interruption responsive; user input must take priority over agent input.
6. Optimize for successful task completion and cancellation safety, not cursor speed alone.

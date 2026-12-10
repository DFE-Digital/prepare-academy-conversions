# Manual end-to-end test scenarios

This page is for live/manual testing of Significant Change ingestion from Service Bus through to Prepare UI.

## Pre-checks

1. Significant Change subscriber enabled in Prepare:
   - `ServiceBusSubscription:EnableSignificantChangeApplicationSubmittedSubscriber = true`
2. Prepare and Academisation are both pointing at your intended test environment.
3. You can query `academisation.SignificantChangeProject` and `academisation.SignificantChangeApplicationImportLog`.
4. Use a unique `ApplicationId` per scenario unless a rerun scenario explicitly says to reuse one.

---

## Core scenario matrix

### 1) No project exists -> full success

- Input: valid essential + valid supplementary data.
- Expected:
  - project created;
  - supplementary data imported;
  - `ApplicationImportStatus = Succeeded`;
  - import log attempt N: `Status = Succeeded`;
  - Prepare task pages show imported application details (no fallback component).

### 2) No project exists -> project create succeeds, supplementary import fails

- Input: essential fields valid, but supplementary validation fails (e.g. over 5000 chars on narrative).
- Expected:
  - project created;
  - `ApplicationImportStatus = Failed`;
  - import log attempt N: `Status = SucceededWithWarnings`, with `ValidationErrorsJson`;
  - Prepare task pages show **Application details unavailable** component and Application Overview link.

### 3) No project exists -> essential failure (project not created)

- Input: missing/invalid essential field (e.g. missing `typeOfSignificantChange`, unknown URN/UKPRN).
- Expected:
  - no project created;
  - import log attempt N: `Status = Failed` with essential validation details;
  - message processing is non-success, so retries/dead-letter behavior is driven by Service Bus/MassTransit policy.

### 4) Project exists (already fully succeeded) -> rerun

- Input: same `ApplicationId`.
- Expected:
  - no new project created;
  - supplementary import short-circuits;
  - new import log row still created for the new attempt (append-only), usually `Succeeded`.

### 5) Project exists (previous import failed) -> rerun

- Input: same `ApplicationId`, corrected supplementary data.
- Expected:
  - same project reused;
  - import re-attempted;
  - if now valid: `ApplicationImportStatus` transitions to `Succeeded`;
  - latest import log row `Succeeded` (or `SucceededWithWarnings` if still partial issues).

### 6) Durable total processing failure (pre/outside expected validation paths)

- Input: force infrastructural or unexpected exception path.
- Expected:
  - no durable success outcome for that attempt;
  - message retries; may dead-letter after retry policy.

---

## Suggested temporary simulation hooks (dev/test only)

If you want deterministic end-to-end tests from real Service Bus messages, temporary hardcoded switches are fine in non-production.

In `CreateSignificantProjectCommandHandler.Handle` (Academisation):

- **Simulate essential/total failure** (no project):
  - if `command.Route == "Add or remove sixth form"` then return essential validation failure (or throw to test retry/dead-letter path).
- **Simulate application-data-only failure** (project created, import failed):
  - if `command.Route == "Add or remove satellite site"` add synthetic supplementary error before import mapping.

After testing, remove these hooks before merge.

---

## How to verify each run

For each attempt:

1. Query project by `ApplicationId`.
2. Query all log rows by `ApplicationId` ordered by `AttemptNumber`.
3. Check latest `Status`, `ValidationErrorsJson`, `RecoveryPayloadJson`.
4. In Prepare, open task pages and verify:
   - fallback component shown only when `ApplicationImportStatus != Succeeded`.

---

## Enum-focused test planning (next step)

You currently pass route as text. For upcoming enum hardening, add tests for:

- valid known values -> mapped/accepted;
- unknown value -> essential failure (project not created);
- missing/blank value -> essential failure;
- case/spacing variants (decide strict vs tolerant behavior explicitly).

This should be tested at:

- Prepare consumer boundary mapping;
- Academisation essential validation path;
- end-to-end service bus replay behavior.

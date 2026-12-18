# Troubleshooting and recovery

## What can prevent project creation

Typical essential failures:

- missing/blank type of significant change (route);
- trust not found from `TrustUkprn`;
- school not found from `Urn`;
- failures persisting initial import log receipt.

If essential validation fails:

- project is **not** created;
- import log is marked failed with essential validation details;
- processing returns non-success.

## What can prevent supplementary application import

Typical supplementary failures:

- narrative/file-id values exceed defensive limits (5,000 chars);
- downstream import mapping/validation issues after project exists.

If supplementary import fails:

- project remains created and usable;
- project `ApplicationImportStatus` becomes failed;
- import log is marked `SucceededWithWarnings` with validation details and recovery payload.

## How to triage quickly

1. Find rows in `SignificantChangeApplicationImportLog` for the `ApplicationId` / reference.
2. Check `Status`, `AttemptNumber`, `ValidationErrorsJson`, `RecoveryPayloadJson`.
3. If project exists but import failed, officers can continue using task workflow and view full source application via Application Overview.

## Recovery options

- Replay/retry the same message/request (idempotent on `ApplicationId`).
- Fix data/validation issue first, then retry import flow.
- Use import log diagnostics to identify exact failing field(s) and lengths.

## Operational note

Prepare can disable the Significant Change subscriber through appsettings when needed:

- `ServiceBusSubscription:EnableSignificantChangeApplicationSubmittedSubscriber = false`

This prevents further message consumption while investigating.

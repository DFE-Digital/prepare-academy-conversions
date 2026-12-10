# Flow and validation behavior

## End-to-end flow

1. FlexForms emits a Service Bus schema event.
2. Prepare consumes it and maps to `CreateSignificantProjectCommand`.
3. Prepare normalizes narrative fields (replace `<br>` variants with newlines, then HTML decode once).
4. Prepare sends one request to Academisation API.
5. Academisation:
   - creates an import log row (`Received`) first
   - performs essential checks required to create a Significant Change project
   - creates/commits the project
   - validates/imports supplementary application data
   - updates import status and import log outcome

## Validation split

There are two distinct validation layers by design:

- **Essential project-creation validation** (must pass to create project):
  - required routing/context fields (for example missing type of significant change / type);
  - trust/school lookup prerequisites;
  - technical integrity checks required for persistence.
- **Supplementary application import validation** (does not block project creation):
  - narrative and file-id defensive limits (5,000 chars);
  - conditional/supplementary details imported after project creation.

Supplementary validation is intentionally process-specific and captured in
`SignificantChangeSupplementaryImportValidator` so failures can be collected and written to the import log without rejecting the whole create operation.

## Idempotency and retries

- Idempotency key is FlexForms `ApplicationId`.
- If a project already exists for that `ApplicationId`, request is treated as idempotent.
- Import log entries are append-only by attempt; repeat processing can produce successive successful logs.

## Prepare UI behavior when import fails

Prepare does not hide the task.  
Instead, task pages render the fallback partial with:

- **Application details unavailable**
- link to **Application Overview**

Rendered by:

- `_SignificantChangeTaskLayout.cshtml` including `_ApplicationImportUnavailable.cshtml`.

# Versioned schema and mapping artifacts

These artifacts are intended to be lightweight, reviewable references in git for:

- Service Bus schema shape used by Prepare consumer mapping
- FlexForms-to-Service Bus mapping intent

They are not generated from FlexForms automatically, but they make change review much clearer than large raw exports.

## Files

- [schema-payload.json](./flexforms/schema-payload.json)
- [event-mapping.json](./flexforms/event-mapping.json)
- [application-template.json](./flexforms/application-template.json)

## Suggested practice

- Update these files whenever the event contract or mapping semantics change.
- Keep each field name aligned with `SchemaEventPayload` in Prepare.
- For large FlexForms application JSON exports, store only targeted extracts relevant to mapping decisions, not full payload dumps.

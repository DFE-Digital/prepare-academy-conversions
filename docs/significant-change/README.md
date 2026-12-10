# Significant Change integration notes

This folder documents the Significant Change integration between:

- Prepare (this repository)
- Academisation API (`Dfe.Academies.Academisation.Service`)

Current code references:

- Prepare consumer boundary: `Dfe.PrepareConversions/Dfe.PrepareConversions/Consumers/SignificantChangeApplicationSubmittedConsumer.cs`
- Prepare text normalization: `Dfe.PrepareConversions/Dfe.PrepareConversions/Consumers/SignificantChangeNarrativeTextNormalizer.cs`
- Prepare fallback UI partial: `Dfe.PrepareConversions/Dfe.PrepareConversions/Pages/Shared/SignificantChangeProjects/_ApplicationImportUnavailable.cshtml`
- Academisation orchestration: `Dfe.Academies.Academisation.Service/Commands/SignificantChange/CreateSignificantProjectCommandHandler.cs`
- Academisation supplementary validator: `Dfe.Academies.Academisation.Service/Commands/SignificantChange/SignificantChangeSupplementaryImportValidator.cs`

## Documents

- [Flow and validation behavior](./flow-and-validation.md)
- [Manual end-to-end test scenarios](./manual-e2e-test-scenarios.md)
- [Troubleshooting and recovery](./troubleshooting.md)
- [Versioned schema and mapping artifacts](./schemas/README.md)

namespace Dfe.PrepareConversions.Data.Models.SignificantChange;

public sealed record SetSignificantChangeSpecialistBaseConsiderationsCommand(
   YesNoNotApplicableAnswer? Answer,
   string AdditionalInformation,
   string SupportingEvidenceSharepointLink);

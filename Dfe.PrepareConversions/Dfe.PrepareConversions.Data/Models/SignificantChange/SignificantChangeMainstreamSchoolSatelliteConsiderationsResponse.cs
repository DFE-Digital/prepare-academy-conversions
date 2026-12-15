namespace Dfe.PrepareConversions.Data.Models.SignificantChange;

public sealed record SignificantChangeMainstreamSchoolSatelliteConsiderationsResponse
{
   public YesNoNotApplicableAnswer? Answer { get; init; }
   public string AdditionalInformation { get; init; } = string.Empty;
   public string SupportingEvidence { get; init; } = string.Empty;
   public SignificantChangeMainstreamSchoolSatelliteConsiderationsApplicationDataResponse ApplicationData { get; init; } = null;
   public SignificantChangeTaskStatus Status { get; init; } = SignificantChangeTaskStatus.NotStarted;
}

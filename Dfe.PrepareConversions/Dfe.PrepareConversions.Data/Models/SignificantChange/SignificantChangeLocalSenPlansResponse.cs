namespace Dfe.PrepareConversions.Data.Models.SignificantChange;

public sealed record SignificantChangeLocalSenPlansResponse
{
   public YesNoNotApplicableAnswer? Answer { get; init; }
   public string AdditionalInformation { get; init; } = string.Empty;
   public string SupportingEvidence { get; init; } = string.Empty;
   public SignificantChangeLocalSenPlansApplicationDataResponse ApplicationData { get; init; } = null;
   public SignificantChangeTaskStatus Status { get; init; } = SignificantChangeTaskStatus.NotStarted;
}

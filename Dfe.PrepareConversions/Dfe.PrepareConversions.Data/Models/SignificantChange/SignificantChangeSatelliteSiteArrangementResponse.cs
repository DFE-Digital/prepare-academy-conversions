namespace Dfe.PrepareConversions.Data.Models.SignificantChange;

public class SignificantChangeSatelliteSiteArrangementResponse
{
   public YesNoNotApplicableAnswer? Answer { get; set; }
   public string AdditionalInformation { get; set; } = string.Empty;
   public string SupportingEvidence { get; set; } = string.Empty;
   public SignificantChangeSatelliteSiteArrangementApplicationDataResponse ApplicationData { get; set; } = null;
   public SignificantChangeTaskStatus Status { get; set; } = SignificantChangeTaskStatus.NotStarted;
}

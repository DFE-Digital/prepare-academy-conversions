namespace Dfe.PrepareConversions.Data.Models.SignificantChange;

public class SignificantChangeFundingResponse
{
   public FundingAnswer? FundingAnswer { get; set; }
   public string AdditionalInformation { get; set; } = string.Empty;
   public string SupportingEvidence { get; set; } = string.Empty;
   public SignificantChangeFundingApplicationDataResponse ApplicationData { get; set; } = null;
   public SignificantChangeTaskStatus Status { get; set; } = SignificantChangeTaskStatus.NotStarted;
}

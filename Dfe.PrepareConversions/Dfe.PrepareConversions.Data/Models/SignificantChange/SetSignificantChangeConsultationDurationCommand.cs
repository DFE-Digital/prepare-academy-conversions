namespace Dfe.PrepareConversions.Data.Models.SignificantChange;

public class SetSignificantChangeConsultationDurationCommand(
   ConsultationDurationAnswer? consultationLastedMinimumThreeWeeks,
   string consultationDurationNotMetReason,
   string supportingEvidenceSharepointLink)
{
   public ConsultationDurationAnswer? ConsultationLastedMinimumThreeWeeks { get; set; } = consultationLastedMinimumThreeWeeks;
   public string ConsultationDurationNotMetReason { get; set; } = consultationDurationNotMetReason;
   public string SupportingEvidenceSharepointLink { get; set; } = supportingEvidenceSharepointLink;
}
namespace Dfe.PrepareConversions.Data.Models.SignificantChange;

public class SignificantChangeEqualitiesImpactAssessmentResponse
{
   public bool? EqualitiesImpactAssessmentCompleted { get; set; }
   public string EqualitiesImpactAssessmentNoReason { get; set; }
   public EqualitiesImpact? EqualitiesImpactIdentified { get; set; }
   public string EqualitiesLikelyDetails { get; set; } = string.Empty;
   public string EqualitiesSomeImpactDetails { get; set; } = string.Empty;
   public string EqualitiesImpactSupportingEvidence { get; set; } = string.Empty;
   public SignificantChangePublicSectorEqualityDutyApplicationDataResponse ApplicationData { get; set; } = null;
   public SignificantChangeTaskStatus Status { get; set; } = SignificantChangeTaskStatus.NotStarted;
}

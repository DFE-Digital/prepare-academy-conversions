using System;

namespace Dfe.PrepareConversions.Data.Models.SignificantChange;

public class SignificantChangeProjectResponse : SignificantChangeProjectSearchResponse
{
   public SignificantChangeApplicationImportStatus ApplicationImportStatus { get; set; } = SignificantChangeApplicationImportStatus.NotAttempted;
   public SignificantChangeApplicationInformationResponse ApplicationInformation { get; set; } = new();
   public SignificantChangeOtherStakeholderEngagementResponse OtherStakeholderEngagement { get; set; } = new();
   public SignificantChangeConsultationDurationResponse ConsultationDuration { get; set; } = new();
   public SignificantChangeEqualitiesImpactAssessmentResponse EqualitiesImpactAssessment { get; set; } = new();
   public SignificantChangeReligiousBodyConsultationResponse ReligiousBodyConsultation { get; set; } = new();
   public SignificantChangeLocalAuthorityObjectionsResponse LocalAuthorityObjections { get; set; } = new();
   public SignificantChangeProjectDatesResponse ProjectDates { get; set; } = new();
   public SignificantChangeLandTransactionResponse LandTransaction { get; set; } = new();
   public SignificantChangeAdmissionsVariationResponse AdmissionsVariation { get; set; } = new();
   public SignificantChangeFundingResponse Funding { get; set; } = new();
   public SignificantChangePlanningPermissionResponse PlanningPermission { get; set; } = new();
   public SignificantChangeAdmissionsVariationRecommendationResponse AdmissionsVariationRecommendation { get; set; } = new();
   public SignificantChangeRecommendationResponse Recommendation { get; set; } = new();
   public SignificantChangeClearanceResponse Clearance { get; set; } = new();
   public SignificantChangeHqtfConsiderationResponse HQTFConsideration { get; set; } = new();
   public SignificantChangeOfstedInspectionResponse OfstedInspection { get; set; } = new();
   public SignificantChangeFhaRisksOrIssuesRaisedResponse FHARisksOrIssuesRaised { get; set; } = new();
   public SignificantChangeSpecialSchoolSatelliteConsiderationsResponse SpecialSchoolSatelliteConsiderations { get; set; } = new();
   public SignificantChangeSatelliteSiteArrangementResponse SatelliteSiteArrangement { get; set; } = new();
   public SignificantChangeMainstreamSchoolSatelliteConsiderationsResponse MainstreamSchoolSatelliteConsiderations { get; set; } = new();
   public SignificantChangeSpecialistBaseConsiderationsResponse SpecialistBaseConsiderations { get; set; } = new();
   public SignificantChangeTrustExperienceAndGovernanceResponse TrustExperienceAndGovernance { get; set; } = new();
   public SignificantChangeImpactOnSenProvisionResponse ImpactOnSenProvision { get; set; } = new();
   public SignificantChangeAcademyPerformanceConcernsResponse AcademyPerformanceConcerns { get; set; } = new();
   public SignificantChangeLocalSenPlansResponse LocalSenPlans { get; set; } = new();
   public SignificantChangeDecisions? Decision { get; set; }
   public DateTime? DecisionDate { get; set; }
}

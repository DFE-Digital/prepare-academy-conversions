using System;
using System.Collections.Generic;

namespace Dfe.PrepareConversions.Data.Models.SignificantChange;

public class SignificantChangeProjectDatesApplicationDataResponse
{
   public SignificantChangeApplicationImportGroupStatus ImportStatus { get; set; }
   public DateOnly? SignificantChangeDate { get; set; }
   public bool? SignificantChangeAlreadyMade { get; set; }
}

public class SignificantChangeAdmissionsVariationApplicationDataResponse
{
   public SignificantChangeApplicationImportGroupStatus ImportStatus { get; set; }
   public DateOnly? SignificantChangeDate { get; set; }
   public bool? RequestAdmissionsVariation { get; set; }
   public string ProposedAdmissionsChanges { get; set; } = string.Empty;
   public List<string> DraftAdmissionsArrangementsFileIds { get; set; } = [];
   public bool? NewSixthFormWithoutExternalPan { get; set; }
}

public class SignificantChangeConsultationApplicationDataResponse
{
   public SignificantChangeApplicationImportGroupStatus ImportStatus { get; set; }
   public bool? ThreeWeekConsultationCompleted { get; set; }
   public DateOnly? ConsultationStartDate { get; set; }
   public DateOnly? ConsultationEndDate { get; set; }
   public string ConsultationOutcomesSummary { get; set; } = string.Empty;
   public List<string> ConsultationEvidenceFileIds { get; set; } = [];
}

public class SignificantChangeLocalAuthorityObjectionsApplicationDataResponse
{
   public SignificantChangeApplicationImportGroupStatus ImportStatus { get; set; }
   public bool? LocalAuthorityRaisedAnyObjections { get; set; }
   public string LocalAuthorityObjections { get; set; } = string.Empty;
   public List<string> NoLocalAuthorityObjectionsEvidenceFileIds { get; set; } = [];
}

public class SignificantChangeReligiousBodyConsultationApplicationDataResponse
{
   public SignificantChangeApplicationImportGroupStatus ImportStatus { get; set; }
   public bool? ReligiousBodyConsentRequired { get; set; }
   public bool? ReligiousBodyConsentSecured { get; set; }
   public List<string> ReligiousBodyConsentSecuredEvidenceFileIds { get; set; } = [];
   public string ReligiousBodyConsentNotSecuredReason { get; set; } = string.Empty;
}

public class SignificantChangeOtherStakeholderEngagementApplicationDataResponse
{
   public SignificantChangeApplicationImportGroupStatus ImportStatus { get; set; }
   public string ConsultationOutcomesSummary { get; set; } = string.Empty;
   public string ProposedAdmissionsChanges { get; set; } = string.Empty;
   public string RemovingSixthForm { get; set; } = string.Empty;
   public string SpecialistBaseParentalEngagement { get; set; } = string.Empty;
}

public class SignificantChangeOfstedApplicationDataResponse
{
   public SignificantChangeApplicationImportGroupStatus ImportStatus { get; set; }
   public bool? InspectionInLastTwoMonths { get; set; }
   public string OfstedOutcomeIfKnown { get; set; } = string.Empty;
}

public class SignificantChangeImpactOnSenProvisionApplicationDataResponse
{
   public SignificantChangeApplicationImportGroupStatus ImportStatus { get; set; }
   public bool? ChangeImpactSenProvision { get; set; }
   public string SenProvision { get; set; } = string.Empty;
   public string SignificantChangeDescriptionAndRationale { get; set; } = string.Empty;
   public string SenMainstreamPupilPlaceChangeType { get; set; } = string.Empty;
   public string SpecialistBaseCurriculumOffer { get; set; } = string.Empty;
   public string SpecialistBasePupilOutcomesAndProgress { get; set; } = string.Empty;
}

public class SignificantChangeLocalSenPlansApplicationDataResponse
{
   public SignificantChangeApplicationImportGroupStatus ImportStatus { get; set; }
   public string LocalAreaSendPlanIntegration { get; set; } = string.Empty;
   public string SenProvision { get; set; } = string.Empty;
}

public class SignificantChangeSatelliteSiteArrangementApplicationDataResponse
{
   public SignificantChangeApplicationImportGroupStatus ImportStatus { get; set; }
   public string SatelliteSiteChangeType { get; set; } = string.Empty;
   public string SignificantChangeDescriptionAndRationale { get; set; } = string.Empty;
   public string SatelliteSiteUse { get; set; } = string.Empty;
   public string SatelliteSiteAdmissionChangesReason { get; set; } = string.Empty;
   public string SatelliteSitePupilMovementReason { get; set; } = string.Empty;
   public string SatelliteSiteFacilitiesUse { get; set; } = string.Empty;
   public string SatelliteSiteAccessibilityReason { get; set; } = string.Empty;
   public string SatelliteSiteCapacityReason { get; set; } = string.Empty;
   public string SatelliteSiteCurriculumSuitabilityReason { get; set; } = string.Empty;
   public string GovernanceAndLeadership { get; set; } = string.Empty;
}

public class SignificantChangeSpecialSchoolSatelliteConsiderationsApplicationDataResponse
{
   public SignificantChangeApplicationImportGroupStatus ImportStatus { get; set; }
   public string SatelliteSiteChangeType { get; set; } = string.Empty;
   public string SignificantChangeDescriptionAndRationale { get; set; } = string.Empty;
   public string SatelliteSiteUse { get; set; } = string.Empty;
   public string SatelliteSiteAdmissionChangesReason { get; set; } = string.Empty;
   public string SatelliteSitePupilMovementReason { get; set; } = string.Empty;
   public string SatelliteSiteFacilitiesUse { get; set; } = string.Empty;
   public string SatelliteSiteAccessibilityReason { get; set; } = string.Empty;
   public string SatelliteSiteCapacityReason { get; set; } = string.Empty;
   public string SatelliteSiteCurriculumSuitabilityReason { get; set; } = string.Empty;
   public string GovernanceAndLeadership { get; set; } = string.Empty;
   public string SenProvision { get; set; } = string.Empty;
}

public class SignificantChangeMainstreamSchoolSatelliteConsiderationsApplicationDataResponse
{
   public SignificantChangeApplicationImportGroupStatus ImportStatus { get; set; }
   public bool? SatelliteSiteUsedForSpecialSchoolProvision { get; set; }
   public string SatelliteSiteProvisionManagement { get; set; } = string.Empty;
   public string SatelliteSiteSafeguardingResponsibility { get; set; } = string.Empty;
   public string SatelliteSiteMainstreamSupportReason { get; set; } = string.Empty;
   public string SatelliteSiteAccommodationAgreementReason { get; set; } = string.Empty;
   public string SatelliteSiteParentAndPupilViews { get; set; } = string.Empty;
   public string SatelliteSiteFacilitiesUse { get; set; } = string.Empty;
   public string SenProvision { get; set; } = string.Empty;
   public string SatelliteSiteUse { get; set; } = string.Empty;
   public string SatelliteSiteAdmissionChangesReason { get; set; } = string.Empty;
   public string SatelliteSitePupilMovementReason { get; set; } = string.Empty;
   public string SatelliteSiteCurriculumSuitabilityReason { get; set; } = string.Empty;
}

public class SignificantChangeTrustExperienceAndGovernanceApplicationDataResponse
{
   public SignificantChangeApplicationImportGroupStatus ImportStatus { get; set; }
   public string GovernanceAndLeadership { get; set; } = string.Empty;
   public string SignificantChangeDescriptionAndRationale { get; set; } = string.Empty;
}

public class SignificantChangeSpecialistBaseConsiderationsApplicationDataResponse
{
   public SignificantChangeApplicationImportGroupStatus ImportStatus { get; set; }
   public string SpecialistBaseChangeType { get; set; } = string.Empty;
   public string SignificantChangeDescriptionAndRationale { get; set; } = string.Empty;
   public string SenProvision { get; set; } = string.Empty;
   public string GovernanceAndLeadership { get; set; } = string.Empty;
   public string LocalAuthorityPlacements { get; set; } = string.Empty;
   public string SpecialistBaseCurriculumOffer { get; set; } = string.Empty;
   public string SpecialistBaseParentalEngagement { get; set; } = string.Empty;
   public string SpecialistBasePupilOutcomesAndProgress { get; set; } = string.Empty;
   public string IntegrationWithSchoolCommunity { get; set; } = string.Empty;
   public string LargeSpecialistBaseJustification { get; set; } = string.Empty;
   public string LocalAreaSendPlanIntegration { get; set; } = string.Empty;
}

public class SignificantChangeAcademyPerformanceConcernsApplicationDataResponse
{
   public SignificantChangeApplicationImportGroupStatus ImportStatus { get; set; }
   public bool? EligibleForInterventionMeasures { get; set; }
   public string EligibleForInterventionMeasuresReason { get; set; } = string.Empty;
   public bool? ContinueMeetIndependentSchoolStandards { get; set; }
   public string NotMeetIndependentSchoolStandardsReason { get; set; } = string.Empty;
   public bool? ContinueComplyWithFireSafetyOrder { get; set; }
   public string NotComplyWithFireSafetyOrderReason { get; set; } = string.Empty;
   public string SenMainstreamPupilPlaceChangeType { get; set; } = string.Empty;
   public string SenProvision { get; set; } = string.Empty;
}

public class SignificantChangePublicSectorEqualityDutyApplicationDataResponse
{
   public SignificantChangeApplicationImportGroupStatus ImportStatus { get; set; }
   public string PublicSectorEqualityDutyStatement { get; set; } = string.Empty;
   public string PsedImpactMitigation { get; set; } = string.Empty;
   public string PupilEquityConsiderations { get; set; } = string.Empty;
}

public class SignificantChangeLandTransactionApplicationDataResponse
{
   public SignificantChangeApplicationImportGroupStatus ImportStatus { get; set; }
   public bool? LandTransactionProposalRequired { get; set; }
   public bool? LandTransactionProposalSubmitted { get; set; }
   public string LandTransactionProposalNotSubmittedReason { get; set; } = string.Empty;
}

public class SignificantChangePlanningPermissionApplicationDataResponse
{
   public SignificantChangeApplicationImportGroupStatus ImportStatus { get; set; }
   public bool? PlanningPermissionRequired { get; set; }
   public bool? PlanningPermissionObtained { get; set; }
   public string PlanningPermissionNotObtainedReason { get; set; } = string.Empty;
}

public class SignificantChangeFundingApplicationDataResponse
{
   public SignificantChangeApplicationImportGroupStatus ImportStatus { get; set; }
   public bool? FundingRequired { get; set; }
   public bool? FundingSecured { get; set; }
   public string FundingDetails { get; set; } = string.Empty;
}

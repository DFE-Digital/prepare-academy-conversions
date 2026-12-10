#nullable enable

using System;
using System.Collections.Generic;

namespace Dfe.PrepareConversions.Data.Models.SignificantChange;

public record CreateSignificantProjectCommand(
   int Urn,
   byte Tier,
   string Route,
   string TrustUkprn,
   string ApplicationId,
   string ApplicationReference)
{
   public string SourceMessageId { get; init; } = string.Empty;
   public string SourceMessageSchemaVersion { get; init; } = string.Empty;
   public Guid? SubmittedByUserId { get; init; }
   public string SubmittedByEmail { get; init; } = string.Empty;
   public string SubmittedByFullName { get; init; } = string.Empty;
   public DateTimeOffset? SubmittedOn { get; init; }
   public DateOnly? SignificantChangeDate { get; init; }
   public bool? SignificantChangeAlreadyMade { get; init; }
   public bool? RequestAdmissionsVariation { get; init; }
   public string ProposedAdmissionsChanges { get; init; } = string.Empty;
   public List<string>? DraftAdmissionsArrangementsFileIds { get; init; }
   public bool? NewSixthFormWithoutExternalPan { get; init; }
   public bool? ThreeWeekConsultationCompleted { get; init; }
   public DateOnly? ConsultationStartDate { get; init; }
   public DateOnly? ConsultationEndDate { get; init; }
   public string ConsultationOutcomesSummary { get; init; } = string.Empty;
   public List<string>? ConsultationEvidenceFileIds { get; init; }
   public bool? LocalAuthorityRaisedAnyObjections { get; init; }
   public string LocalAuthorityObjections { get; init; } = string.Empty;
   public List<string>? NoLocalAuthorityObjectionsEvidenceFileIds { get; init; }
   public bool? ReligiousBodyConsentRequired { get; init; }
   public bool? ReligiousBodyConsentSecured { get; init; }
   public List<string>? ReligiousBodyConsentSecuredEvidenceFileIds { get; init; }
   public string ReligiousBodyConsentNotSecuredReason { get; init; } = string.Empty;
   public string RemovingSixthForm { get; init; } = string.Empty;
   public string SpecialistBaseParentalEngagement { get; init; } = string.Empty;
   public bool? InspectionInLastTwoMonths { get; init; }
   public string OfstedOutcomeIfKnown { get; init; } = string.Empty;
   public bool? ChangeImpactSenProvision { get; init; }
   public string SenProvision { get; init; } = string.Empty;
   public string SignificantChangeDescriptionAndRationale { get; init; } = string.Empty;
   public string SpecialistBaseCurriculumOffer { get; init; } = string.Empty;
   public string SpecialistBasePupilOutcomesAndProgress { get; init; } = string.Empty;
   public string LocalAreaSendPlanIntegration { get; init; } = string.Empty;
   public string SatelliteSiteChangeType { get; init; } = string.Empty;
   public string? SatelliteSiteUse { get; init; }
   public string? SatelliteSiteAdmissionChangesReason { get; init; }
   public string? SatelliteSitePupilMovementReason { get; init; }
   public string? SatelliteSiteFacilitiesUse { get; init; }
   public string? SatelliteSiteAccessibilityReason { get; init; }
   public string? SatelliteSiteCapacityReason { get; init; }
   public string? SatelliteSiteCurriculumSuitabilityReason { get; init; }
   public string GovernanceAndLeadership { get; init; } = string.Empty;
   public bool? SatelliteSiteUsedForSpecialSchoolProvision { get; init; }
   public string? SatelliteSiteProvisionManagement { get; init; }
   public string? SatelliteSiteSafeguardingResponsibility { get; init; }
   public string? SatelliteSiteMainstreamSupportReason { get; init; }
   public string? SatelliteSiteAccommodationAgreementReason { get; init; }
   public string? SatelliteSiteParentAndPupilViews { get; init; }
   public string SpecialistBaseChangeType { get; init; } = string.Empty;
   public string LocalAuthorityPlacements { get; init; } = string.Empty;
   public string IntegrationWithSchoolCommunity { get; init; } = string.Empty;
   public string LargeSpecialistBaseJustification { get; init; } = string.Empty;
   public bool? EligibleForInterventionMeasures { get; init; }
   public string EligibleForInterventionMeasuresReason { get; init; } = string.Empty;
   public bool? ContinueMeetIndependentSchoolStandards { get; init; }
   public string NotMeetIndependentSchoolStandardsReason { get; init; } = string.Empty;
   public bool? ContinueComplyWithFireSafetyOrder { get; init; }
   public string NotComplyWithFireSafetyOrderReason { get; init; } = string.Empty;
   public string SenMainstreamPupilPlaceChangeType { get; init; } = string.Empty;
   public string? PublicSectorEqualityDutyStatement { get; init; }
   public string PsedImpactMitigation { get; init; } = string.Empty;
   public string PupilEquityConsiderations { get; init; } = string.Empty;
   public bool? LandTransactionProposalRequired { get; init; }
   public bool? LandTransactionProposalSubmitted { get; init; }
   public string LandTransactionProposalNotSubmittedReason { get; init; } = string.Empty;
   public bool? PlanningPermissionRequired { get; init; }
   public bool? PlanningPermissionObtained { get; init; }
   public string PlanningPermissionNotObtainedReason { get; init; } = string.Empty;
   public bool? FundingRequired { get; init; }
   public bool? FundingSecured { get; init; }
   public string FundingDetails { get; init; } = string.Empty;
}

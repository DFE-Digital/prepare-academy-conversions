#nullable enable

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace GovUK.Dfe.FlexForms.Domain.Models.Messaging;

public class SchemaEventEnvelope
{
   [JsonPropertyName("messageType")]
   public string MessageType { get; set; }

   [JsonPropertyName("version")]
   public string Version { get; set; }

   [JsonPropertyName("topicName")]
   public string TopicName { get; set; }

   [JsonPropertyName("payload")]
   public SchemaEventPayload Payload { get; set; } = new();

   [JsonPropertyName("metadata")]
   public SchemaEventMetadata Metadata { get; set; } = new();
}

public class SchemaEventPayload
{
   [JsonPropertyName("urn")]
   public string Urn { get; set; }

   [JsonPropertyName("applicationId")]
   public string ApplicationId { get; set; }

   [JsonPropertyName("applicationReference")]
   public string ApplicationReference { get; set; }

   [JsonPropertyName("tier")]
   public byte? Tier { get; set; }

   [JsonPropertyName("typeOfSignificantChange")]
   public string TypeOfSignificantChange { get; set; }

   [JsonPropertyName("trustUkprn")]
   public string TrustUkprn { get; set; }

   [JsonPropertyName("significantChangeDate")]
   public DateOnly? SignificantChangeDate { get; set; }

   [JsonPropertyName("significantChangeAlreadyMade")]
   public bool? SignificantChangeAlreadyMade { get; set; }

   [JsonPropertyName("requestAdmissionsVariation")]
   public bool? RequestAdmissionsVariation { get; set; }

   [JsonPropertyName("proposedAdmissionsChanges")]
   public string ProposedAdmissionsChanges { get; set; }

   [JsonPropertyName("draftAdmissionsArrangementsFileIds")]
   public List<string>? DraftAdmissionsArrangementsFileIds { get; set; }

   [JsonPropertyName("newSixthFormWithoutExternalPan")]
   public bool? NewSixthFormWithoutExternalPan { get; set; }

   [JsonPropertyName("threeWeekConsultationCompleted")]
   public bool? ThreeWeekConsultationCompleted { get; set; }

   [JsonPropertyName("consultationStartDate")]
   public DateOnly? ConsultationStartDate { get; set; }

   [JsonPropertyName("consultationEndDate")]
   public DateOnly? ConsultationEndDate { get; set; }

   [JsonPropertyName("consultationOutcomesSummary")]
   public string ConsultationOutcomesSummary { get; set; }

   [JsonPropertyName("consultationEvidenceFileIds")]
   public List<string>? ConsultationEvidenceFileIds { get; set; }

   [JsonPropertyName("localAuthorityRaisedAnyObjections")]
   public bool? LocalAuthorityRaisedAnyObjections { get; set; }

   [JsonPropertyName("localAuthorityObjections")]
   public string LocalAuthorityObjections { get; set; }

   [JsonPropertyName("noLocalAuthorityObjectionsEvidenceFileIds")]
   public List<string>? NoLocalAuthorityObjectionsEvidenceFileIds { get; set; }

   [JsonPropertyName("religiousBodyConsentRequired")]
   public bool? ReligiousBodyConsentRequired { get; set; }

   [JsonPropertyName("religiousBodyConsentSecured")]
   public bool? ReligiousBodyConsentSecured { get; set; }

   [JsonPropertyName("religiousBodyConsentSecuredEvidenceFileIds")]
   public List<string>? ReligiousBodyConsentSecuredEvidenceFileIds { get; set; }

   [JsonPropertyName("religiousBodyConsentNotSecuredReason")]
   public string ReligiousBodyConsentNotSecuredReason { get; set; }

   [JsonPropertyName("removingSixthForm")]
   public string RemovingSixthForm { get; set; }

   [JsonPropertyName("specialistBaseParentalEngagement")]
   public string SpecialistBaseParentalEngagement { get; set; }

   [JsonPropertyName("inspectionInLastTwoMonths")]
   public bool? InspectionInLastTwoMonths { get; set; }

   [JsonPropertyName("ofstedOutcomeIfKnown")]
   public string OfstedOutcomeIfKnown { get; set; }

   [JsonPropertyName("changeImpactSenProvision")]
   public bool? ChangeImpactSenProvision { get; set; }

   [JsonPropertyName("senProvision")]
   public string SenProvision { get; set; }

   [JsonPropertyName("significantChangeDescriptionAndRationale")]
   public string SignificantChangeDescriptionAndRationale { get; set; }

   [JsonPropertyName("specialistBaseCurriculumOffer")]
   public string SpecialistBaseCurriculumOffer { get; set; }

   [JsonPropertyName("specialistBasePupilOutcomesAndProgress")]
   public string SpecialistBasePupilOutcomesAndProgress { get; set; }

   [JsonPropertyName("localAreaSendPlanIntegration")]
   public string LocalAreaSendPlanIntegration { get; set; }

   [JsonPropertyName("satelliteSiteChangeType")]
   public string SatelliteSiteChangeType { get; set; }

   [JsonPropertyName("satelliteSiteUse")]
   public string? SatelliteSiteUse { get; set; }

   [JsonPropertyName("satelliteSiteAdmissionChangesReason")]
   public string? SatelliteSiteAdmissionChangesReason { get; set; }

   [JsonPropertyName("satelliteSitePupilMovementReason")]
   public string? SatelliteSitePupilMovementReason { get; set; }

   [JsonPropertyName("satelliteSiteFacilitiesUse")]
   public string? SatelliteSiteFacilitiesUse { get; set; }

   [JsonPropertyName("satelliteSiteAccessibilityReason")]
   public string? SatelliteSiteAccessibilityReason { get; set; }

   [JsonPropertyName("satelliteSiteCapacityReason")]
   public string? SatelliteSiteCapacityReason { get; set; }

   [JsonPropertyName("satelliteSiteCurriculumSuitabilityReason")]
   public string? SatelliteSiteCurriculumSuitabilityReason { get; set; }

   [JsonPropertyName("governanceAndLeadership")]
   public string GovernanceAndLeadership { get; set; }

   [JsonPropertyName("satelliteSiteUsedForSpecialSchoolProvision")]
   public bool? SatelliteSiteUsedForSpecialSchoolProvision { get; set; }

   [JsonPropertyName("satelliteSiteProvisionManagement")]
   public string? SatelliteSiteProvisionManagement { get; set; }

   [JsonPropertyName("satelliteSiteSafeguardingResponsibility")]
   public string? SatelliteSiteSafeguardingResponsibility { get; set; }

   [JsonPropertyName("satelliteSiteMainstreamSupportReason")]
   public string? SatelliteSiteMainstreamSupportReason { get; set; }

   [JsonPropertyName("satelliteSiteAccommodationAgreementReason")]
   public string? SatelliteSiteAccommodationAgreementReason { get; set; }

   [JsonPropertyName("satelliteSiteParentAndPupilViews")]
   public string? SatelliteSiteParentAndPupilViews { get; set; }

   [JsonPropertyName("specialistBaseChangeType")]
   public string SpecialistBaseChangeType { get; set; }

   [JsonPropertyName("localAuthorityPlacements")]
   public string LocalAuthorityPlacements { get; set; }

   [JsonPropertyName("integrationWithSchoolCommunity")]
   public string IntegrationWithSchoolCommunity { get; set; }

   [JsonPropertyName("largeSpecialistBaseJustification")]
   public string LargeSpecialistBaseJustification { get; set; }

   [JsonPropertyName("eligibleForInterventionMeasures")]
   public bool? EligibleForInterventionMeasures { get; set; }

   [JsonPropertyName("eligibleForInterventionMeasuresReason")]
   public string EligibleForInterventionMeasuresReason { get; set; }

   [JsonPropertyName("continueMeetIndependentSchoolStandards")]
   public bool? ContinueMeetIndependentSchoolStandards { get; set; }

   [JsonPropertyName("notMeetIndependentSchoolStandardsReason")]
   public string NotMeetIndependentSchoolStandardsReason { get; set; }

   [JsonPropertyName("continueComplyWithFireSafetyOrder")]
   public bool? ContinueComplyWithFireSafetyOrder { get; set; }

   [JsonPropertyName("notComplyWithFireSafetyOrderReason")]
   public string NotComplyWithFireSafetyOrderReason { get; set; }

   [JsonPropertyName("senMainstreamPupilPlaceChangeType")]
   public string SenMainstreamPupilPlaceChangeType { get; set; }

   [JsonPropertyName("publicSectorEqualityDutyStatement")]
   public string? PublicSectorEqualityDutyStatement { get; set; }

   [JsonPropertyName("psedImpactMitigation")]
   public string PsedImpactMitigation { get; set; }

   [JsonPropertyName("pupilEquityConsiderations")]
   public string PupilEquityConsiderations { get; set; }

   [JsonPropertyName("landTransactionProposalRequired")]
   public bool? LandTransactionProposalRequired { get; set; }

   [JsonPropertyName("landTransactionProposalSubmitted")]
   public bool? LandTransactionProposalSubmitted { get; set; }

   [JsonPropertyName("landTransactionProposalNotSubmittedReason")]
   public string LandTransactionProposalNotSubmittedReason { get; set; }

   [JsonPropertyName("planningPermissionRequired")]
   public bool? PlanningPermissionRequired { get; set; }

   [JsonPropertyName("planningPermissionObtained")]
   public bool? PlanningPermissionObtained { get; set; }

   [JsonPropertyName("planningPermissionNotObtainedReason")]
   public string PlanningPermissionNotObtainedReason { get; set; }

   [JsonPropertyName("fundingRequired")]
   public bool? FundingRequired { get; set; }

   [JsonPropertyName("fundingSecured")]
   public bool? FundingSecured { get; set; }

   [JsonPropertyName("fundingDetails")]
   public string FundingDetails { get; set; }
}

public class SchemaEventMetadata
{
   [JsonPropertyName("applicationId")]
   public string ApplicationId { get; set; }

   [JsonPropertyName("applicationReference")]
   public string ApplicationReference { get; set; }

   [JsonPropertyName("templateId")]
   public string TemplateId { get; set; }

   [JsonPropertyName("submittedByUserId")]
   public Guid? SubmittedByUserId { get; set; }

   [JsonPropertyName("submittedByEmail")]
   public string SubmittedByEmail { get; set; }

   [JsonPropertyName("submittedByFullName")]
   public string SubmittedByFullName { get; set; }

   [JsonPropertyName("submittedOn")]
   public DateTimeOffset? SubmittedOn { get; set; }
}
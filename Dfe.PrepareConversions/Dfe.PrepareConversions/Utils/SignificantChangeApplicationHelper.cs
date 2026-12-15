#nullable enable

using Dfe.PrepareConversions.Data.Models.SignificantChange;
using Dfe.PrepareConversions.ViewModels;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Dfe.PrepareConversions.Utils;

public static class SignificantChangeApplicationHelper
{
   public static SignificantChangeApplicationInformationViewModel BuildModel(
      SignificantChangeApplicationInformationResponse? response,
      SignificantChangeApplicationImportStatus fallbackStatus)
   {
      response ??= new SignificantChangeApplicationInformationResponse();

      return new SignificantChangeApplicationInformationViewModel(fallbackStatus)
      {
         ApplicationId = response.ApplicationId,
         ApplicationReference = response.ApplicationReference,
         SubmittedByUserId = response.SubmittedByUserId,
         SubmittedByEmail = response.SubmittedByEmail,
         SubmittedByFullName = response.SubmittedByFullName,
         SubmittedOn = response.SubmittedOn,
         SignificantChangeDate = response.SignificantChangeDate,
         SignificantChangeAlreadyMade = response.SignificantChangeAlreadyMade,
         RequestAdmissionsVariation = response.RequestAdmissionsVariation,
         ProposedAdmissionsChanges = response.ProposedAdmissionsChanges,
         DraftAdmissionsArrangementsFileIds = response.DraftAdmissionsArrangementsFileIds,
         NewSixthFormWithoutExternalPan = response.NewSixthFormWithoutExternalPan,
         ThreeWeekConsultationCompleted = response.ThreeWeekConsultationCompleted,
         ConsultationStartDate = response.ConsultationStartDate,
         ConsultationEndDate = response.ConsultationEndDate,
         ConsultationOutcomesSummary = response.ConsultationOutcomesSummary,
         ConsultationEvidenceFileIds = response.ConsultationEvidenceFileIds,
         LocalAuthorityRaisedAnyObjections = response.LocalAuthorityRaisedAnyObjections,
         LocalAuthorityObjections = response.LocalAuthorityObjections,
         NoLocalAuthorityObjectionsEvidenceFileIds = response.NoLocalAuthorityObjectionsEvidenceFileIds,
         ReligiousBodyConsentRequired = response.ReligiousBodyConsentRequired,
         ReligiousBodyConsentSecured = response.ReligiousBodyConsentSecured,
         ReligiousBodyConsentSecuredEvidenceFileIds = response.ReligiousBodyConsentSecuredEvidenceFileIds,
         ReligiousBodyConsentNotSecuredReason = response.ReligiousBodyConsentNotSecuredReason,
         RemovingSixthForm = response.RemovingSixthForm,
         SpecialistBaseParentalEngagement = response.SpecialistBaseParentalEngagement,
         InspectionInLastTwoMonths = response.InspectionInLastTwoMonths,
         OfstedOutcomeIfKnown = response.OfstedOutcomeIfKnown,
         ChangeImpactSenProvision = response.ChangeImpactSenProvision,
         SenProvision = response.SenProvision,
         SignificantChangeDescriptionAndRationale = response.SignificantChangeDescriptionAndRationale,
         SpecialistBaseCurriculumOffer = response.SpecialistBaseCurriculumOffer,
         SpecialistBasePupilOutcomesAndProgress = response.SpecialistBasePupilOutcomesAndProgress,
         LocalAreaSendPlanIntegration = response.LocalAreaSendPlanIntegration,
         SatelliteSiteChangeType = response.SatelliteSiteChangeType,
         SatelliteSiteUse = response.SatelliteSiteUse,
         SatelliteSiteAdmissionChangesReason = response.SatelliteSiteAdmissionChangesReason,
         SatelliteSitePupilMovementReason = response.SatelliteSitePupilMovementReason,
         SatelliteSiteFacilitiesUse = response.SatelliteSiteFacilitiesUse,
         SatelliteSiteAccessibilityReason = response.SatelliteSiteAccessibilityReason,
         SatelliteSiteCapacityReason = response.SatelliteSiteCapacityReason,
         SatelliteSiteCurriculumSuitabilityReason = response.SatelliteSiteCurriculumSuitabilityReason,
         GovernanceAndLeadership = response.GovernanceAndLeadership,
         SatelliteSiteUsedForSpecialSchoolProvision = response.SatelliteSiteUsedForSpecialSchoolProvision,
         SatelliteSiteProvisionManagement = response.SatelliteSiteProvisionManagement,
         SatelliteSiteSafeguardingResponsibility = response.SatelliteSiteSafeguardingResponsibility,
         SatelliteSiteMainstreamSupportReason = response.SatelliteSiteMainstreamSupportReason,
         SatelliteSiteAccommodationAgreementReason = response.SatelliteSiteAccommodationAgreementReason,
         SatelliteSiteParentAndPupilViews = response.SatelliteSiteParentAndPupilViews,
         SpecialistBaseChangeType = response.SpecialistBaseChangeType,
         LocalAuthorityPlacements = response.LocalAuthorityPlacements,
         IntegrationWithSchoolCommunity = response.IntegrationWithSchoolCommunity,
         LargeSpecialistBaseJustification = response.LargeSpecialistBaseJustification,
         EligibleForInterventionMeasures = response.EligibleForInterventionMeasures,
         EligibleForInterventionMeasuresReason = response.EligibleForInterventionMeasuresReason,
         ContinueMeetIndependentSchoolStandards = response.ContinueMeetIndependentSchoolStandards,
         NotMeetIndependentSchoolStandardsReason = response.NotMeetIndependentSchoolStandardsReason,
         ContinueComplyWithFireSafetyOrder = response.ContinueComplyWithFireSafetyOrder,
         NotComplyWithFireSafetyOrderReason = response.NotComplyWithFireSafetyOrderReason,
         SenMainstreamPupilPlaceChangeType = response.SenMainstreamPupilPlaceChangeType,
         PublicSectorEqualityDutyStatement = response.PublicSectorEqualityDutyStatement,
         PsedImpactMitigation = response.PsedImpactMitigation,
         PupilEquityConsiderations = response.PupilEquityConsiderations,
         LandTransactionProposalRequired = response.LandTransactionProposalRequired,
         LandTransactionProposalSubmitted = response.LandTransactionProposalSubmitted,
         LandTransactionProposalNotSubmittedReason = response.LandTransactionProposalNotSubmittedReason,
         PlanningPermissionRequired = response.PlanningPermissionRequired,
         PlanningPermissionObtained = response.PlanningPermissionObtained,
         PlanningPermissionNotObtainedReason = response.PlanningPermissionNotObtainedReason,
         FundingRequired = response.FundingRequired,
         FundingSecured = response.FundingSecured,
         FundingDetails = response.FundingDetails
      };
   }

   private sealed record ApplicationField(
      string Label,
      Func<SignificantChangeApplicationInformationViewModel, object?> Read);

   private static readonly ApplicationField SignificantChangeDate =
      new("Effective date of the change", application => application.SignificantChangeDate);
   private static readonly ApplicationField SignificantChangeAlreadyMade =
      new("Has the change already been made?", application => application.SignificantChangeAlreadyMade);
   private static readonly ApplicationField RequestAdmissionsVariation =
      new("Is an admissions variation required?", application => application.RequestAdmissionsVariation);
   private static readonly ApplicationField ProposedAdmissionsChanges =
      new("Proposed admissions changes", application => application.ProposedAdmissionsChanges);
   private static readonly ApplicationField DraftAdmissionsArrangementsFileIds =
      new("Draft admissions arrangements (file IDs)", application => application.DraftAdmissionsArrangementsFileIds);
   private static readonly ApplicationField NewSixthFormWithoutExternalPan =
      new("New sixth form without an external PAN", application => application.NewSixthFormWithoutExternalPan);
   private static readonly ApplicationField ThreeWeekConsultationCompleted =
      new("Has a 3-week consultation been completed?", application => application.ThreeWeekConsultationCompleted);
   private static readonly ApplicationField ConsultationStartDate =
      new("Consultation start date", application => application.ConsultationStartDate);
   private static readonly ApplicationField ConsultationEndDate =
      new("Consultation end date", application => application.ConsultationEndDate);
   private static readonly ApplicationField ConsultationOutcomesSummary =
      new("Consultation outcomes", application => application.ConsultationOutcomesSummary);
   private static readonly ApplicationField ConsultationEvidenceFileIds =
      new("Consultation evidence (file IDs)", application => application.ConsultationEvidenceFileIds);
   private static readonly ApplicationField LocalAuthorityRaisedAnyObjections =
      new("Has a local authority raised any objections?", application => application.LocalAuthorityRaisedAnyObjections);
   private static readonly ApplicationField LocalAuthorityObjections =
      new("Local authority objections", application => application.LocalAuthorityObjections);
   private static readonly ApplicationField NoLocalAuthorityObjectionsEvidenceFileIds =
      new("Evidence of no local authority objections (file IDs)", application => application.NoLocalAuthorityObjectionsEvidenceFileIds);
   private static readonly ApplicationField ReligiousBodyConsentRequired =
      new("Is consent from a religious body required?", application => application.ReligiousBodyConsentRequired);
   private static readonly ApplicationField ReligiousBodyConsentSecured =
      new("Has religious body consent been secured?", application => application.ReligiousBodyConsentSecured);
   private static readonly ApplicationField ReligiousBodyConsentSecuredEvidenceFileIds =
      new("Evidence of religious body consent (file IDs)", application => application.ReligiousBodyConsentSecuredEvidenceFileIds);
   private static readonly ApplicationField ReligiousBodyConsentNotSecuredReason =
      new("Why has consent not been secured?", application => application.ReligiousBodyConsentNotSecuredReason);
   private static readonly ApplicationField RemovingSixthForm =
      new("Plans for removing a sixth form", application => application.RemovingSixthForm);
   private static readonly ApplicationField SpecialistBaseParentalEngagement =
      new("Specialist base parental engagement", application => application.SpecialistBaseParentalEngagement);
   private static readonly ApplicationField InspectionInLastTwoMonths =
      new("Has the academy had an inspection in the last 2 months?", application => application.InspectionInLastTwoMonths);
   private static readonly ApplicationField OfstedOutcomeIfKnown =
      new("Ofsted outcome, if known", application => application.OfstedOutcomeIfKnown);
   private static readonly ApplicationField ChangeImpactSenProvision =
      new("Will the change impact SEN provision?", application => application.ChangeImpactSenProvision);
   private static readonly ApplicationField SenProvision =
      new("SEN provision", application => application.SenProvision);
   private static readonly ApplicationField SignificantChangeDescriptionAndRationale =
      new("Description and rationale for the significant change", application => application.SignificantChangeDescriptionAndRationale);
   private static readonly ApplicationField SpecialistBaseCurriculumOffer =
      new("Specialist base curriculum offer", application => application.SpecialistBaseCurriculumOffer);
   private static readonly ApplicationField SpecialistBasePupilOutcomesAndProgress =
      new("Specialist base pupil outcomes and progress", application => application.SpecialistBasePupilOutcomesAndProgress);
   private static readonly ApplicationField LocalAreaSendPlanIntegration =
      new("Integration with the Local Area SEND plan", application => application.LocalAreaSendPlanIntegration);
   private static readonly ApplicationField SatelliteSiteChangeType =
      new("Type of satellite site change", application => application.SatelliteSiteChangeType);
   private static readonly ApplicationField SatelliteSiteUse =
      new("Use of the satellite site", application => application.SatelliteSiteUse);
   private static readonly ApplicationField SatelliteSiteAdmissionChangesReason =
      new("Reasons for admissions changes", application => application.SatelliteSiteAdmissionChangesReason);
   private static readonly ApplicationField SatelliteSitePupilMovementReason =
      new("Reasons for pupil movement", application => application.SatelliteSitePupilMovementReason);
   private static readonly ApplicationField SatelliteSiteFacilitiesUse =
      new("Use of facilities", application => application.SatelliteSiteFacilitiesUse);
   private static readonly ApplicationField SatelliteSiteAccessibilityReason =
      new("Accessibility", application => application.SatelliteSiteAccessibilityReason);
   private static readonly ApplicationField SatelliteSiteCapacityReason =
      new("Capacity", application => application.SatelliteSiteCapacityReason);
   private static readonly ApplicationField SatelliteSiteCurriculumSuitabilityReason =
      new("Curriculum suitability", application => application.SatelliteSiteCurriculumSuitabilityReason);
   private static readonly ApplicationField GovernanceAndLeadership =
      new("Governance and leadership", application => application.GovernanceAndLeadership);
   private static readonly ApplicationField SatelliteSiteUsedForSpecialSchoolProvision =
      new("Will the satellite site be used for special school provision?", application => application.SatelliteSiteUsedForSpecialSchoolProvision);
   private static readonly ApplicationField SatelliteSiteProvisionManagement =
      new("Management of satellite site provision", application => application.SatelliteSiteProvisionManagement);
   private static readonly ApplicationField SatelliteSiteSafeguardingResponsibility =
      new("Safeguarding responsibilities", application => application.SatelliteSiteSafeguardingResponsibility);
   private static readonly ApplicationField SatelliteSiteMainstreamSupportReason =
      new("Mainstream school support", application => application.SatelliteSiteMainstreamSupportReason);
   private static readonly ApplicationField SatelliteSiteAccommodationAgreementReason =
      new("Accommodation arrangements", application => application.SatelliteSiteAccommodationAgreementReason);
   private static readonly ApplicationField SatelliteSiteParentAndPupilViews =
      new("Views of parents and pupils", application => application.SatelliteSiteParentAndPupilViews);
   private static readonly ApplicationField SpecialistBaseChangeType =
      new("Type of specialist base change", application => application.SpecialistBaseChangeType);
   private static readonly ApplicationField LocalAuthorityPlacements =
      new("Local authority placements", application => application.LocalAuthorityPlacements);
   private static readonly ApplicationField IntegrationWithSchoolCommunity =
      new("Integration with the school community", application => application.IntegrationWithSchoolCommunity);
   private static readonly ApplicationField LargeSpecialistBaseJustification =
      new("Justification for a specialist base of 50 or more pupils", application => application.LargeSpecialistBaseJustification);
   private static readonly ApplicationField EligibleForInterventionMeasures =
      new("Is the academy eligible for intervention measures?", application => application.EligibleForInterventionMeasures);
   private static readonly ApplicationField EligibleForInterventionMeasuresReason =
      new("Reasons for eligibility for intervention measures", application => application.EligibleForInterventionMeasuresReason);
   private static readonly ApplicationField ContinueMeetIndependentSchoolStandards =
      new("Will the academy continue to meet independent school standards?", application => application.ContinueMeetIndependentSchoolStandards);
   private static readonly ApplicationField NotMeetIndependentSchoolStandardsReason =
      new("Why independent school standards will not be met", application => application.NotMeetIndependentSchoolStandardsReason);
   private static readonly ApplicationField ContinueComplyWithFireSafetyOrder =
      new("Will the academy continue to comply with the Fire Safety Order?", application => application.ContinueComplyWithFireSafetyOrder);
   private static readonly ApplicationField NotComplyWithFireSafetyOrderReason =
      new("Why the Fire Safety Order will not be complied with", application => application.NotComplyWithFireSafetyOrderReason);
   private static readonly ApplicationField SenMainstreamPupilPlaceChangeType =
      new("Change to SEN pupil places in mainstream provision", application => application.SenMainstreamPupilPlaceChangeType);
   private static readonly ApplicationField PublicSectorEqualityDutyStatement =
      new("Public Sector Equality Duty statement", application => application.PublicSectorEqualityDutyStatement);
   private static readonly ApplicationField PsedImpactMitigation =
      new("Proposed impact mitigation", application => application.PsedImpactMitigation);
   private static readonly ApplicationField PupilEquityConsiderations =
      new("Pupil equity considerations", application => application.PupilEquityConsiderations);
   private static readonly ApplicationField LandTransactionProposalRequired =
      new("Is a land transaction proposal required?", application => application.LandTransactionProposalRequired);
   private static readonly ApplicationField LandTransactionProposalSubmitted =
      new("Has a land transaction proposal been submitted?", application => application.LandTransactionProposalSubmitted);
   private static readonly ApplicationField LandTransactionProposalNotSubmittedReason =
      new("Why has a land transaction proposal not been submitted?", application => application.LandTransactionProposalNotSubmittedReason);
   private static readonly ApplicationField PlanningPermissionRequired =
      new("Is planning permission required?", application => application.PlanningPermissionRequired);
   private static readonly ApplicationField PlanningPermissionObtained =
      new("Has planning permission been obtained?", application => application.PlanningPermissionObtained);
   private static readonly ApplicationField PlanningPermissionNotObtainedReason =
      new("Why has planning permission not been obtained?", application => application.PlanningPermissionNotObtainedReason);
   private static readonly ApplicationField FundingRequired =
      new("Is funding required?", application => application.FundingRequired);
   private static readonly ApplicationField FundingSecured =
      new("Has funding been secured?", application => application.FundingSecured);
   private static readonly ApplicationField FundingDetails =
      new("Funding arrangements", application => application.FundingDetails);

   private static IReadOnlyList<ApplicationField> GetTaskFields(SignificantChangeApplicationTask task) => task switch
   {
      SignificantChangeApplicationTask.DecisionAndImplementationDates =>
      [
         SignificantChangeDate,
         SignificantChangeAlreadyMade
      ],
      SignificantChangeApplicationTask.AdmissionsVariationDetails =>
      [
         RequestAdmissionsVariation,
         ProposedAdmissionsChanges,
         DraftAdmissionsArrangementsFileIds,
         NewSixthFormWithoutExternalPan
      ],
      SignificantChangeApplicationTask.Consultation =>
      [
         ThreeWeekConsultationCompleted,
         ConsultationStartDate,
         ConsultationEndDate,
         ConsultationOutcomesSummary,
         ConsultationEvidenceFileIds
      ],
      SignificantChangeApplicationTask.LocalAuthorityObjections =>
      [
         LocalAuthorityRaisedAnyObjections,
         LocalAuthorityObjections,
         NoLocalAuthorityObjectionsEvidenceFileIds
      ],
      SignificantChangeApplicationTask.ReligiousBodies =>
      [
         ReligiousBodyConsentRequired,
         ReligiousBodyConsentSecured,
         ReligiousBodyConsentSecuredEvidenceFileIds,
         ReligiousBodyConsentNotSecuredReason
      ],
      // ProposedAdmissionsChanges is context, not a dedicated list of notified stakeholders.
      SignificantChangeApplicationTask.OtherStakeholderEngagement =>
      [
         ConsultationOutcomesSummary,
         ProposedAdmissionsChanges,
         RemovingSixthForm,
         SpecialistBaseParentalEngagement
      ],
      // The Ofsted task owns the existing conditional display decision.
      SignificantChangeApplicationTask.Ofsted =>
      [
         InspectionInLastTwoMonths,
         OfstedOutcomeIfKnown
      ],
      SignificantChangeApplicationTask.ImpactOnSenProvision =>
      [
         ChangeImpactSenProvision,
         SenProvision,
         SignificantChangeDescriptionAndRationale,
         SenMainstreamPupilPlaceChangeType,
         SpecialistBaseCurriculumOffer,
         SpecialistBasePupilOutcomesAndProgress
      ],
      SignificantChangeApplicationTask.LocalSenPlans =>
      [
         LocalAreaSendPlanIntegration,
         SenProvision
      ],
      SignificantChangeApplicationTask.SatelliteSiteArrangement =>
      [
         SatelliteSiteChangeType,
         SignificantChangeDescriptionAndRationale,
         SatelliteSiteUse,
         SatelliteSiteAdmissionChangesReason,
         SatelliteSitePupilMovementReason,
         SatelliteSiteFacilitiesUse,
         SatelliteSiteAccessibilityReason,
         SatelliteSiteCapacityReason,
         SatelliteSiteCurriculumSuitabilityReason,
         GovernanceAndLeadership
      ],
      SignificantChangeApplicationTask.SpecialSchoolSatelliteSiteConsiderations =>
      [
         SatelliteSiteChangeType,
         SignificantChangeDescriptionAndRationale,
         SatelliteSiteUse,
         SatelliteSiteAdmissionChangesReason,
         SatelliteSitePupilMovementReason,
         SatelliteSiteFacilitiesUse,
         SatelliteSiteAccessibilityReason,
         SatelliteSiteCapacityReason,
         SatelliteSiteCurriculumSuitabilityReason,
         GovernanceAndLeadership,
         SenProvision
      ],
      SignificantChangeApplicationTask.MainstreamSchoolSatelliteConsiderations =>
      [
         SatelliteSiteUsedForSpecialSchoolProvision,
         SatelliteSiteProvisionManagement,
         SatelliteSiteSafeguardingResponsibility,
         SatelliteSiteMainstreamSupportReason,
         SatelliteSiteAccommodationAgreementReason,
         SatelliteSiteParentAndPupilViews,
         SatelliteSiteFacilitiesUse,
         SenProvision,
         SatelliteSiteUse,
         SatelliteSiteAdmissionChangesReason,
         SatelliteSitePupilMovementReason,
         SatelliteSiteCurriculumSuitabilityReason
      ],
      SignificantChangeApplicationTask.TrustExperienceAndGovernance =>
      [
         GovernanceAndLeadership,
         SignificantChangeDescriptionAndRationale
      ],
      SignificantChangeApplicationTask.SpecialistBaseConsiderations =>
      [
         SpecialistBaseChangeType,
         SignificantChangeDescriptionAndRationale,
         SenProvision,
         GovernanceAndLeadership,
         LocalAuthorityPlacements,
         SpecialistBaseCurriculumOffer,
         SpecialistBaseParentalEngagement,
         SpecialistBasePupilOutcomesAndProgress,
         IntegrationWithSchoolCommunity,
         LargeSpecialistBaseJustification,
         LocalAreaSendPlanIntegration
      ],
      SignificantChangeApplicationTask.AcademyPerformanceConcerns =>
      [
         EligibleForInterventionMeasures,
         EligibleForInterventionMeasuresReason,
         ContinueMeetIndependentSchoolStandards,
         NotMeetIndependentSchoolStandardsReason,
         ContinueComplyWithFireSafetyOrder,
         NotComplyWithFireSafetyOrderReason,
         SenMainstreamPupilPlaceChangeType,
         SenProvision
      ],
      SignificantChangeApplicationTask.PublicSectorEqualityDuty =>
      [
         PublicSectorEqualityDutyStatement,
         PsedImpactMitigation,
         PupilEquityConsiderations
      ],
      SignificantChangeApplicationTask.LandTransactionApplication =>
      [
         LandTransactionProposalRequired,
         LandTransactionProposalSubmitted,
         LandTransactionProposalNotSubmittedReason
      ],
      SignificantChangeApplicationTask.PlanningPermission =>
      [
         PlanningPermissionRequired,
         PlanningPermissionObtained,
         PlanningPermissionNotObtainedReason
      ],
      SignificantChangeApplicationTask.Funding =>
      [
         FundingRequired,
         FundingSecured,
         FundingDetails
      ],
      SignificantChangeApplicationTask.AdmissionsVariationRecommendation =>
      [
         RequestAdmissionsVariation,
         ProposedAdmissionsChanges,
         SignificantChangeDate,
         DraftAdmissionsArrangementsFileIds,
         NewSixthFormWithoutExternalPan
      ],
      _ => []
   };

   public static IReadOnlyList<SignificantChangeApplicationInformationFieldViewModel> BuildFields(
      SignificantChangeApplicationInformationViewModel applicationInformation,
      SignificantChangeApplicationTask task)
   {
      ArgumentNullException.ThrowIfNull(applicationInformation);
      var definitions = GetTaskFields(task);

      List<SignificantChangeApplicationInformationFieldViewModel> fields = [];
      foreach (var definition in definitions)
      {
         var value = FormatValue(definition.Read(applicationInformation));
         if (!string.IsNullOrWhiteSpace(value))
         {
            fields.Add(new SignificantChangeApplicationInformationFieldViewModel(definition.Label, value));
         }
      }

      return fields;
   }

   private static string? FormatValue(object? value) => value switch
   {
      null => null,
      string text => string.IsNullOrWhiteSpace(text) ? null : text,
      bool flag => flag ? "Yes" : "No",
      DateOnly date => date.ToString("d MMMM yyyy", CultureInfo.GetCultureInfo("en-GB")),
      DateTimeOffset date => date.ToString("d MMMM yyyy", CultureInfo.GetCultureInfo("en-GB")),
      DateTime date => date.ToString("d MMMM yyyy", CultureInfo.GetCultureInfo("en-GB")),
      IEnumerable values => FormatCollection(values),
      _ => Convert.ToString(value, CultureInfo.GetCultureInfo("en-GB"))
   };

   private static string? FormatCollection(IEnumerable values)
   {
      var items = values.Cast<object?>()
         .Select(FormatValue)
         .Where(value => !string.IsNullOrWhiteSpace(value));
      var result = string.Join(", ", items);
      return string.IsNullOrWhiteSpace(result) ? null : result;
   }

   private static readonly Dictionary<string, string> KnownOptionText =
      new (StringComparer.Ordinal)
      {
         ["unlikelyDisproportionateImpact"] = "Unlikely to have a disproportionate impact",
         ["impactsNotDisproportionateOnBalance"] = "Likely to have impacts but not disproportionate on balance",
         ["likelyDisproportionateImpact"] = "Likely to have a disproportionate impact"
      };

   private sealed record ApplicationDataField<TData>(
      string Question,
      Func<TData, object?> Property,
      int Order,
      Func<TData, bool>? When = null);

   public static SignificantChangeTaskApplicationInformationViewModel? BuildTaskApplicationInformation(
      SignificantChangeProjectViewBaseModel project,
      SignificantChangeApplicationTask task)
   {
      ArgumentNullException.ThrowIfNull(project);

      return task switch
      {
         SignificantChangeApplicationTask.DecisionAndImplementationDates =>
            BuildSection(
               project.ProjectDatesApplicationData,
               data => data.ImportStatus,
               [
                  new ApplicationDataField<SignificantChangeProjectDatesApplicationDataResponse>(
                     "Effective date of the change",
                     data => data.SignificantChangeDate,
                     1),
                  new ApplicationDataField<SignificantChangeProjectDatesApplicationDataResponse>(
                     "Has the change already been made?",
                     data => data.SignificantChangeAlreadyMade,
                     2)
               ]),

         SignificantChangeApplicationTask.AdmissionsVariationDetails =>
            BuildSection(
               project.AdmissionsVariationApplicationData,
               data => data.ImportStatus,
               [
                  new ApplicationDataField<SignificantChangeAdmissionsVariationApplicationDataResponse>(
                     "Is an admissions variation required?",
                     data => data.RequestAdmissionsVariation,
                     1),
                  new ApplicationDataField<SignificantChangeAdmissionsVariationApplicationDataResponse>(
                     "Proposed admissions changes",
                     data => data.ProposedAdmissionsChanges,
                     2),
                  new ApplicationDataField<SignificantChangeAdmissionsVariationApplicationDataResponse>(
                     "Draft admissions arrangements (file IDs)",
                     data => data.DraftAdmissionsArrangementsFileIds,
                     3),
                  new ApplicationDataField<SignificantChangeAdmissionsVariationApplicationDataResponse>(
                     "New sixth form without an external PAN",
                     data => data.NewSixthFormWithoutExternalPan,
                     4)
               ]),

         SignificantChangeApplicationTask.Consultation =>
            BuildSection(
               project.ConsultationApplicationData,
               data => data.ImportStatus,
               [
                  new ApplicationDataField<SignificantChangeConsultationApplicationDataResponse>(
                     "Has a 3-week consultation been completed?",
                     data => data.ThreeWeekConsultationCompleted,
                     1),
                  new ApplicationDataField<SignificantChangeConsultationApplicationDataResponse>(
                     "Consultation start date",
                     data => data.ConsultationStartDate,
                     2),
                  new ApplicationDataField<SignificantChangeConsultationApplicationDataResponse>(
                     "Consultation end date",
                     data => data.ConsultationEndDate,
                     3),
                  new ApplicationDataField<SignificantChangeConsultationApplicationDataResponse>(
                     "Consultation outcomes",
                     data => data.ConsultationOutcomesSummary,
                     4),
                  new ApplicationDataField<SignificantChangeConsultationApplicationDataResponse>(
                     "Consultation evidence (file IDs)",
                     data => data.ConsultationEvidenceFileIds,
                     5)
               ]),

         SignificantChangeApplicationTask.LocalAuthorityObjections =>
            BuildSection(
               project.LocalAuthorityObjectionsApplicationData,
               data => data.ImportStatus,
               [
                  new ApplicationDataField<SignificantChangeLocalAuthorityObjectionsApplicationDataResponse>(
                     "Has a local authority raised any objections?",
                     data => data.LocalAuthorityRaisedAnyObjections,
                     1),
                  new ApplicationDataField<SignificantChangeLocalAuthorityObjectionsApplicationDataResponse>(
                     "Local authority objections",
                     data => data.LocalAuthorityObjections,
                     2,
                     data => data.LocalAuthorityRaisedAnyObjections == true),
                  new ApplicationDataField<SignificantChangeLocalAuthorityObjectionsApplicationDataResponse>(
                     "Evidence of no local authority objections (file IDs)",
                     data => data.NoLocalAuthorityObjectionsEvidenceFileIds,
                     3,
                     data => data.LocalAuthorityRaisedAnyObjections == false)
               ]),

         SignificantChangeApplicationTask.ReligiousBodies =>
            BuildSection(
               project.ReligiousBodyConsultationApplicationData,
               data => data.ImportStatus,
               [
                  new ApplicationDataField<SignificantChangeReligiousBodyConsultationApplicationDataResponse>(
                     "Is consent from a religious body required?",
                     data => data.ReligiousBodyConsentRequired,
                     1),
                  new ApplicationDataField<SignificantChangeReligiousBodyConsultationApplicationDataResponse>(
                     "Has religious body consent been secured?",
                     data => data.ReligiousBodyConsentSecured,
                     2,
                     data => data.ReligiousBodyConsentRequired == true),
                  new ApplicationDataField<SignificantChangeReligiousBodyConsultationApplicationDataResponse>(
                     "Evidence of religious body consent (file IDs)",
                     data => data.ReligiousBodyConsentSecuredEvidenceFileIds,
                     3,
                     data => data.ReligiousBodyConsentSecured == true),
                  new ApplicationDataField<SignificantChangeReligiousBodyConsultationApplicationDataResponse>(
                     "Why has consent not been secured?",
                     data => data.ReligiousBodyConsentNotSecuredReason,
                     4,
                     data => data.ReligiousBodyConsentSecured == false)
               ]),

         SignificantChangeApplicationTask.OtherStakeholderEngagement =>
            BuildSection(
               project.OtherStakeholderEngagementApplicationData,
               data => data.ImportStatus,
               [
                  new ApplicationDataField<SignificantChangeOtherStakeholderEngagementApplicationDataResponse>(
                     "Consultation outcomes",
                     data => data.ConsultationOutcomesSummary,
                     1),
                  new ApplicationDataField<SignificantChangeOtherStakeholderEngagementApplicationDataResponse>(
                     "Proposed admissions changes",
                     data => data.ProposedAdmissionsChanges,
                     2),
                  new ApplicationDataField<SignificantChangeOtherStakeholderEngagementApplicationDataResponse>(
                     "Plans for removing a sixth form",
                     data => data.RemovingSixthForm,
                     3),
                  new ApplicationDataField<SignificantChangeOtherStakeholderEngagementApplicationDataResponse>(
                     "Specialist base parental engagement",
                     data => data.SpecialistBaseParentalEngagement,
                     4)
               ]),

         SignificantChangeApplicationTask.Ofsted =>
            BuildSection(
               project.OfstedApplicationData,
               data => data.ImportStatus,
               [
                  new ApplicationDataField<SignificantChangeOfstedApplicationDataResponse>(
                     "Has the academy had an inspection in the last 2 months?",
                     data => data.InspectionInLastTwoMonths,
                     1),
                  new ApplicationDataField<SignificantChangeOfstedApplicationDataResponse>(
                     "Ofsted outcome, if known",
                     data => data.OfstedOutcomeIfKnown,
                     2,
                     data => data.InspectionInLastTwoMonths == true)
               ]),

         SignificantChangeApplicationTask.ImpactOnSenProvision =>
            BuildSection(
               project.ImpactOnSenProvisionApplicationData,
               data => data.ImportStatus,
               [
                  new ApplicationDataField<SignificantChangeImpactOnSenProvisionApplicationDataResponse>(
                     "Will the change impact SEN provision?",
                     data => data.ChangeImpactSenProvision,
                     1),
                  new ApplicationDataField<SignificantChangeImpactOnSenProvisionApplicationDataResponse>(
                     "SEN provision",
                     data => data.SenProvision,
                     2),
                  new ApplicationDataField<SignificantChangeImpactOnSenProvisionApplicationDataResponse>(
                     "Description and rationale for the significant change",
                     data => data.SignificantChangeDescriptionAndRationale,
                     3),
                  new ApplicationDataField<SignificantChangeImpactOnSenProvisionApplicationDataResponse>(
                     "Change to SEN pupil places in mainstream provision",
                     data => data.SenMainstreamPupilPlaceChangeType,
                     4),
                  new ApplicationDataField<SignificantChangeImpactOnSenProvisionApplicationDataResponse>(
                     "Specialist base curriculum offer",
                     data => data.SpecialistBaseCurriculumOffer,
                     5),
                  new ApplicationDataField<SignificantChangeImpactOnSenProvisionApplicationDataResponse>(
                     "Specialist base pupil outcomes and progress",
                     data => data.SpecialistBasePupilOutcomesAndProgress,
                     6)
               ]),

         SignificantChangeApplicationTask.LocalSenPlans =>
            BuildSection(
               project.LocalSenPlansApplicationData,
               data => data.ImportStatus,
               [
                  new ApplicationDataField<SignificantChangeLocalSenPlansApplicationDataResponse>(
                     "Integration with the Local Area SEND plan",
                     data => data.LocalAreaSendPlanIntegration,
                     1),
                  new ApplicationDataField<SignificantChangeLocalSenPlansApplicationDataResponse>(
                     "SEN provision",
                     data => data.SenProvision,
                     2)
               ]),

         SignificantChangeApplicationTask.SatelliteSiteArrangement =>
            BuildSection(
               project.SatelliteSiteArrangementApplicationData,
               data => data.ImportStatus,
               [
                  new ApplicationDataField<SignificantChangeSatelliteSiteArrangementApplicationDataResponse>(
                     "Type of satellite site change",
                     data => data.SatelliteSiteChangeType,
                     1),
                  new ApplicationDataField<SignificantChangeSatelliteSiteArrangementApplicationDataResponse>(
                     "Description and rationale for the significant change",
                     data => data.SignificantChangeDescriptionAndRationale,
                     2),
                  new ApplicationDataField<SignificantChangeSatelliteSiteArrangementApplicationDataResponse>(
                     "Use of the satellite site",
                     data => data.SatelliteSiteUse,
                     3),
                  new ApplicationDataField<SignificantChangeSatelliteSiteArrangementApplicationDataResponse>(
                     "Reasons for admissions changes",
                     data => data.SatelliteSiteAdmissionChangesReason,
                     4),
                  new ApplicationDataField<SignificantChangeSatelliteSiteArrangementApplicationDataResponse>(
                     "Reasons for pupil movement",
                     data => data.SatelliteSitePupilMovementReason,
                     5),
                  new ApplicationDataField<SignificantChangeSatelliteSiteArrangementApplicationDataResponse>(
                     "Use of facilities",
                     data => data.SatelliteSiteFacilitiesUse,
                     6),
                  new ApplicationDataField<SignificantChangeSatelliteSiteArrangementApplicationDataResponse>(
                     "Accessibility",
                     data => data.SatelliteSiteAccessibilityReason,
                     7),
                  new ApplicationDataField<SignificantChangeSatelliteSiteArrangementApplicationDataResponse>(
                     "Capacity",
                     data => data.SatelliteSiteCapacityReason,
                     8),
                  new ApplicationDataField<SignificantChangeSatelliteSiteArrangementApplicationDataResponse>(
                     "Curriculum suitability",
                     data => data.SatelliteSiteCurriculumSuitabilityReason,
                     9),
                  new ApplicationDataField<SignificantChangeSatelliteSiteArrangementApplicationDataResponse>(
                     "Governance and leadership",
                     data => data.GovernanceAndLeadership,
                     10)
               ]),

         SignificantChangeApplicationTask.SpecialSchoolSatelliteSiteConsiderations =>
            BuildSection(
               project.SpecialSchoolSatelliteConsiderationsApplicationData,
               data => data.ImportStatus,
               [
                  new ApplicationDataField<SignificantChangeSpecialSchoolSatelliteConsiderationsApplicationDataResponse>(
                     "Type of satellite site change",
                     data => data.SatelliteSiteChangeType,
                     1),
                  new ApplicationDataField<SignificantChangeSpecialSchoolSatelliteConsiderationsApplicationDataResponse>(
                     "Description and rationale for the significant change",
                     data => data.SignificantChangeDescriptionAndRationale,
                     2),
                  new ApplicationDataField<SignificantChangeSpecialSchoolSatelliteConsiderationsApplicationDataResponse>(
                     "Use of the satellite site",
                     data => data.SatelliteSiteUse,
                     3),
                  new ApplicationDataField<SignificantChangeSpecialSchoolSatelliteConsiderationsApplicationDataResponse>(
                     "Reasons for admissions changes",
                     data => data.SatelliteSiteAdmissionChangesReason,
                     4),
                  new ApplicationDataField<SignificantChangeSpecialSchoolSatelliteConsiderationsApplicationDataResponse>(
                     "Reasons for pupil movement",
                     data => data.SatelliteSitePupilMovementReason,
                     5),
                  new ApplicationDataField<SignificantChangeSpecialSchoolSatelliteConsiderationsApplicationDataResponse>(
                     "Use of facilities",
                     data => data.SatelliteSiteFacilitiesUse,
                     6),
                  new ApplicationDataField<SignificantChangeSpecialSchoolSatelliteConsiderationsApplicationDataResponse>(
                     "Accessibility",
                     data => data.SatelliteSiteAccessibilityReason,
                     7),
                  new ApplicationDataField<SignificantChangeSpecialSchoolSatelliteConsiderationsApplicationDataResponse>(
                     "Capacity",
                     data => data.SatelliteSiteCapacityReason,
                     8),
                  new ApplicationDataField<SignificantChangeSpecialSchoolSatelliteConsiderationsApplicationDataResponse>(
                     "Curriculum suitability",
                     data => data.SatelliteSiteCurriculumSuitabilityReason,
                     9),
                  new ApplicationDataField<SignificantChangeSpecialSchoolSatelliteConsiderationsApplicationDataResponse>(
                     "Governance and leadership",
                     data => data.GovernanceAndLeadership,
                     10),
                  new ApplicationDataField<SignificantChangeSpecialSchoolSatelliteConsiderationsApplicationDataResponse>(
                     "SEN provision",
                     data => data.SenProvision,
                     11)
               ]),

         SignificantChangeApplicationTask.MainstreamSchoolSatelliteConsiderations =>
            BuildSection(
               project.MainstreamSchoolSatelliteConsiderationsApplicationData,
               data => data.ImportStatus,
               [
                  new ApplicationDataField<SignificantChangeMainstreamSchoolSatelliteConsiderationsApplicationDataResponse>(
                     "Will the satellite site be used for special school provision?",
                     data => data.SatelliteSiteUsedForSpecialSchoolProvision,
                     1),
                  new ApplicationDataField<SignificantChangeMainstreamSchoolSatelliteConsiderationsApplicationDataResponse>(
                     "Management of satellite site provision",
                     data => data.SatelliteSiteProvisionManagement,
                     2),
                  new ApplicationDataField<SignificantChangeMainstreamSchoolSatelliteConsiderationsApplicationDataResponse>(
                     "Safeguarding responsibilities",
                     data => data.SatelliteSiteSafeguardingResponsibility,
                     3),
                  new ApplicationDataField<SignificantChangeMainstreamSchoolSatelliteConsiderationsApplicationDataResponse>(
                     "Mainstream school support",
                     data => data.SatelliteSiteMainstreamSupportReason,
                     4),
                  new ApplicationDataField<SignificantChangeMainstreamSchoolSatelliteConsiderationsApplicationDataResponse>(
                     "Accommodation arrangements",
                     data => data.SatelliteSiteAccommodationAgreementReason,
                     5),
                  new ApplicationDataField<SignificantChangeMainstreamSchoolSatelliteConsiderationsApplicationDataResponse>(
                     "Views of parents and pupils",
                     data => data.SatelliteSiteParentAndPupilViews,
                     6)
               ]),

         SignificantChangeApplicationTask.TrustExperienceAndGovernance =>
            BuildSection(
               project.TrustExperienceAndGovernanceApplicationData,
               data => data.ImportStatus,
               [
                  new ApplicationDataField<SignificantChangeTrustExperienceAndGovernanceApplicationDataResponse>(
                     "Governance and leadership",
                     data => data.GovernanceAndLeadership,
                     1),
                  new ApplicationDataField<SignificantChangeTrustExperienceAndGovernanceApplicationDataResponse>(
                     "Description and rationale for the significant change",
                     data => data.SignificantChangeDescriptionAndRationale,
                     2)
               ]),

         SignificantChangeApplicationTask.SpecialistBaseConsiderations =>
            BuildSection(
               project.SpecialistBaseConsiderationsApplicationData,
               data => data.ImportStatus,
               [
                  new ApplicationDataField<SignificantChangeSpecialistBaseConsiderationsApplicationDataResponse>(
                     "Type of specialist base change",
                     data => data.SpecialistBaseChangeType,
                     1),
                  new ApplicationDataField<SignificantChangeSpecialistBaseConsiderationsApplicationDataResponse>(
                     "Description and rationale for the significant change",
                     data => data.SignificantChangeDescriptionAndRationale,
                     2),
                  new ApplicationDataField<SignificantChangeSpecialistBaseConsiderationsApplicationDataResponse>(
                     "SEN provision",
                     data => data.SenProvision,
                     3),
                  new ApplicationDataField<SignificantChangeSpecialistBaseConsiderationsApplicationDataResponse>(
                     "Governance and leadership",
                     data => data.GovernanceAndLeadership,
                     4),
                  new ApplicationDataField<SignificantChangeSpecialistBaseConsiderationsApplicationDataResponse>(
                     "Local authority placements",
                     data => data.LocalAuthorityPlacements,
                     5),
                  new ApplicationDataField<SignificantChangeSpecialistBaseConsiderationsApplicationDataResponse>(
                     "Specialist base curriculum offer",
                     data => data.SpecialistBaseCurriculumOffer,
                     6),
                  new ApplicationDataField<SignificantChangeSpecialistBaseConsiderationsApplicationDataResponse>(
                     "Specialist base parental engagement",
                     data => data.SpecialistBaseParentalEngagement,
                     7),
                  new ApplicationDataField<SignificantChangeSpecialistBaseConsiderationsApplicationDataResponse>(
                     "Specialist base pupil outcomes and progress",
                     data => data.SpecialistBasePupilOutcomesAndProgress,
                     8),
                  new ApplicationDataField<SignificantChangeSpecialistBaseConsiderationsApplicationDataResponse>(
                     "Integration with the school community",
                     data => data.IntegrationWithSchoolCommunity,
                     9),
                  new ApplicationDataField<SignificantChangeSpecialistBaseConsiderationsApplicationDataResponse>(
                     "Justification for a specialist base of 50 or more pupils",
                     data => data.LargeSpecialistBaseJustification,
                     10),
                  new ApplicationDataField<SignificantChangeSpecialistBaseConsiderationsApplicationDataResponse>(
                     "Integration with the Local Area SEND plan",
                     data => data.LocalAreaSendPlanIntegration,
                     11)
               ]),

         SignificantChangeApplicationTask.AcademyPerformanceConcerns =>
            BuildSection(
               project.AcademyPerformanceConcernsApplicationData,
               data => data.ImportStatus,
               [
                  new ApplicationDataField<SignificantChangeAcademyPerformanceConcernsApplicationDataResponse>(
                     "Is the academy eligible for intervention measures?",
                     data => data.EligibleForInterventionMeasures,
                     1),
                  new ApplicationDataField<SignificantChangeAcademyPerformanceConcernsApplicationDataResponse>(
                     "Reasons for eligibility for intervention measures",
                     data => data.EligibleForInterventionMeasuresReason,
                     2,
                     data => data.EligibleForInterventionMeasures == true),
                  new ApplicationDataField<SignificantChangeAcademyPerformanceConcernsApplicationDataResponse>(
                     "Will the academy continue to meet independent school standards?",
                     data => data.ContinueMeetIndependentSchoolStandards,
                     3),
                  new ApplicationDataField<SignificantChangeAcademyPerformanceConcernsApplicationDataResponse>(
                     "Why independent school standards will not be met",
                     data => data.NotMeetIndependentSchoolStandardsReason,
                     4,
                     data => data.ContinueMeetIndependentSchoolStandards == false),
                  new ApplicationDataField<SignificantChangeAcademyPerformanceConcernsApplicationDataResponse>(
                     "Will the academy continue to comply with the Fire Safety Order?",
                     data => data.ContinueComplyWithFireSafetyOrder,
                     5),
                  new ApplicationDataField<SignificantChangeAcademyPerformanceConcernsApplicationDataResponse>(
                     "Why the Fire Safety Order will not be complied with",
                     data => data.NotComplyWithFireSafetyOrderReason,
                     6,
                     data => data.ContinueComplyWithFireSafetyOrder == false),
                  new ApplicationDataField<SignificantChangeAcademyPerformanceConcernsApplicationDataResponse>(
                     "Change to SEN pupil places in mainstream provision",
                     data => data.SenMainstreamPupilPlaceChangeType,
                     7),
                  new ApplicationDataField<SignificantChangeAcademyPerformanceConcernsApplicationDataResponse>(
                     "SEN provision",
                     data => data.SenProvision,
                     8)
               ]),

         SignificantChangeApplicationTask.PublicSectorEqualityDuty =>
            BuildSection(
               project.PublicSectorEqualityDutyApplicationData,
               data => data.ImportStatus,
               [
                  new ApplicationDataField<SignificantChangePublicSectorEqualityDutyApplicationDataResponse>(
                     "Public Sector Equality Duty statement",
                     data => data.PublicSectorEqualityDutyStatement,
                     1),
                  new ApplicationDataField<SignificantChangePublicSectorEqualityDutyApplicationDataResponse>(
                     "Proposed impact mitigation",
                     data => data.PsedImpactMitigation,
                     2),
                  new ApplicationDataField<SignificantChangePublicSectorEqualityDutyApplicationDataResponse>(
                     "Pupil equity considerations",
                     data => data.PupilEquityConsiderations,
                     3)
               ]),

         SignificantChangeApplicationTask.LandTransactionApplication =>
            BuildSection(
               project.LandTransactionApplicationData,
               data => data.ImportStatus,
               [
                  new ApplicationDataField<SignificantChangeLandTransactionApplicationDataResponse>(
                     "Is a land transaction proposal required?",
                     data => data.LandTransactionProposalRequired,
                     1),
                  new ApplicationDataField<SignificantChangeLandTransactionApplicationDataResponse>(
                     "Has a land transaction proposal been submitted?",
                     data => data.LandTransactionProposalSubmitted,
                     2,
                     data => data.LandTransactionProposalRequired == true),
                  new ApplicationDataField<SignificantChangeLandTransactionApplicationDataResponse>(
                     "Why has a land transaction proposal not been submitted?",
                     data => data.LandTransactionProposalNotSubmittedReason,
                     3,
                     data => data.LandTransactionProposalRequired == true && data.LandTransactionProposalSubmitted == false)
               ]),

         SignificantChangeApplicationTask.PlanningPermission =>
            BuildSection(
               project.PlanningPermissionApplicationData,
               data => data.ImportStatus,
               [
                  new ApplicationDataField<SignificantChangePlanningPermissionApplicationDataResponse>(
                     "Is planning permission required?",
                     data => data.PlanningPermissionRequired,
                     1),
                  new ApplicationDataField<SignificantChangePlanningPermissionApplicationDataResponse>(
                     "Has planning permission been obtained?",
                     data => data.PlanningPermissionObtained,
                     2,
                     data => data.PlanningPermissionRequired == true),
                  new ApplicationDataField<SignificantChangePlanningPermissionApplicationDataResponse>(
                     "Why has planning permission not been obtained?",
                     data => data.PlanningPermissionNotObtainedReason,
                     3,
                     data => data.PlanningPermissionRequired == true && data.PlanningPermissionObtained == false)
               ]),

         SignificantChangeApplicationTask.Funding =>
            BuildSection(
               project.FundingApplicationData,
               data => data.ImportStatus,
               [
                  new ApplicationDataField<SignificantChangeFundingApplicationDataResponse>(
                     "Is funding required?",
                     data => data.FundingRequired,
                     1),
                  new ApplicationDataField<SignificantChangeFundingApplicationDataResponse>(
                     "Has funding been secured?",
                     data => data.FundingSecured,
                     2,
                     data => data.FundingRequired == true),
                  new ApplicationDataField<SignificantChangeFundingApplicationDataResponse>(
                     "Funding arrangements",
                     data => data.FundingDetails,
                     3,
                     data => data.FundingRequired == true)
               ]),

         SignificantChangeApplicationTask.AdmissionsVariationRecommendation =>
            BuildSection(
               project.AdmissionsVariationApplicationData,
               data => data.ImportStatus,
               [
                  new ApplicationDataField<SignificantChangeAdmissionsVariationApplicationDataResponse>(
                     "Is an admissions variation required?",
                     data => data.RequestAdmissionsVariation,
                     1),
                  new ApplicationDataField<SignificantChangeAdmissionsVariationApplicationDataResponse>(
                     "Proposed admissions changes",
                     data => data.ProposedAdmissionsChanges,
                     2),
                  new ApplicationDataField<SignificantChangeAdmissionsVariationApplicationDataResponse>(
                     "Effective date of the change",
                     data => data.SignificantChangeDate,
                     3),
                  new ApplicationDataField<SignificantChangeAdmissionsVariationApplicationDataResponse>(
                     "Draft admissions arrangements (file IDs)",
                     data => data.DraftAdmissionsArrangementsFileIds,
                     4),
                  new ApplicationDataField<SignificantChangeAdmissionsVariationApplicationDataResponse>(
                     "New sixth form without an external PAN",
                     data => data.NewSixthFormWithoutExternalPan,
                     5)
               ]),

         _ => null
      };
   }

   private static SignificantChangeTaskApplicationInformationViewModel? BuildSection<TData>(
      TData? data,
      Func<TData, SignificantChangeApplicationImportGroupStatus> importStatusSelector,
      IReadOnlyList<ApplicationDataField<TData>> fields)
      where TData : class
   {
      if (data is null)
      {
         return null;
      }

      SignificantChangeApplicationImportGroupStatus importStatus = importStatusSelector(data);
      if (importStatus != SignificantChangeApplicationImportGroupStatus.Succeeded)
      {
         return new SignificantChangeTaskApplicationInformationViewModel(
            importStatus,
            []);
      }

      IReadOnlyList<SignificantChangeApplicationInformationFieldViewModel> renderedFields = fields
         .Where(field => field.When?.Invoke(data) ?? true)
         .OrderBy(field => field.Order)
         .Select(field => new SignificantChangeApplicationInformationFieldViewModel(
            field.Question,
            FormatApplicationDataValue(field.Property(data))))
         .ToList();

      return new SignificantChangeTaskApplicationInformationViewModel(importStatus, renderedFields);
   }

   private static string FormatApplicationDataValue(object? value) => value switch
   {
      null => "Not answered",
      string text => string.IsNullOrWhiteSpace(text)
         ? "Not answered"
         : KnownOptionText.TryGetValue(text, out string? knownText) ? knownText : text,
      bool flag => flag ? "Yes" : "No",
      DateOnly date => date.ToString("d MMMM yyyy", CultureInfo.GetCultureInfo("en-GB")),
      DateTimeOffset date => date.ToString("d MMMM yyyy", CultureInfo.GetCultureInfo("en-GB")),
      DateTime date => date.ToString("d MMMM yyyy", CultureInfo.GetCultureInfo("en-GB")),
      IEnumerable values => FormatApplicationDataCollection(values),
      _ => Convert.ToString(value, CultureInfo.GetCultureInfo("en-GB")) ?? "Not answered"
   };

   private static string FormatApplicationDataCollection(IEnumerable values)
   {
      List<string> formattedValues = [.. values.Cast<object?>()
         .Select(FormatApplicationDataCollectionItem)
         .Where(value => !string.IsNullOrWhiteSpace(value))
         .Select(value => value!)];

      return formattedValues.Count == 0 ? "Not answered" : string.Join(", ", formattedValues);
   }

   private static string? FormatApplicationDataCollectionItem(object? value) => value switch
   {
      null => null,
      string text => string.IsNullOrWhiteSpace(text)
         ? null
         : KnownOptionText.TryGetValue(text, out string? knownText) ? knownText : text,
      bool flag => flag ? "Yes" : "No",
      DateOnly date => date.ToString("d MMMM yyyy", CultureInfo.GetCultureInfo("en-GB")),
      DateTimeOffset date => date.ToString("d MMMM yyyy", CultureInfo.GetCultureInfo("en-GB")),
      DateTime date => date.ToString("d MMMM yyyy", CultureInfo.GetCultureInfo("en-GB")),
      _ => Convert.ToString(value, CultureInfo.GetCultureInfo("en-GB"))
   };
}

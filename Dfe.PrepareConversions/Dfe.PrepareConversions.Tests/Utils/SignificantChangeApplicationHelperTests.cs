using Dfe.PrepareConversions.Data.Models.SignificantChange;
using Dfe.PrepareConversions.Utils;
using Dfe.PrepareConversions.ViewModels;
using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace Dfe.PrepareConversions.Tests.Utils;

public class SignificantChangeApplicationHelperTests
{
   [Theory]
   [MemberData(nameof(ExpectedTaskFieldLabels))]
   public void BuildFields_Returns_exact_mapped_labels_in_order(
      SignificantChangeApplicationTask task,
      string[] expectedLabels)
   {
      SignificantChangeApplicationInformationViewModel model =
         BuildApplicationInformation(SignificantChangeApplicationImportStatus.Succeeded);

      IReadOnlyList<SignificantChangeApplicationInformationFieldViewModel> fields =
         SignificantChangeApplicationHelper.BuildFields(model, task);

      fields.Select(field => field.Label).Should().Equal(expectedLabels);
      fields.Should().OnlyContain(field => !string.IsNullOrWhiteSpace(field.Value));
   }

   [Theory]
   [InlineData(20)]
   [InlineData(21)]
   [InlineData(22)]
   [InlineData(24)]
   [InlineData(999)]
   public void BuildFields_Returns_empty_for_unsupported_or_unmapped_task_keys(int taskKey)
   {
      SignificantChangeApplicationInformationViewModel model =
         BuildApplicationInformation(SignificantChangeApplicationImportStatus.Succeeded);

      IReadOnlyList<SignificantChangeApplicationInformationFieldViewModel> fields =
         SignificantChangeApplicationHelper.BuildFields(model, (SignificantChangeApplicationTask)taskKey);

      fields.Should().BeEmpty();
   }

   [Fact]
   public void BuildFields_Excludes_ofsted_data_from_academy_performance_concerns()
   {
      SignificantChangeApplicationInformationViewModel model =
         BuildApplicationInformation(SignificantChangeApplicationImportStatus.Succeeded);

      IReadOnlyList<SignificantChangeApplicationInformationFieldViewModel> fields =
         SignificantChangeApplicationHelper.BuildFields(model, SignificantChangeApplicationTask.AcademyPerformanceConcerns);

      fields.Select(field => field.Label).Should().NotContain("Has the academy had an inspection in the last 2 months?");
      fields.Select(field => field.Label).Should().NotContain("Ofsted outcome, if known");
   }

   [Fact]
   public void BuildFields_Reuses_shared_properties_across_multiple_tasks()
   {
      SignificantChangeApplicationInformationViewModel model =
         BuildApplicationInformation(SignificantChangeApplicationImportStatus.Succeeded) with
         {
            ProposedAdmissionsChanges = "Shared proposed admissions change"
         };

      SignificantChangeApplicationInformationFieldViewModel stakeholderField =
         SignificantChangeApplicationHelper.BuildFields(model, SignificantChangeApplicationTask.OtherStakeholderEngagement)
            .Single(field => field.Label == "Proposed admissions changes");

      SignificantChangeApplicationInformationFieldViewModel admissionsField =
         SignificantChangeApplicationHelper.BuildFields(model, SignificantChangeApplicationTask.AdmissionsVariationDetails)
            .Single(field => field.Label == "Proposed admissions changes");

      SignificantChangeApplicationInformationFieldViewModel recommendationField =
         SignificantChangeApplicationHelper.BuildFields(model, SignificantChangeApplicationTask.AdmissionsVariationRecommendation)
            .Single(field => field.Label == "Proposed admissions changes");

      stakeholderField.Value.Should().Be("Shared proposed admissions change");
      admissionsField.Value.Should().Be("Shared proposed admissions change");
      recommendationField.Value.Should().Be("Shared proposed admissions change");
   }

   [Theory]
   [InlineData(SignificantChangeApplicationImportStatus.NotAttempted)]
   [InlineData(SignificantChangeApplicationImportStatus.Failed)]
   public void BuildFields_Returns_mapped_fields_regardless_of_import_status(SignificantChangeApplicationImportStatus importStatus)
   {
      SignificantChangeApplicationInformationViewModel model = BuildApplicationInformation(importStatus);

      IReadOnlyList<SignificantChangeApplicationInformationFieldViewModel> fields =
         SignificantChangeApplicationHelper.BuildFields(model, SignificantChangeApplicationTask.Funding);

      fields.Select(field => field.Label).Should().Equal(
         "Is funding required?",
         "Has funding been secured?",
         "Funding arrangements");
   }

   [Fact]
   public void BuildFields_Excludes_null_empty_and_whitespace_values()
   {
      SignificantChangeApplicationInformationViewModel model =
         BuildApplicationInformation(SignificantChangeApplicationImportStatus.Succeeded) with
         {
            ProposedAdmissionsChanges = "   ",
            DraftAdmissionsArrangementsFileIds = [],
            NewSixthFormWithoutExternalPan = null
         };

      IReadOnlyList<SignificantChangeApplicationInformationFieldViewModel> fields =
         SignificantChangeApplicationHelper.BuildFields(model, SignificantChangeApplicationTask.AdmissionsVariationDetails);

      fields.Select(field => field.Label).Should().Equal("Is an admissions variation required?");
   }

   [Fact]
   public void BuildFields_Formats_boolean_values_as_yes_or_no()
   {
      SignificantChangeApplicationInformationViewModel model =
         BuildApplicationInformation(SignificantChangeApplicationImportStatus.Succeeded) with
         {
            FundingRequired = true,
            FundingSecured = false
         };

      IReadOnlyList<SignificantChangeApplicationInformationFieldViewModel> fields =
         SignificantChangeApplicationHelper.BuildFields(model, SignificantChangeApplicationTask.Funding);

      fields.Should().ContainEquivalentOf(new SignificantChangeApplicationInformationFieldViewModel("Is funding required?", "Yes"));
      fields.Should().ContainEquivalentOf(new SignificantChangeApplicationInformationFieldViewModel("Has funding been secured?", "No"));
   }

   [Fact]
   public void BuildFields_Formats_dates_using_prepare_conventions()
   {
      SignificantChangeApplicationInformationViewModel model =
         BuildApplicationInformation(SignificantChangeApplicationImportStatus.Succeeded) with
         {
            SignificantChangeDate = new DateOnly(2026, 12, 14),
            ConsultationStartDate = new DateOnly(2026, 1, 2)
         };

      IReadOnlyList<SignificantChangeApplicationInformationFieldViewModel> admissionsFields =
         SignificantChangeApplicationHelper.BuildFields(model, SignificantChangeApplicationTask.AdmissionsVariationRecommendation);
      IReadOnlyList<SignificantChangeApplicationInformationFieldViewModel> consultationFields =
         SignificantChangeApplicationHelper.BuildFields(model, SignificantChangeApplicationTask.Consultation);

      admissionsFields.Should().ContainEquivalentOf(
         new SignificantChangeApplicationInformationFieldViewModel("Effective date of the change", "14 December 2026"));
      consultationFields.Should().ContainEquivalentOf(
         new SignificantChangeApplicationInformationFieldViewModel("Consultation start date", "2 January 2026"));
   }

   [Fact]
   public void BuildFields_Formats_collections_and_ignores_empty_collections()
   {
      SignificantChangeApplicationInformationViewModel model =
         BuildApplicationInformation(SignificantChangeApplicationImportStatus.Succeeded) with
         {
            DraftAdmissionsArrangementsFileIds = ["FILE-1", "FILE-2"],
            ConsultationEvidenceFileIds = []
         };

      IReadOnlyList<SignificantChangeApplicationInformationFieldViewModel> admissionsFields =
         SignificantChangeApplicationHelper.BuildFields(model, SignificantChangeApplicationTask.AdmissionsVariationDetails);
      IReadOnlyList<SignificantChangeApplicationInformationFieldViewModel> consultationFields =
         SignificantChangeApplicationHelper.BuildFields(model, SignificantChangeApplicationTask.Consultation);

      admissionsFields.Should().ContainEquivalentOf(
         new SignificantChangeApplicationInformationFieldViewModel("Draft admissions arrangements (file IDs)", "FILE-1, FILE-2"));
      consultationFields.Select(field => field.Label).Should().NotContain("Consultation evidence (file IDs)");
   }

   [Fact]
   public void BuildFields_Preserves_unrecognised_string_values()
   {
      SignificantChangeApplicationInformationViewModel model =
         BuildApplicationInformation(SignificantChangeApplicationImportStatus.Succeeded) with
         {
            SpecialistBaseChangeType = "unexpected-new-value"
         };

      IReadOnlyList<SignificantChangeApplicationInformationFieldViewModel> fields =
         SignificantChangeApplicationHelper.BuildFields(model, SignificantChangeApplicationTask.SpecialistBaseConsiderations);

      fields.Should().ContainEquivalentOf(
         new SignificantChangeApplicationInformationFieldViewModel("Type of specialist base change", "unexpected-new-value"));
   }

   [Fact]
   public void BuildFields_Preserves_multiline_values()
   {
      SignificantChangeApplicationInformationViewModel model =
         BuildApplicationInformation(SignificantChangeApplicationImportStatus.Succeeded) with
         {
            ConsultationOutcomesSummary = "First line\r\nSecond line"
         };

      IReadOnlyList<SignificantChangeApplicationInformationFieldViewModel> fields =
         SignificantChangeApplicationHelper.BuildFields(model, SignificantChangeApplicationTask.Consultation);

      fields.Single(field => field.Label == "Consultation outcomes")
         .Value.Should().Be("First line\r\nSecond line");
   }

   [Fact]
   public void BuildModel_Uses_fallback_status_and_preserves_existing_property_mappings()
   {
      SignificantChangeApplicationInformationResponse response = new()
      {
         ApplicationImportStatus = SignificantChangeApplicationImportStatus.NotAttempted,
         ApplicationId = "APP-1",
         ApplicationReference = "APP-REF-1",
         SubmittedByUserId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
         SubmittedByEmail = "user@test.local",
         SubmittedByFullName = "Test User",
         SubmittedOn = new DateTimeOffset(2026, 1, 2, 0, 0, 0, TimeSpan.Zero),
         SignificantChangeDate = new DateOnly(2026, 12, 14),
         SignificantChangeAlreadyMade = false,
         RequestAdmissionsVariation = true,
         ProposedAdmissionsChanges = "Proposed admissions changes",
         DraftAdmissionsArrangementsFileIds = ["FILE-1"],
         NewSixthFormWithoutExternalPan = true,
         ThreeWeekConsultationCompleted = false,
         ConsultationStartDate = new DateOnly(2026, 1, 3),
         ConsultationEndDate = new DateOnly(2026, 1, 4),
         ConsultationOutcomesSummary = "Consultation outcomes",
         ConsultationEvidenceFileIds = ["CONS-1"],
         LocalAuthorityRaisedAnyObjections = false,
         LocalAuthorityObjections = "No objections",
         NoLocalAuthorityObjectionsEvidenceFileIds = ["LA-1"],
         ReligiousBodyConsentRequired = true,
         ReligiousBodyConsentSecured = false,
         ReligiousBodyConsentSecuredEvidenceFileIds = ["REL-1"],
         ReligiousBodyConsentNotSecuredReason = "Reason",
         RemovingSixthForm = "Removing sixth form details",
         SpecialistBaseParentalEngagement = "Parental engagement details",
         InspectionInLastTwoMonths = true,
         OfstedOutcomeIfKnown = "Good",
         ChangeImpactSenProvision = true,
         SenProvision = "SEN provision details",
         SignificantChangeDescriptionAndRationale = "Rationale details",
         SpecialistBaseCurriculumOffer = "Curriculum details",
         SpecialistBasePupilOutcomesAndProgress = "Outcomes details",
         LocalAreaSendPlanIntegration = "SEND plan details",
         SatelliteSiteChangeType = "Change type",
         SatelliteSiteUse = "Use details",
         SatelliteSiteAdmissionChangesReason = "Admissions reason",
         SatelliteSitePupilMovementReason = "Movement reason",
         SatelliteSiteFacilitiesUse = "Facilities use",
         SatelliteSiteAccessibilityReason = "Accessibility reason",
         SatelliteSiteCapacityReason = "Capacity reason",
         SatelliteSiteCurriculumSuitabilityReason = "Curriculum reason",
         GovernanceAndLeadership = "Governance details",
         SatelliteSiteUsedForSpecialSchoolProvision = false,
         SatelliteSiteProvisionManagement = "Provision management",
         SatelliteSiteSafeguardingResponsibility = "Safeguarding details",
         SatelliteSiteMainstreamSupportReason = "Mainstream support",
         SatelliteSiteAccommodationAgreementReason = "Accommodation details",
         SatelliteSiteParentAndPupilViews = "Parent and pupil views",
         SpecialistBaseChangeType = "Specialist base change",
         LocalAuthorityPlacements = "Local authority placements",
         IntegrationWithSchoolCommunity = "Community integration",
         LargeSpecialistBaseJustification = "Justification details",
         EligibleForInterventionMeasures = true,
         EligibleForInterventionMeasuresReason = "Eligibility reason",
         ContinueMeetIndependentSchoolStandards = false,
         NotMeetIndependentSchoolStandardsReason = "Standards reason",
         ContinueComplyWithFireSafetyOrder = true,
         NotComplyWithFireSafetyOrderReason = "Fire safety reason",
         SenMainstreamPupilPlaceChangeType = "Change type",
         PublicSectorEqualityDutyStatement = "PSED statement",
         PsedImpactMitigation = "Mitigation",
         PupilEquityConsiderations = "Equity considerations",
         LandTransactionProposalRequired = true,
         LandTransactionProposalSubmitted = false,
         LandTransactionProposalNotSubmittedReason = "Not submitted reason",
         PlanningPermissionRequired = true,
         PlanningPermissionObtained = false,
         PlanningPermissionNotObtainedReason = "Planning reason",
         FundingRequired = true,
         FundingSecured = false,
         FundingDetails = "Funding details"
      };

      SignificantChangeApplicationInformationViewModel viewModel =
         SignificantChangeApplicationHelper.BuildModel(
            response,
            SignificantChangeApplicationImportStatus.Failed);

      viewModel.ApplicationImportStatus.Should().Be(SignificantChangeApplicationImportStatus.Failed);
      viewModel.Should().BeEquivalentTo(response, options => options
         .ExcludingMissingMembers()
         .Excluding(viewModel => viewModel.ApplicationImportStatus));
   }

   [Theory]
   [InlineData(SignificantChangeApplicationImportStatus.NotAttempted)]
   [InlineData(SignificantChangeApplicationImportStatus.Failed)]
   public void BuildModel_Uses_fallback_status_when_response_is_null(
      SignificantChangeApplicationImportStatus fallbackStatus)
   {
      SignificantChangeApplicationInformationViewModel viewModel =
         SignificantChangeApplicationHelper.BuildModel(null, fallbackStatus);

      viewModel.ApplicationImportStatus.Should().Be(fallbackStatus);
      viewModel.ApplicationId.Should().BeNull();
      viewModel.FundingDetails.Should().BeNull();
   }

   [Fact]
   public void BuildTaskApplicationInformation_Uses_group_status_and_orders_fields()
   {
      SignificantChangeProjectViewBaseModel project = BuildProjectViewModel();
      project.FundingApplicationData = new SignificantChangeFundingApplicationDataResponse
      {
         ImportStatus = SignificantChangeApplicationImportGroupStatus.Succeeded,
         FundingRequired = true,
         FundingSecured = false,
         FundingDetails = "Funding confirmed by trust board"
      };

      SignificantChangeTaskApplicationInformationViewModel? result =
         SignificantChangeApplicationHelper.BuildTaskApplicationInformation(project, SignificantChangeApplicationTask.Funding);

      result.Should().NotBeNull();
      result!.ImportStatus.Should().Be(SignificantChangeApplicationImportGroupStatus.Succeeded);
      result.Fields.Select(field => field.Label).Should().Equal(
         "Is funding required?",
         "Has funding been secured?",
         "Funding arrangements");
      result.Fields.Select(field => field.Value).Should().Equal("Yes", "No", "Funding confirmed by trust board");
   }

   [Fact]
   public void BuildTaskApplicationInformation_Hides_conditionally_irrelevant_fields()
   {
      SignificantChangeProjectViewBaseModel project = BuildProjectViewModel();
      project.FundingApplicationData = new SignificantChangeFundingApplicationDataResponse
      {
         ImportStatus = SignificantChangeApplicationImportGroupStatus.Succeeded,
         FundingRequired = false,
         FundingSecured = null,
         FundingDetails = null
      };

      SignificantChangeTaskApplicationInformationViewModel? result =
         SignificantChangeApplicationHelper.BuildTaskApplicationInformation(project, SignificantChangeApplicationTask.Funding);

      result.Should().NotBeNull();
      result!.Fields.Should().HaveCount(1);
      result.Fields[0].Label.Should().Be("Is funding required?");
      result.Fields[0].Value.Should().Be("No");
   }

   [Theory]
   [InlineData(SignificantChangeApplicationImportGroupStatus.Failed)]
   [InlineData(SignificantChangeApplicationImportGroupStatus.NotAttempted)]
   [InlineData(SignificantChangeApplicationImportGroupStatus.NotApplicable)]
   public void BuildTaskApplicationInformation_Returns_status_without_fields_when_group_not_succeeded(
      SignificantChangeApplicationImportGroupStatus status)
   {
      SignificantChangeProjectViewBaseModel project = BuildProjectViewModel();
      project.FundingApplicationData = new SignificantChangeFundingApplicationDataResponse
      {
         ImportStatus = status
      };

      SignificantChangeTaskApplicationInformationViewModel? result =
         SignificantChangeApplicationHelper.BuildTaskApplicationInformation(project, SignificantChangeApplicationTask.Funding);

      result.Should().NotBeNull();
      result!.ImportStatus.Should().Be(status);
      result.Fields.Should().BeEmpty();
   }

   [Fact]
   public void BuildTaskApplicationInformation_Returns_null_for_task_without_application_data_mapping()
   {
      SignificantChangeProjectViewBaseModel project = BuildProjectViewModel();

      SignificantChangeTaskApplicationInformationViewModel? result =
         SignificantChangeApplicationHelper.BuildTaskApplicationInformation(project, (SignificantChangeApplicationTask)999);

      result.Should().BeNull();
   }

   private static SignificantChangeApplicationInformationViewModel BuildApplicationInformation(
      SignificantChangeApplicationImportStatus importStatus)
   {
      return new SignificantChangeApplicationInformationViewModel(importStatus)
      {
         SignificantChangeDate = new DateOnly(2026, 1, 2),
         SignificantChangeAlreadyMade = false,
         RequestAdmissionsVariation = true,
         ProposedAdmissionsChanges = "Proposed admissions changes",
         DraftAdmissionsArrangementsFileIds = ["FILE-1", "FILE-2"],
         NewSixthFormWithoutExternalPan = false,
         ThreeWeekConsultationCompleted = true,
         ConsultationStartDate = new DateOnly(2026, 1, 3),
         ConsultationEndDate = new DateOnly(2026, 1, 4),
         ConsultationOutcomesSummary = "Consultation outcomes",
         ConsultationEvidenceFileIds = ["CONS-1"],
         LocalAuthorityRaisedAnyObjections = false,
         LocalAuthorityObjections = "No objections",
         NoLocalAuthorityObjectionsEvidenceFileIds = ["LA-1"],
         ReligiousBodyConsentRequired = true,
         ReligiousBodyConsentSecured = false,
         ReligiousBodyConsentSecuredEvidenceFileIds = ["REL-1"],
         ReligiousBodyConsentNotSecuredReason = "Reason not secured",
         RemovingSixthForm = "Removing sixth form details",
         SpecialistBaseParentalEngagement = "Parental engagement details",
         InspectionInLastTwoMonths = true,
         OfstedOutcomeIfKnown = "Good",
         ChangeImpactSenProvision = true,
         SenProvision = "SEN provision details",
         SignificantChangeDescriptionAndRationale = "Rationale details",
         SpecialistBaseCurriculumOffer = "Curriculum offer details",
         SpecialistBasePupilOutcomesAndProgress = "Pupil outcomes details",
         LocalAreaSendPlanIntegration = "SEND plan integration details",
         SatelliteSiteChangeType = "Satellite change type",
         SatelliteSiteUse = "Satellite site use details",
         SatelliteSiteAdmissionChangesReason = "Admissions change reason",
         SatelliteSitePupilMovementReason = "Pupil movement reason",
         SatelliteSiteFacilitiesUse = "Facilities use details",
         SatelliteSiteAccessibilityReason = "Accessibility details",
         SatelliteSiteCapacityReason = "Capacity details",
         SatelliteSiteCurriculumSuitabilityReason = "Curriculum suitability details",
         GovernanceAndLeadership = "Governance details",
         SatelliteSiteUsedForSpecialSchoolProvision = false,
         SatelliteSiteProvisionManagement = "Provision management details",
         SatelliteSiteSafeguardingResponsibility = "Safeguarding details",
         SatelliteSiteMainstreamSupportReason = "Mainstream support details",
         SatelliteSiteAccommodationAgreementReason = "Accommodation agreement details",
         SatelliteSiteParentAndPupilViews = "Parent and pupil views details",
         SpecialistBaseChangeType = "Specialist base change type",
         LocalAuthorityPlacements = "Local authority placements details",
         IntegrationWithSchoolCommunity = "Integration details",
         LargeSpecialistBaseJustification = "Large base justification details",
         EligibleForInterventionMeasures = true,
         EligibleForInterventionMeasuresReason = "Eligibility reason",
         ContinueMeetIndependentSchoolStandards = true,
         NotMeetIndependentSchoolStandardsReason = "Not meeting standards reason",
         ContinueComplyWithFireSafetyOrder = false,
         NotComplyWithFireSafetyOrderReason = "Not complying with fire safety reason",
         SenMainstreamPupilPlaceChangeType = "SEN mainstream place change type",
         PublicSectorEqualityDutyStatement = "PSED statement details",
         PsedImpactMitigation = "PSED mitigation details",
         PupilEquityConsiderations = "Pupil equity details",
         LandTransactionProposalRequired = true,
         LandTransactionProposalSubmitted = false,
         LandTransactionProposalNotSubmittedReason = "Land transaction reason",
         PlanningPermissionRequired = true,
         PlanningPermissionObtained = false,
         PlanningPermissionNotObtainedReason = "Planning permission reason",
         FundingRequired = true,
         FundingSecured = false,
         FundingDetails = "Funding details"
      };
   }

   public static IEnumerable<object[]> ExpectedTaskFieldLabels()
   {
      yield return TaskLabels(SignificantChangeApplicationTask.DecisionAndImplementationDates,
         "Effective date of the change",
         "Has the change already been made?");

      yield return TaskLabels(SignificantChangeApplicationTask.AdmissionsVariationDetails,
         "Is an admissions variation required?",
         "Proposed admissions changes",
         "Draft admissions arrangements (file IDs)",
         "New sixth form without an external PAN");

      yield return TaskLabels(SignificantChangeApplicationTask.Consultation,
         "Has a 3-week consultation been completed?",
         "Consultation start date",
         "Consultation end date",
         "Consultation outcomes",
         "Consultation evidence (file IDs)");

      yield return TaskLabels(SignificantChangeApplicationTask.LocalAuthorityObjections,
         "Has a local authority raised any objections?",
         "Local authority objections",
         "Evidence of no local authority objections (file IDs)");

      yield return TaskLabels(SignificantChangeApplicationTask.ReligiousBodies,
         "Is consent from a religious body required?",
         "Has religious body consent been secured?",
         "Evidence of religious body consent (file IDs)",
         "Why has consent not been secured?");

      yield return TaskLabels(SignificantChangeApplicationTask.OtherStakeholderEngagement,
         "Consultation outcomes",
         "Proposed admissions changes",
         "Plans for removing a sixth form",
         "Specialist base parental engagement");

      yield return TaskLabels(SignificantChangeApplicationTask.Ofsted,
         "Has the academy had an inspection in the last 2 months?",
         "Ofsted outcome, if known");

      yield return TaskLabels(SignificantChangeApplicationTask.ImpactOnSenProvision,
         "Will the change impact SEN provision?",
         "SEN provision",
         "Description and rationale for the significant change",
         "Change to SEN pupil places in mainstream provision",
         "Specialist base curriculum offer",
         "Specialist base pupil outcomes and progress");

      yield return TaskLabels(SignificantChangeApplicationTask.LocalSenPlans,
         "Integration with the Local Area SEND plan",
         "SEN provision");

      yield return TaskLabels(SignificantChangeApplicationTask.SatelliteSiteArrangement,
         "Type of satellite site change",
         "Description and rationale for the significant change",
         "Use of the satellite site",
         "Reasons for admissions changes",
         "Reasons for pupil movement",
         "Use of facilities",
         "Accessibility",
         "Capacity",
         "Curriculum suitability",
         "Governance and leadership");

      yield return TaskLabels(SignificantChangeApplicationTask.SpecialSchoolSatelliteSiteConsiderations,
         "Type of satellite site change",
         "Description and rationale for the significant change",
         "Use of the satellite site",
         "Reasons for admissions changes",
         "Reasons for pupil movement",
         "Use of facilities",
         "Accessibility",
         "Capacity",
         "Curriculum suitability",
         "Governance and leadership",
         "SEN provision");

      yield return TaskLabels(SignificantChangeApplicationTask.MainstreamSchoolSatelliteConsiderations,
         "Will the satellite site be used for special school provision?",
         "Management of satellite site provision",
         "Safeguarding responsibilities",
         "Mainstream school support",
         "Accommodation arrangements",
         "Views of parents and pupils",
         "Use of facilities",
         "SEN provision",
         "Use of the satellite site",
         "Reasons for admissions changes",
         "Reasons for pupil movement",
         "Curriculum suitability");

      yield return TaskLabels(SignificantChangeApplicationTask.TrustExperienceAndGovernance,
         "Governance and leadership",
         "Description and rationale for the significant change");

      yield return TaskLabels(SignificantChangeApplicationTask.SpecialistBaseConsiderations,
         "Type of specialist base change",
         "Description and rationale for the significant change",
         "SEN provision",
         "Governance and leadership",
         "Local authority placements",
         "Specialist base curriculum offer",
         "Specialist base parental engagement",
         "Specialist base pupil outcomes and progress",
         "Integration with the school community",
         "Justification for a specialist base of 50 or more pupils",
         "Integration with the Local Area SEND plan");

      yield return TaskLabels(SignificantChangeApplicationTask.AcademyPerformanceConcerns,
         "Is the academy eligible for intervention measures?",
         "Reasons for eligibility for intervention measures",
         "Will the academy continue to meet independent school standards?",
         "Why independent school standards will not be met",
         "Will the academy continue to comply with the Fire Safety Order?",
         "Why the Fire Safety Order will not be complied with",
         "Change to SEN pupil places in mainstream provision",
         "SEN provision");

      yield return TaskLabels(SignificantChangeApplicationTask.PublicSectorEqualityDuty,
         "Public Sector Equality Duty statement",
         "Proposed impact mitigation",
         "Pupil equity considerations");

      yield return TaskLabels(SignificantChangeApplicationTask.LandTransactionApplication,
         "Is a land transaction proposal required?",
         "Has a land transaction proposal been submitted?",
         "Why has a land transaction proposal not been submitted?");

      yield return TaskLabels(SignificantChangeApplicationTask.PlanningPermission,
         "Is planning permission required?",
         "Has planning permission been obtained?",
         "Why has planning permission not been obtained?");

      yield return TaskLabels(SignificantChangeApplicationTask.Funding,
         "Is funding required?",
         "Has funding been secured?",
         "Funding arrangements");

      yield return TaskLabels(SignificantChangeApplicationTask.AdmissionsVariationRecommendation,
         "Is an admissions variation required?",
         "Proposed admissions changes",
         "Effective date of the change",
         "Draft admissions arrangements (file IDs)",
         "New sixth form without an external PAN");
   }

   private static object[] TaskLabels(SignificantChangeApplicationTask task, params string[] labels)
      => [task, labels];

   private static SignificantChangeProjectViewBaseModel BuildProjectViewModel()
   {
      return new SignificantChangeProjectViewBaseModel
      {
         Id = 1,
         Urn = 123456,
         SchoolName = "Test school",
         Tier = 1,
         TrustName = "Test trust",
         TrustUkprn = "12345678",
         TypeOfSignificantChange = "Route A",
         Status = "Pre decision",
         StatusColour = "grey"
      };
   }
}

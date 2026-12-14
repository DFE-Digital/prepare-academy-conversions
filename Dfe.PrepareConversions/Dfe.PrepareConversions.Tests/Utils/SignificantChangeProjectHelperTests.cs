using Dfe.PrepareConversions.Data.Models.SignificantChange;
using Dfe.PrepareConversions.Utils;
using FluentAssertions;
using System;
using Xunit;

using RecommendationOptions = Dfe.PrepareConversions.Data.Models.SignificantChange.SignificantChangeRecommendation;
namespace Dfe.PrepareConversions.Tests.Utils;

public class SignificantChangeProjectHelperTests
{
   [Fact]
   public void Build_Maps_application_information_using_project_import_status()
   {
      SignificantChangeProjectResponse response = BuildSignificantChangeProjectResponse();
      response.ApplicationImportStatus = SignificantChangeApplicationImportStatus.Failed;
      response.ApplicationInformation = new SignificantChangeApplicationInformationResponse
      {
         ApplicationImportStatus = SignificantChangeApplicationImportStatus.NotAttempted,
         ApplicationId = "APP-1"
      };

      var viewModel = SignificantChangeProjectHelper.Build(response);

      viewModel.ApplicationInformation.ApplicationImportStatus.Should().Be(SignificantChangeApplicationImportStatus.Failed);
      viewModel.ApplicationInformation.ApplicationId.Should().Be("APP-1");
   }

   [Fact]
   public void Build_Maps_nested_other_stakeholder_engagement_values()
   {
      SignificantChangeProjectResponse response = BuildSignificantChangeProjectResponse();
      response.OtherStakeholderEngagement = new SignificantChangeOtherStakeholderEngagementResponse
      {
         Status = SignificantChangeTaskStatus.InProgress,
         TrustConsultedStakeholders = false,
         TrustConsultedStakeholdersNotConsultedReason = "Consultation planned",
         WereThereAnyObjectionsRaised = true,
         StakeholderObjectionsDetails = "Objection details",
         RelevantStakeholdersNotifiedOfAdmissionsChanges = YesNoNotApplicableAnswer.No,
         RelevantStakeholdersNotifiedOfAdmissionsChangesReason = "Notification details",
         SupportingEvidence = "https://example.test/evidence"
      };

      var viewModel = SignificantChangeProjectHelper.Build(response);

      Assert.False(viewModel.OtherStakeholderEngagementTrustConsultedStakeholders);
      Assert.Equal("Consultation planned", viewModel.OtherStakeholderEngagementTrustConsultedStakeholdersNotConsultedReason);
      Assert.True(viewModel.WereThereAnyObjectionsRaised);
      Assert.Equal("Objection details", viewModel.StakeholderObjectionsDetails);
      Assert.Equal(YesNoNotApplicableAnswer.No, viewModel.RelevantStakeholdersNotifiedOfAdmissionsChanges);
      Assert.Equal("Notification details", viewModel.RelevantStakeholdersNotifiedOfAdmissionsChangesReason);
      Assert.Equal("https://example.test/evidence", viewModel.OtherStakeholderEngagementSupportingEvidence);
      Assert.Equal(SignificantChangeTaskStatus.InProgress, viewModel.OtherStakeholderEngagementStatus);
   }

   [Fact]
   public void Build_Maps_nested_religious_body_consultation_values()
   {
      SignificantChangeProjectResponse response = BuildSignificantChangeProjectResponse();
      response.ReligiousBodyConsultation = new SignificantChangeReligiousBodyConsultationResponse
      {
         TrustConsultedReligiousBody = YesNoNotApplicableAnswer.No,
         TrustConsultedReligiousBodyNotConsultedReason = "Further action needed",
         Status = SignificantChangeTaskStatus.Completed
      };

      var viewModel = SignificantChangeProjectHelper.Build(response);

      Assert.Equal(YesNoNotApplicableAnswer.No, viewModel.ReligiousBodyConsultedAnswer);
      Assert.Equal("Further action needed", viewModel.ReligiousBodyConsultedReason);
      Assert.Equal(SignificantChangeTaskStatus.Completed, viewModel.ReligiousBodyConsultationStatus);
   }

   [Fact]
   public void Build_Maps_project_dates_values_when_dates_are_set()
   {
      var proposedDecisionDate = new DateTime(2024, 12, 15, 0, 0, 0, DateTimeKind.Utc);
      var proposedChangeDate = new DateTime(2025, 01, 20, 0, 0, 0, DateTimeKind.Utc);

      SignificantChangeProjectResponse response = BuildSignificantChangeProjectResponse();
      response.ProjectDates = new SignificantChangeProjectDatesResponse
      {
         ProposedDecisionDate = proposedDecisionDate,
         ProposedChangeDate = proposedChangeDate,
         Status = SignificantChangeTaskStatus.Completed
      };

      var viewModel = SignificantChangeProjectHelper.Build(response);

      Assert.Equal(proposedDecisionDate, viewModel.ProposedDecisionDate);
      Assert.Equal(proposedChangeDate, viewModel.ProposedChangeDate);
      Assert.Equal(SignificantChangeTaskStatus.Completed, viewModel.ProjectDatesStatus);
   }

   [Fact]
   public void Build_Maps_project_dates_to_not_started_when_null()
   {
      SignificantChangeProjectResponse response = BuildSignificantChangeProjectResponse();
      response.ProjectDates = null;

      var viewModel = SignificantChangeProjectHelper.Build(response);

      Assert.Null(viewModel.ProposedDecisionDate);
      Assert.Null(viewModel.ProposedChangeDate);
      Assert.Equal(SignificantChangeTaskStatus.NotStarted, viewModel.ProjectDatesStatus);
   }

   [Fact]
   public void Build_Maps_nested_equalities_impact_assessment_values()
   {
      SignificantChangeProjectResponse response = BuildSignificantChangeProjectResponse();
      response.EqualitiesImpactAssessment = new SignificantChangeEqualitiesImpactAssessmentResponse
         {
            EqualitiesImpactAssessmentCompleted = true,
            EqualitiesImpactAssessmentNoReason = "No impact identified",
            EqualitiesImpactIdentified = EqualitiesImpact.Likely,
            EqualitiesLikelyDetails = "Need more info",
            EqualitiesSomeImpactDetails = "Some impact notes",
            Status = SignificantChangeTaskStatus.Completed,
            EqualitiesImpactSupportingEvidence = "sharepoint.edu.gov.uk/evidence"
         };

      var viewModel = SignificantChangeProjectHelper.Build(response);

      Assert.True(viewModel.EqualitiesImpactAssessmentCompleted);
      Assert.Equal("No impact identified", viewModel.EqualitiesImpactAssessmentNoReason);
      Assert.Equal(EqualitiesImpact.Likely, viewModel.EqualitiesImpactIdentified);
      Assert.Equal("Need more info", viewModel.EqualitiesLikelyDetails);
      Assert.Equal("Some impact notes", viewModel.EqualitiesSomeImpactDetails);
      Assert.Equal(SignificantChangeTaskStatus.Completed, viewModel.EqualitiesImpactAssessmentStatus);
      Assert.Equal("sharepoint.edu.gov.uk/evidence", viewModel.EqualitiesImpactSupportingEvidence);
   }

   [Fact]
   public void Build_Maps_nested_planning_permission_values()
   {
      SignificantChangeProjectResponse response = BuildSignificantChangeProjectResponse();
      response.PlanningPermission = new SignificantChangePlanningPermissionResponse
      {
         PlanningPermissionAnswer = PlanningPermissionAnswer.No,
         AdditionalInformation = "Planning permission is still pending",
         SupportingEvidence = "Planning reference 12345",
         Status = SignificantChangeTaskStatus.InProgress
      };

      var viewModel = SignificantChangeProjectHelper.Build(response);

      Assert.Equal(PlanningPermissionAnswer.No, viewModel.PlanningPermissionAnswer);
      Assert.Equal("Planning permission is still pending", viewModel.PlanningPermissionAdditionalInformation);
      Assert.Equal("Planning reference 12345", viewModel.PlanningPermissionSupportingEvidence);
      Assert.Equal(SignificantChangeTaskStatus.InProgress, viewModel.PlanningPermissionTaskStatus);
   }

   [Fact]
   public void Build_Maps_nested_hqtf_consideration_values()
   {
         SignificantChangeProjectResponse response = BuildSignificantChangeProjectResponse();
         response.HQTFConsideration = new SignificantChangeHqtfConsiderationResponse
         {
            HqtfConsiderationAnswer = HqtfConsiderationAnswer.Yes,
            AdditionalInformation = "Workforce capacity risk identified",
            SupportingEvidence = "Trust board minutes",
            Status = SignificantChangeTaskStatus.Completed
         };

      var viewModel = SignificantChangeProjectHelper.Build(response);

      Assert.Equal(HqtfConsiderationAnswer.Yes, viewModel.HQTFConsiderationAnswer);
      Assert.Equal("Workforce capacity risk identified", viewModel.HQTFConsiderationAdditionalInformation);
      Assert.Equal("Trust board minutes", viewModel.HQTFConsiderationSupportingEvidence);
      Assert.Equal(SignificantChangeTaskStatus.Completed, viewModel.HQTFConsiderationStatus);
   }

   [Fact]
   public void Build_Maps_nested_consultation_duration_values()
   {
      SignificantChangeProjectResponse response = BuildSignificantChangeProjectResponse();
      response.ConsultationDuration = new SignificantChangeConsultationDurationResponse
      {
         ConsultationLastedMinimumThreeWeeks = ConsultationDurationAnswer.No,
         ConsultationDurationNotMetReason = "Consultation ran for two weeks only",
         Status = SignificantChangeTaskStatus.Completed
      };

      var viewModel = SignificantChangeProjectHelper.Build(response);

      Assert.Equal(ConsultationDurationAnswer.No, viewModel.ConsultationLastedMinimumThreeWeeks);
      Assert.Equal("Consultation ran for two weeks only", viewModel.ConsultationDurationNotMetReason);
      Assert.Equal(SignificantChangeTaskStatus.Completed, viewModel.ConsultationDurationStatus);
   }

   [Fact]
   public void Build_Defaults_consultation_duration_when_section_is_missing()
   {
      SignificantChangeProjectResponse response = BuildSignificantChangeProjectResponse();
      response.ConsultationDuration = null;

      var viewModel = SignificantChangeProjectHelper.Build(response);

      Assert.Null(viewModel.ConsultationLastedMinimumThreeWeeks);
      Assert.Equal(string.Empty, viewModel.ConsultationDurationNotMetReason);
      Assert.Equal(SignificantChangeTaskStatus.NotStarted, viewModel.ConsultationDurationStatus);
   }

   [Fact]
   public void Build_Maps_nested_land_transaction_values()
   {
      SignificantChangeProjectResponse response = BuildSignificantChangeProjectResponse();
      response.LandTransaction = new SignificantChangeLandTransactionResponse
      {
         LandTransactionConsent = YesNoNotApplicableAnswer.Yes,
         LandTransactionConsentAdditionalInfo = "Consent additional info",
         LandTransactionApplication = YesNoNotApplicableAnswer.No,
         LandTransactionApplicationAdditionalInfo = "Application additional info",
         LandTransactionSupportingEvidence = "Supporting evidence link",
         Status = SignificantChangeTaskStatus.Completed
      };

      var viewModel = SignificantChangeProjectHelper.Build(response);

      Assert.Equal(YesNoNotApplicableAnswer.No, viewModel.LandTransactionApplication);
      Assert.Equal("Application additional info", viewModel.LandTransactionApplicationAdditionalInfo);
      Assert.Equal(YesNoNotApplicableAnswer.Yes, viewModel.LandTransactionConsent);
      Assert.Equal("Consent additional info", viewModel.LandTransactionConsentAdditionalInfo);
      Assert.Equal("Supporting evidence link", viewModel.LandTransactionSupportingEvidence);
      Assert.Equal(SignificantChangeTaskStatus.Completed, viewModel.LandTransactionTaskStatus);
   }

   [Fact]
   public void Build_Maps_nested_funding_values()
   {
      SignificantChangeProjectResponse response = BuildSignificantChangeProjectResponse();
      response.Funding = new SignificantChangeFundingResponse
      {
         FundingAnswer = FundingAnswer.No,
         AdditionalInformation = "Funding gap identified",
         SupportingEvidence = "Board minutes link",
         Status = SignificantChangeTaskStatus.Completed
      };

      var viewModel = SignificantChangeProjectHelper.Build(response);

      Assert.Equal(FundingAnswer.No, viewModel.FundingAnswer);
      Assert.Equal("Funding gap identified", viewModel.FundingAdditionalInformation);
      Assert.Equal("Board minutes link", viewModel.FundingSupportingEvidence);
      Assert.Equal(SignificantChangeTaskStatus.Completed, viewModel.FundingStatus);
   }

   [Fact]
   public void Build_Defaults_funding_when_section_is_missing()
   {
      SignificantChangeProjectResponse response = BuildSignificantChangeProjectResponse();
         response.Funding = null;

      var viewModel = SignificantChangeProjectHelper.Build(response);

      Assert.Null(viewModel.FundingAnswer);
      Assert.Equal(string.Empty, viewModel.FundingAdditionalInformation);
      Assert.Equal(string.Empty, viewModel.FundingSupportingEvidence);
      Assert.Equal(SignificantChangeTaskStatus.NotStarted, viewModel.FundingStatus);
   }

   [Fact]
   public void Build_Maps_nested_special_school_satellite_considerations_values()
   {
      SignificantChangeProjectResponse response = BuildSignificantChangeProjectResponse();
      response.SpecialSchoolSatelliteConsiderations = new SignificantChangeSpecialSchoolSatelliteConsiderationsResponse
      {
         Answer = YesNoNotApplicableAnswer.No,
         AdditionalInformation = "Requirements gap identified",
         SupportingEvidence = "Satellite site review",
         Status = SignificantChangeTaskStatus.InProgress
      };

      var viewModel = SignificantChangeProjectHelper.Build(response);

      Assert.Equal(YesNoNotApplicableAnswer.No, viewModel.SpecialSchoolSatelliteConsiderationsAnswer);
      Assert.Equal("Requirements gap identified", viewModel.SpecialSchoolSatelliteConsiderationsAdditionalInformation);
      Assert.Equal("Satellite site review", viewModel.SpecialSchoolSatelliteConsiderationsSupportingEvidenceLink);
      Assert.Equal(SignificantChangeTaskStatus.InProgress, viewModel.SpecialSchoolSatelliteConsiderationsStatus);
   }

   [Fact]
   public void Build_Defaults_special_school_satellite_considerations_when_section_is_missing()
   {
      SignificantChangeProjectResponse response = BuildSignificantChangeProjectResponse();
      response.SpecialSchoolSatelliteConsiderations = null;

      var viewModel = SignificantChangeProjectHelper.Build(response);

      Assert.Null(viewModel.SpecialSchoolSatelliteConsiderationsAnswer);
      Assert.Null(viewModel.SpecialSchoolSatelliteConsiderationsAdditionalInformation);
      Assert.Equal(string.Empty, viewModel.SpecialSchoolSatelliteConsiderationsSupportingEvidenceLink);
      Assert.Equal(SignificantChangeTaskStatus.NotStarted, viewModel.SpecialSchoolSatelliteConsiderationsStatus);
   }

   [Fact]
   public void Build_Maps_mainstream_satellite_considerations_and_defaults_missing_section()
   {
      var response = BuildSignificantChangeProjectResponse();
      response.MainstreamSchoolSatelliteConsiderations = new()
      {
         Answer = YesNoNotApplicableAnswer.No,
         AdditionalInformation = "Requirements gap",
         SupportingEvidence = "Evidence",
         Status = SignificantChangeTaskStatus.InProgress
      };

      var model = SignificantChangeProjectHelper.Build(response);

      Assert.Equal(YesNoNotApplicableAnswer.No, model.MainstreamSchoolSatelliteConsiderationsAnswer);
      Assert.Equal("Requirements gap", model.MainstreamSchoolSatelliteConsiderationsAdditionalInformation);
      Assert.Equal("Evidence", model.MainstreamSchoolSatelliteConsiderationsSupportingEvidenceLink);
      Assert.Equal(SignificantChangeTaskStatus.InProgress, model.MainstreamSchoolSatelliteConsiderationsStatus);

      response.MainstreamSchoolSatelliteConsiderations = null;
      model = SignificantChangeProjectHelper.Build(response);

      Assert.Null(model.MainstreamSchoolSatelliteConsiderationsAnswer);
      Assert.Null(model.MainstreamSchoolSatelliteConsiderationsAdditionalInformation);
      Assert.Equal(string.Empty, model.MainstreamSchoolSatelliteConsiderationsSupportingEvidenceLink);
      Assert.Equal(SignificantChangeTaskStatus.NotStarted, model.MainstreamSchoolSatelliteConsiderationsStatus);
   }

   [Fact]
   public void Build_Maps_specialist_base_considerations_and_defaults_missing_section()
   {
      var response = BuildSignificantChangeProjectResponse();
      response.SpecialistBaseConsiderations = new()
      {
         Answer = YesNoNotApplicableAnswer.No,
         AdditionalInformation = "Requirements gap",
         SupportingEvidence = "Evidence",
         Status = SignificantChangeTaskStatus.InProgress
      };

      var model = SignificantChangeProjectHelper.Build(response);

      Assert.Equal(YesNoNotApplicableAnswer.No, model.SpecialistBaseConsiderationsAnswer);
      Assert.Equal("Requirements gap", model.SpecialistBaseConsiderationsAdditionalInformation);
      Assert.Equal("Evidence", model.SpecialistBaseConsiderationsSupportingEvidenceLink);
      Assert.Equal(SignificantChangeTaskStatus.InProgress, model.SpecialistBaseConsiderationsStatus);

      response.SpecialistBaseConsiderations = null;
      model = SignificantChangeProjectHelper.Build(response);

      Assert.Null(model.SpecialistBaseConsiderationsAnswer);
      Assert.Null(model.SpecialistBaseConsiderationsAdditionalInformation);
      Assert.Equal(string.Empty, model.SpecialistBaseConsiderationsSupportingEvidenceLink);
      Assert.Equal(SignificantChangeTaskStatus.NotStarted, model.SpecialistBaseConsiderationsStatus);
   }

   [Fact]
   public void Build_Maps_trust_experience_and_governance_and_defaults_missing_section()
   {
      var response = BuildSignificantChangeProjectResponse();
      response.TrustExperienceAndGovernance = new()
      {
         Answer = YesNoNotApplicableAnswer.No,
         AdditionalInformation = "Governance gap",
         SupportingEvidence = "Evidence",
         Status = SignificantChangeTaskStatus.InProgress
      };

      var model = SignificantChangeProjectHelper.Build(response);

      Assert.Equal(YesNoNotApplicableAnswer.No, model.TrustExperienceAndGovernanceAnswer);
      Assert.Equal("Governance gap", model.TrustExperienceAndGovernanceAdditionalInformation);
      Assert.Equal("Evidence", model.TrustExperienceAndGovernanceSupportingEvidenceLink);
      Assert.Equal(SignificantChangeTaskStatus.InProgress, model.TrustExperienceAndGovernanceStatus);

      response.TrustExperienceAndGovernance = null;
      model = SignificantChangeProjectHelper.Build(response);

      Assert.Null(model.TrustExperienceAndGovernanceAnswer);
      Assert.Null(model.TrustExperienceAndGovernanceAdditionalInformation);
      Assert.Equal(string.Empty, model.TrustExperienceAndGovernanceSupportingEvidenceLink);
      Assert.Equal(SignificantChangeTaskStatus.NotStarted, model.TrustExperienceAndGovernanceStatus);
   }

   [Fact]
   public void Build_Maps_impact_on_sen_provision_and_defaults_missing_section()
   {
      var response = BuildSignificantChangeProjectResponse();
      response.ImpactOnSenProvision = new()
      {
         Answer = YesNoNotApplicableAnswer.No,
         AdditionalInformation = "Provision reduced",
         SupportingEvidence = "Evidence",
         Status = SignificantChangeTaskStatus.InProgress
      };

      var model = SignificantChangeProjectHelper.Build(response);

      Assert.Equal(YesNoNotApplicableAnswer.No, model.ImpactOnSenProvisionAnswer);
      Assert.Equal("Provision reduced", model.ImpactOnSenProvisionAdditionalInformation);
      Assert.Equal("Evidence", model.ImpactOnSenProvisionSupportingEvidenceLink);
      Assert.Equal(SignificantChangeTaskStatus.InProgress, model.ImpactOnSenProvisionStatus);

      response.ImpactOnSenProvision = null;
      model = SignificantChangeProjectHelper.Build(response);

      Assert.Null(model.ImpactOnSenProvisionAnswer);
      Assert.Null(model.ImpactOnSenProvisionAdditionalInformation);
      Assert.Equal(string.Empty, model.ImpactOnSenProvisionSupportingEvidenceLink);
      Assert.Equal(SignificantChangeTaskStatus.NotStarted, model.ImpactOnSenProvisionStatus);
   }

   [Fact]
   public void Build_Maps_subtype_and_defaults_missing_section()
   {
      var response = BuildSignificantChangeProjectResponse();
      response.SignificantChangeSubtype = SignificantChangeSubtype.AddBoardingProvision;

      var model = SignificantChangeProjectHelper.Build(response);

      Assert.Equal(SignificantChangeSubtype.AddBoardingProvision, model.Subtype);

      response.SignificantChangeSubtype = null;
      model = SignificantChangeProjectHelper.Build(response);

      Assert.Null(model.Subtype);
   }

   [Fact]
   public void Build_Maps_local_sen_plans_and_defaults_missing_section()
   {
      var response = BuildSignificantChangeProjectResponse();
      response.LocalSenPlans = new()
      {
         Answer = YesNoNotApplicableAnswer.Yes,
         AdditionalInformation = "Conflicts with plan",
         SupportingEvidence = "Evidence",
         Status = SignificantChangeTaskStatus.Completed
      };

      var model = SignificantChangeProjectHelper.Build(response);

      Assert.Equal(YesNoNotApplicableAnswer.Yes, model.LocalSenPlansAnswer);
      Assert.Equal("Conflicts with plan", model.LocalSenPlansAdditionalInformation);
      Assert.Equal("Evidence", model.LocalSenPlansSupportingEvidenceLink);
      Assert.Equal(SignificantChangeTaskStatus.Completed, model.LocalSenPlansStatus);

      response.LocalSenPlans = null;
      model = SignificantChangeProjectHelper.Build(response);

      Assert.Null(model.LocalSenPlansAnswer);
      Assert.Null(model.LocalSenPlansAdditionalInformation);
      Assert.Equal(string.Empty, model.LocalSenPlansSupportingEvidenceLink);
      Assert.Equal(SignificantChangeTaskStatus.NotStarted, model.LocalSenPlansStatus);
   }

   [Fact]
   public void Build_Maps_academy_performance_concerns_and_defaults_missing_section()
   {
      var response = BuildSignificantChangeProjectResponse();
      response.AcademyPerformanceConcerns = new()
      {
         Answer = YesNoNotApplicableAnswer.Yes,
         AdditionalInformation = "Performance concerns",
         SupportingEvidence = "Evidence",
         Status = SignificantChangeTaskStatus.Completed
      };

      var model = SignificantChangeProjectHelper.Build(response);

      Assert.Equal(YesNoNotApplicableAnswer.Yes, model.AcademyPerformanceConcernsAnswer);
      Assert.Equal("Performance concerns", model.AcademyPerformanceConcernsAdditionalInformation);
      Assert.Equal("Evidence", model.AcademyPerformanceConcernsSupportingEvidenceLink);
      Assert.Equal(SignificantChangeTaskStatus.Completed, model.AcademyPerformanceConcernsStatus);

      response.AcademyPerformanceConcerns = null;
      model = SignificantChangeProjectHelper.Build(response);

      Assert.Null(model.AcademyPerformanceConcernsAnswer);
      Assert.Null(model.AcademyPerformanceConcernsAdditionalInformation);
      Assert.Equal(string.Empty, model.AcademyPerformanceConcernsSupportingEvidenceLink);
      Assert.Equal(SignificantChangeTaskStatus.NotStarted, model.AcademyPerformanceConcernsStatus);
   }

   [Fact]
   public void Build_Maps_nested_recommendation_values()
   {
      SignificantChangeProjectResponse response = BuildSignificantChangeProjectResponse();
      response.Recommendation = new SignificantChangeRecommendationResponse
      {
         Recommendation = RecommendationOptions.Approve,
         RecommendationMoreInformation = "Yes",
         Status = SignificantChangeTaskStatus.Completed
      };

      var viewModel = SignificantChangeProjectHelper.Build(response);

      Assert.Equal(RecommendationOptions.Approve, viewModel.Recommendation);
      Assert.Equal("Yes", viewModel.RecommendationMoreInformation);
      Assert.Equal(SignificantChangeTaskStatus.Completed, viewModel.RecommendationStatus);
   }

   [Fact]
   public void Build_Defaults_recommendation_when_section_is_missing()
   {
      SignificantChangeProjectResponse response = BuildSignificantChangeProjectResponse();
      response.Recommendation = null;

      var viewModel = SignificantChangeProjectHelper.Build(response);

      Assert.Null(viewModel.Recommendation);
      Assert.Equal(string.Empty, viewModel.RecommendationMoreInformation);
      Assert.Equal(SignificantChangeTaskStatus.NotStarted, viewModel.RecommendationStatus);
   }

      [Fact]
   public void Build_Maps_nested_admissions_variation_values()
   {
      SignificantChangeProjectResponse response = BuildSignificantChangeProjectResponse();
      response.AdmissionsVariation = new SignificantChangeAdmissionsVariationResponse
         {
            Status = SignificantChangeTaskStatus.Completed,
            AdmissionsVariationRequired = true,
            AdmissionsVariationSupportingEvidence = "Admission policy",
            AdmissionsVariationLocalAuthoritySupportive = true,
            AdmissionsVariationPupilPlacePlanningSupportive = false,
            AdmissionsVariationAdmissionsTeamSupportive = true,
            AdmissionsVariationAdmissionsTeamSupportiveAdditionalInformation = "Foo",
            AdmissionsVariationLocalAuthoritySupportiveAdditionalInformation = "Bar",
            AdmissionsVariationPupilPlacePlanningSupportiveAdditionalInformation = "Sandwich"
         };

      var viewModel = SignificantChangeProjectHelper.Build(response);

      Assert.Equal(SignificantChangeTaskStatus.Completed, viewModel.AdmissionsVariationStatus);
      Assert.True(viewModel.AdmissionsVariationRequired);
      Assert.Equal("Admission policy", viewModel.AdmissionsVariationSupportingEvidence);
      Assert.True(viewModel.AdmissionsVariationLocalAuthoritySupportive);
      Assert.False(viewModel.AdmissionsVariationPupilPlacePlanningTeamSupportive);
      Assert.True(viewModel.AdmissionsVariationAdmissionsTeamSupportive);
   }

[Fact]
   public void Build_Maps_nested_local_authority_objections_values()
   {
      SignificantChangeProjectResponse response = new()
      {
         Id = 1,
         Urn = 10000000,
         Tier = 1,
         TrustName = "Trust name",
         TrustUkprn = "12345678",
         TypeOfSignificantChange = "Route A",
         ApplicationId = "ID_APP_123",
         ApplicationReference = "APP_REF_123",
         LocalAuthorityName = "Some authority",
         Status = "pre decision",
         LocalAuthorityObjections = new SignificantChangeLocalAuthorityObjectionsResponse
         {
            LocalAuthorityRaisedObjections = true,
            LocalAuthorityObjectionsFurtherInformation = "Objections raised during planning consultation",
            SupportingEvidenceLink = "https://example.org/evidence",
            Status = SignificantChangeTaskStatus.InProgress
         }
      };

      var viewModel = SignificantChangeProjectHelper.Build(response);

      Assert.True(viewModel.LocalAuthorityRaisedObjections);
      Assert.Equal("Objections raised during planning consultation", viewModel.LocalAuthorityObjectionsFurtherInformation);
      Assert.Equal("https://example.org/evidence", viewModel.LocalAuthorityObjectionsSupportingEvidenceLink);
      Assert.Equal(SignificantChangeTaskStatus.InProgress, viewModel.LocalAuthorityObjectionsStatus);
   }

   [Fact]
   public void Build_Defaults_local_authority_objections_when_section_is_missing()
   {
      SignificantChangeProjectResponse response = new()
      {
         Id = 1,
         Urn = 10000000,
         Tier = 1,
         TrustName = "Trust name",
         TrustUkprn = "12345678",
         TypeOfSignificantChange = "Route A",
         ApplicationId = "ID_APP_123",
         ApplicationReference = "APP_REF_123",
         Status = "pre decision",
         LocalAuthorityName = "Some authority",
         LocalAuthorityObjections = null
      };

      var viewModel = SignificantChangeProjectListHelper.Build(response);

      Assert.Null(viewModel.LocalAuthorityRaisedObjections);
      Assert.Equal(string.Empty, viewModel.LocalAuthorityObjectionsFurtherInformation);
      Assert.Equal(string.Empty, viewModel.LocalAuthorityObjectionsSupportingEvidenceLink);
      Assert.Equal(SignificantChangeTaskStatus.NotStarted, viewModel.LocalAuthorityObjectionsStatus);
   }

   private static SignificantChangeProjectResponse BuildSignificantChangeProjectResponse() => new()
      {
         Id = 1,
         Urn = 10000000,
         Tier = 1,
         TrustName = "Trust name",
         TrustUkprn = "12345678",
         TypeOfSignificantChange = "Route A",
         LocalAuthorityName = "Test local authority",
         ApplicationId = "ID_APP_123",
         ApplicationReference = "APP_REF_123",
         Status = "pre decision"
      };
}
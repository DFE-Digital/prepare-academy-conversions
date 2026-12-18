#nullable enable

using Dfe.Academisation.CorrelationIdMiddleware;
using Dfe.PrepareConversions.Consumers;
using Dfe.PrepareConversions.Data;
using Dfe.PrepareConversions.Data.Models.SignificantChange;
using Dfe.PrepareConversions.Data.Services.Interfaces;
using GovUK.Dfe.FlexForms.Domain.Models.Messaging;
using MassTransit;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Xunit;

namespace Dfe.PrepareConversions.Tests.Consumers;

public class SignificantChangeApplicationSubmittedConsumerTests
{
   private static readonly string[] EmptyFileIds = [];
   private static readonly string[] SingleFileId = ["11111111-1111-4111-8111-111111111111"];
   private static readonly string[] MultipleFileIds =
      ["11111111-1111-4111-8111-111111111111", "22222222-2222-4222-8222-222222222222", "33333333-3333-4333-8333-333333333333"];
   private static readonly string[] ValidDraftAdmissionsArrangementsFileIds = ["22222222-2222-4222-8222-222222222222"];

   public static TheoryData<string[]?, string?> FileIdListAndPsedStatementCases => new()
   {
      { null, null },
      { EmptyFileIds, "unlikelyDisproportionateImpact" },
      { SingleFileId, "impactsNotDisproportionateOnBalance" },
      { MultipleFileIds, "likelyDisproportionateImpact" }
   };

   [Fact]
   public async Task Consume_creates_significant_change_project_from_payload()
   {
      Guid submittedByUserId = Guid.Parse("d95d8254-cf97-4ce8-83e4-d5f9556d95ad");
      DateTimeOffset submittedOn = new(2026, 12, 1, 10, 15, 30, TimeSpan.Zero);
      DateOnly significantChangeDate = new(2026, 10, 5);
      DateOnly consultationStartDate = new(2026, 10, 1);
      DateOnly consultationEndDate = new(2026, 10, 22);
      List<string> draftAdmissionsArrangementsFileIds = new() { "11111111-1111-4111-8111-111111111111", "22222222-2222-4222-8222-222222222222" };
      List<string> consultationEvidenceFileIds = new() { "33333333-3333-4333-8333-333333333333" };
      List<string> noLocalAuthorityObjectionsEvidenceFileIds = new() { "44444444-4444-4444-8444-444444444444", "55555555-5555-4555-8555-555555555555", "66666666-6666-4666-8666-666666666666" };
      List<string> religiousBodyConsentSecuredEvidenceFileIds = new() { "77777777-7777-4777-8777-777777777777" };
      Guid messageId = Guid.Parse("5A0DA3A2-E4D0-4EC9-BCA4-D0A3932AFA7A");

      CreateSignificantProjectCommand? capturedCommand = null;
      var repository = new Mock<ISignificantChangeProjectRepository>();
      repository
         .Setup(x => x.CreateProject(It.IsAny<CreateSignificantProjectCommand>()))
         .Callback<CreateSignificantProjectCommand>(command => capturedCommand = command)
         .ReturnsAsync(new ApiResponse<SignificantChangeProjectResponse>(HttpStatusCode.Created, BuildProjectResponse()));

      CreateSignificantProjectCommand expectedCommand = new(123456, 1, "TypeOfSignificantChange A", "ID_APP_123", "APP_REF_123")
      {
         SourceMessageId = messageId.ToString(),
         SourceMessageSchemaVersion = "2.0",
         SubmittedByUserId = submittedByUserId,
         SubmittedByEmail = "test.user@education.gov.uk",
         SubmittedByFullName = "Test User",
         SubmittedOn = submittedOn,
         SignificantChangeDate = significantChangeDate,
         SignificantChangeAlreadyMade = true,
         RequestAdmissionsVariation = false,
         ProposedAdmissionsChanges = "Proposed admissions changes",
         DraftAdmissionsArrangementsFileIds = draftAdmissionsArrangementsFileIds,
         NewSixthFormWithoutExternalPan = true,
         ThreeWeekConsultationCompleted = true,
         ConsultationStartDate = consultationStartDate,
         ConsultationEndDate = consultationEndDate,
         ConsultationOutcomesSummary = "Consultation summary",
         ConsultationEvidenceFileIds = consultationEvidenceFileIds,
         LocalAuthorityRaisedAnyObjections = false,
         LocalAuthorityObjections = "No objections",
         NoLocalAuthorityObjectionsEvidenceFileIds = noLocalAuthorityObjectionsEvidenceFileIds,
         ReligiousBodyConsentRequired = true,
         ReligiousBodyConsentSecured = true,
         ReligiousBodyConsentSecuredEvidenceFileIds = religiousBodyConsentSecuredEvidenceFileIds,
         ReligiousBodyConsentNotSecuredReason = "N/A",
         RemovingSixthForm = "Removing sixth form details",
         SpecialistBaseParentalEngagement = "Parental engagement details",
         InspectionInLastTwoMonths = true,
         OfstedOutcomeIfKnown = "Good",
         ChangeImpactSenProvision = true,
         SenProvision = "SEN provision details",
         SignificantChangeDescriptionAndRationale = "Description and rationale",
         SpecialistBaseCurriculumOffer = "Curriculum offer",
         SpecialistBasePupilOutcomesAndProgress = "Outcomes and progress",
         LocalAreaSendPlanIntegration = "SEND plan integration",
         SatelliteSiteChangeType = "New satellite site",
         SatelliteSiteUse = "Satellite site use details",
         SatelliteSiteAdmissionChangesReason = "Satellite admissions changes reason",
         SatelliteSitePupilMovementReason = "Satellite pupil movement reason",
         SatelliteSiteFacilitiesUse = "Satellite facilities use details",
         SatelliteSiteAccessibilityReason = "Satellite accessibility reason",
         SatelliteSiteCapacityReason = "Satellite capacity reason",
         SatelliteSiteCurriculumSuitabilityReason = "Satellite curriculum suitability reason",
         GovernanceAndLeadership = "Governance and leadership details",
         SatelliteSiteUsedForSpecialSchoolProvision = false,
         SatelliteSiteProvisionManagement = "Satellite provision management",
         SatelliteSiteSafeguardingResponsibility = "Satellite safeguarding responsibility",
         SatelliteSiteMainstreamSupportReason = "Satellite mainstream support reason",
         SatelliteSiteAccommodationAgreementReason = "Satellite accommodation agreement reason",
         SatelliteSiteParentAndPupilViews = "Satellite parent and pupil views",
         SpecialistBaseChangeType = "Expansion",
         LocalAuthorityPlacements = "Local authority placements",
         IntegrationWithSchoolCommunity = "Integration details",
         LargeSpecialistBaseJustification = "Justification details",
         EligibleForInterventionMeasures = false,
         EligibleForInterventionMeasuresReason = "Not eligible",
         ContinueMeetIndependentSchoolStandards = true,
         NotMeetIndependentSchoolStandardsReason = "N/A",
         ContinueComplyWithFireSafetyOrder = true,
         NotComplyWithFireSafetyOrderReason = "N/A",
         SenMainstreamPupilPlaceChangeType = "Increase",
         PublicSectorEqualityDutyStatement = "likelyDisproportionateImpact",
         PsedImpactMitigation = "Mitigation details",
         PupilEquityConsiderations = "Equity considerations",
         LandTransactionProposalRequired = true,
         LandTransactionProposalSubmitted = false,
         LandTransactionProposalNotSubmittedReason = "Awaiting legal review",
         PlanningPermissionRequired = true,
         PlanningPermissionObtained = false,
         PlanningPermissionNotObtainedReason = "Application in progress",
         FundingRequired = true,
         FundingSecured = false,
         FundingDetails = "Funding from trust reserves",
         SupplementaryImportWarnings = new List<SignificantChangeSupplementaryImportIssue>()
      };

      var correlationContext = new Mock<ICorrelationContext>();
      var logger = new Mock<ILogger<SignificantChangeApplicationSubmittedConsumer>>();
      logger.Setup(x => x.IsEnabled(LogLevel.Information)).Returns(true);

      var sut = new SignificantChangeApplicationSubmittedConsumer(repository.Object, correlationContext.Object, logger.Object);
      var context = BuildContext(new SchemaEventEnvelope
      {
         MessageType = "SignificantChangeApplicationSubmitted",
         TopicName = "significant-change-application-submitted",
         Payload = new SchemaEventPayload
         {
            ApplicationId = "ID_APP_123",
            ApplicationReference = "APP_REF_123",
            Urn = "123456",
            Tier = 1,
            TypeOfSignificantChange = "TypeOfSignificantChange A",
            SignificantChangeDate = significantChangeDate,
            SignificantChangeAlreadyMade = true,
            RequestAdmissionsVariation = false,
            ProposedAdmissionsChanges = "Proposed admissions changes",
            DraftAdmissionsArrangementsFileIds = draftAdmissionsArrangementsFileIds,
            NewSixthFormWithoutExternalPan = true,
            ThreeWeekConsultationCompleted = true,
            ConsultationStartDate = consultationStartDate,
            ConsultationEndDate = consultationEndDate,
            ConsultationOutcomesSummary = "Consultation summary",
            ConsultationEvidenceFileIds = consultationEvidenceFileIds,
            LocalAuthorityRaisedAnyObjections = false,
            LocalAuthorityObjections = "No objections",
            NoLocalAuthorityObjectionsEvidenceFileIds = noLocalAuthorityObjectionsEvidenceFileIds,
            ReligiousBodyConsentRequired = true,
            ReligiousBodyConsentSecured = true,
            ReligiousBodyConsentSecuredEvidenceFileIds = religiousBodyConsentSecuredEvidenceFileIds,
            ReligiousBodyConsentNotSecuredReason = "N/A",
            RemovingSixthForm = "Removing sixth form details",
            SpecialistBaseParentalEngagement = "Parental engagement details",
            InspectionInLastTwoMonths = true,
            OfstedOutcomeIfKnown = "Good",
            ChangeImpactSenProvision = true,
            SenProvision = "SEN provision details",
            SignificantChangeDescriptionAndRationale = "Description and rationale",
            SpecialistBaseCurriculumOffer = "Curriculum offer",
            SpecialistBasePupilOutcomesAndProgress = "Outcomes and progress",
            LocalAreaSendPlanIntegration = "SEND plan integration",
            SatelliteSiteChangeType = "New satellite site",
            SatelliteSiteUse = "Satellite site use details",
            SatelliteSiteAdmissionChangesReason = "Satellite admissions changes reason",
            SatelliteSitePupilMovementReason = "Satellite pupil movement reason",
            SatelliteSiteFacilitiesUse = "Satellite facilities use details",
            SatelliteSiteAccessibilityReason = "Satellite accessibility reason",
            SatelliteSiteCapacityReason = "Satellite capacity reason",
            SatelliteSiteCurriculumSuitabilityReason = "Satellite curriculum suitability reason",
            GovernanceAndLeadership = "Governance and leadership details",
            SatelliteSiteUsedForSpecialSchoolProvision = false,
            SatelliteSiteProvisionManagement = "Satellite provision management",
            SatelliteSiteSafeguardingResponsibility = "Satellite safeguarding responsibility",
            SatelliteSiteMainstreamSupportReason = "Satellite mainstream support reason",
            SatelliteSiteAccommodationAgreementReason = "Satellite accommodation agreement reason",
            SatelliteSiteParentAndPupilViews = "Satellite parent and pupil views",
            SpecialistBaseChangeType = "Expansion",
            LocalAuthorityPlacements = "Local authority placements",
            IntegrationWithSchoolCommunity = "Integration details",
            LargeSpecialistBaseJustification = "Justification details",
            EligibleForInterventionMeasures = false,
            EligibleForInterventionMeasuresReason = "Not eligible",
            ContinueMeetIndependentSchoolStandards = true,
            NotMeetIndependentSchoolStandardsReason = "N/A",
            ContinueComplyWithFireSafetyOrder = true,
            NotComplyWithFireSafetyOrderReason = "N/A",
            SenMainstreamPupilPlaceChangeType = "Increase",
            PublicSectorEqualityDutyStatement = "likelyDisproportionateImpact",
            PsedImpactMitigation = "Mitigation details",
            PupilEquityConsiderations = "Equity considerations",
            LandTransactionProposalRequired = true,
            LandTransactionProposalSubmitted = false,
            LandTransactionProposalNotSubmittedReason = "Awaiting legal review",
            PlanningPermissionRequired = true,
            PlanningPermissionObtained = false,
            PlanningPermissionNotObtainedReason = "Application in progress",
            FundingRequired = true,
            FundingSecured = false,
            FundingDetails = "Funding from trust reserves"
         },
         Metadata = new SchemaEventMetadata
         {
            ApplicationReference = "APP_REF_123",
            TemplateId = "template-a",
            SubmittedByUserId = submittedByUserId,
            SubmittedByEmail = "test.user@education.gov.uk",
            SubmittedByFullName = "Test User",
            SubmittedOn = submittedOn
         }
      }, messageId: messageId);

      await sut.Consume(context.Object);

      repository.Verify(x => x.CreateProject(It.IsAny<CreateSignificantProjectCommand>()), Times.Once);
      Assert.NotNull(capturedCommand);
      Assert.Equivalent(expectedCommand, capturedCommand);
      correlationContext.Verify(x => x.SetContext(It.IsAny<Guid>()), Times.Once);
   }

   [Theory]
   [MemberData(nameof(FileIdListAndPsedStatementCases))]
   public async Task Consume_maps_file_id_lists_and_psed_statement(string[]? fileIds, string? psedStatement)
   {
      CreateSignificantProjectCommand? capturedCommand = null;
      var repository = new Mock<ISignificantChangeProjectRepository>();
      repository
         .Setup(x => x.CreateProject(It.IsAny<CreateSignificantProjectCommand>()))
         .Callback<CreateSignificantProjectCommand>(command => capturedCommand = command)
         .ReturnsAsync(new ApiResponse<SignificantChangeProjectResponse>(HttpStatusCode.Created, BuildProjectResponse()));

      var correlationContext = new Mock<ICorrelationContext>();
      var logger = new Mock<ILogger<SignificantChangeApplicationSubmittedConsumer>>();

      var sut = new SignificantChangeApplicationSubmittedConsumer(repository.Object, correlationContext.Object, logger.Object);
      var context = BuildContext(new SchemaEventEnvelope
      {
         MessageType = "SignificantChangeApplicationSubmitted",
         TopicName = "significant-change-application-submitted",
         Payload = new SchemaEventPayload
         {
            ApplicationId = "ID_APP_125",
            ApplicationReference = "APP_REF_125",
            Urn = "654322",
            Tier = 1,
            DraftAdmissionsArrangementsFileIds = fileIds?.ToList(),
            ConsultationEvidenceFileIds = fileIds?.ToList(),
            NoLocalAuthorityObjectionsEvidenceFileIds = fileIds?.ToList(),
            ReligiousBodyConsentSecuredEvidenceFileIds = fileIds?.ToList(),
            PublicSectorEqualityDutyStatement = psedStatement
         },
         Metadata = new SchemaEventMetadata
         {
            TemplateId = "unknown-template"
         }
      });

      await sut.Consume(context.Object);

      Assert.NotNull(capturedCommand);
      Assert.Equal(fileIds, capturedCommand.DraftAdmissionsArrangementsFileIds);
      Assert.Equal(fileIds, capturedCommand.ConsultationEvidenceFileIds);
      Assert.Equal(fileIds, capturedCommand.NoLocalAuthorityObjectionsEvidenceFileIds);
      Assert.Equal(fileIds, capturedCommand.ReligiousBodyConsentSecuredEvidenceFileIds);
      Assert.Equal(psedStatement, capturedCommand.PublicSectorEqualityDutyStatement);
   }

   [Fact]
   public async Task Consume_maps_empty_optional_strings_to_null()
   {
      CreateSignificantProjectCommand? capturedCommand = null;
      var repository = new Mock<ISignificantChangeProjectRepository>();
      repository
         .Setup(x => x.CreateProject(It.IsAny<CreateSignificantProjectCommand>()))
         .Callback<CreateSignificantProjectCommand>(command => capturedCommand = command)
         .ReturnsAsync(new ApiResponse<SignificantChangeProjectResponse>(HttpStatusCode.Created, BuildProjectResponse()));

      var correlationContext = new Mock<ICorrelationContext>();
      var logger = new Mock<ILogger<SignificantChangeApplicationSubmittedConsumer>>();

      var sut = new SignificantChangeApplicationSubmittedConsumer(repository.Object, correlationContext.Object, logger.Object);
      var context = BuildContext(new SchemaEventEnvelope
      {
         MessageType = "SignificantChangeApplicationSubmitted",
         TopicName = "significant-change-application-submitted",
         Payload = new SchemaEventPayload
         {
            ApplicationId = "ID_APP_126",
            ApplicationReference = "APP_REF_126",
            Urn = "654323",
            Tier = 1,
            ConsultationOutcomesSummary = "",
            SpecialistBasePupilOutcomesAndProgress = "",
            PublicSectorEqualityDutyStatement = ""
         },
         Metadata = new SchemaEventMetadata
         {
            SubmittedByEmail = "",
            SubmittedByFullName = ""
         }
      });

      await sut.Consume(context.Object);

      Assert.NotNull(capturedCommand);
      Assert.Null(capturedCommand.SubmittedByEmail);
      Assert.Null(capturedCommand.SubmittedByFullName);
      Assert.Null(capturedCommand.ConsultationOutcomesSummary);
      Assert.Null(capturedCommand.SpecialistBasePupilOutcomesAndProgress);
      Assert.Null(capturedCommand.PublicSectorEqualityDutyStatement);
   }

   [Fact]
   public async Task Consume_receives_applicant_contact_fields_without_forwarding_them()
   {
      CreateSignificantProjectCommand? capturedCommand = null;
      var repository = new Mock<ISignificantChangeProjectRepository>();
      repository
         .Setup(x => x.CreateProject(It.IsAny<CreateSignificantProjectCommand>()))
         .Callback<CreateSignificantProjectCommand>(command => capturedCommand = command)
         .ReturnsAsync(new ApiResponse<SignificantChangeProjectResponse>(HttpStatusCode.Created, BuildProjectResponse()));

      var correlationContext = new Mock<ICorrelationContext>();
      var logger = new Mock<ILogger<SignificantChangeApplicationSubmittedConsumer>>();
      var sut = new SignificantChangeApplicationSubmittedConsumer(repository.Object, correlationContext.Object, logger.Object);

      var context = BuildContext(new SchemaEventEnvelope
      {
         MessageType = "SignificantChangeApplicationSubmitted",
         TopicName = "significant-change-application-submitted",
         Payload = new SchemaEventPayload
         {
            ApplicationId = "ID_APP_CONTACT_1",
            ApplicationReference = "APP_REF_CONTACT_1",
            Urn = "654329",
            Tier = 1,
            ApplicantFullName = "Applicant Name",
            ApplicantEmailAddress = "applicant@education.gov.uk",
            ApplicantPhoneNumber = "07123456789",
            OtherEmailAddress1 = "other1@education.gov.uk",
            OtherEmailAddress2 = "other2@education.gov.uk",
            OtherEmailAddress3 = "other3@education.gov.uk",
            ApplicantRoles = "[\"chairOfGovernors\",\"headteacher\"]"
         },
         Metadata = new SchemaEventMetadata
         {
            TemplateId = "unknown-template"
         }
      });

      await sut.Consume(context.Object);

      repository.Verify(x => x.CreateProject(It.IsAny<CreateSignificantProjectCommand>()), Times.Once);
      Assert.NotNull(capturedCommand);

      HashSet<string> commandPropertyNames = typeof(CreateSignificantProjectCommand)
         .GetProperties()
         .Select(property => property.Name)
         .ToHashSet(StringComparer.Ordinal);

      Assert.DoesNotContain("ApplicantFullName", commandPropertyNames);
      Assert.DoesNotContain("ApplicantEmailAddress", commandPropertyNames);
      Assert.DoesNotContain("ApplicantPhoneNumber", commandPropertyNames);
      Assert.DoesNotContain("OtherEmailAddress1", commandPropertyNames);
      Assert.DoesNotContain("OtherEmailAddress2", commandPropertyNames);
      Assert.DoesNotContain("OtherEmailAddress3", commandPropertyNames);
      Assert.DoesNotContain("ApplicantRoles", commandPropertyNames);
   }

   [Fact]
   public async Task Consume_creates_project_when_applicant_contact_fields_are_missing_or_null()
   {
      var repository = new Mock<ISignificantChangeProjectRepository>();
      repository
         .Setup(x => x.CreateProject(It.IsAny<CreateSignificantProjectCommand>()))
         .ReturnsAsync(new ApiResponse<SignificantChangeProjectResponse>(HttpStatusCode.Created, BuildProjectResponse()));

      var correlationContext = new Mock<ICorrelationContext>();
      var logger = new Mock<ILogger<SignificantChangeApplicationSubmittedConsumer>>();
      var sut = new SignificantChangeApplicationSubmittedConsumer(repository.Object, correlationContext.Object, logger.Object);

      var context = BuildContext(new SchemaEventEnvelope
      {
         MessageType = "SignificantChangeApplicationSubmitted",
         TopicName = "significant-change-application-submitted",
         Payload = new SchemaEventPayload
         {
            ApplicationId = "ID_APP_CONTACT_2",
            ApplicationReference = "APP_REF_CONTACT_2",
            Urn = "654330",
            Tier = 1,
            ApplicantFullName = null,
            ApplicantEmailAddress = null,
            ApplicantPhoneNumber = null,
            OtherEmailAddress1 = null,
            OtherEmailAddress2 = null,
            OtherEmailAddress3 = null,
            ApplicantRoles = null
         },
         Metadata = new SchemaEventMetadata
         {
            TemplateId = "unknown-template"
         }
      });

      await sut.Consume(context.Object);

      repository.Verify(x => x.CreateProject(It.IsAny<CreateSignificantProjectCommand>()), Times.Once);
   }

   [Fact]
   public void SchemaEventEnvelope_deserializes_applicant_contact_fields()
   {
      const string rawJson = """
      {
        "messageType": "SignificantChangeApplicationSubmitted",
        "version": "2.0",
        "topicName": "significant-change-application-submitted",
        "payload": {
          "applicationId": "ID_APP_CONTACT_3",
          "applicationReference": "APP_REF_CONTACT_3",
          "urn": "654331",
          "tier": 1,
          "applicantFullName": "Applicant Name",
          "applicantEmailAddress": "applicant@education.gov.uk",
          "applicantPhoneNumber": "07123456789",
          "otherEmailAddress1": "other1@education.gov.uk",
          "otherEmailAddress2": "other2@education.gov.uk",
          "otherEmailAddress3": "other3@education.gov.uk",
          "applicantRoles": "[\"chairOfGovernors\"]"
        },
        "metadata": {
          "templateId": "template-a"
        }
      }
      """;

      SchemaEventEnvelope? message = JsonSerializer.Deserialize<SchemaEventEnvelope>(rawJson);

      Assert.NotNull(message);
      Assert.Equal("Applicant Name", message.Payload.ApplicantFullName);
      Assert.Equal("applicant@education.gov.uk", message.Payload.ApplicantEmailAddress);
      Assert.Equal("07123456789", message.Payload.ApplicantPhoneNumber);
      Assert.Equal("other1@education.gov.uk", message.Payload.OtherEmailAddress1);
      Assert.Equal("other2@education.gov.uk", message.Payload.OtherEmailAddress2);
      Assert.Equal("other3@education.gov.uk", message.Payload.OtherEmailAddress3);
      Assert.Equal("[\"chairOfGovernors\"]", message.Payload.ApplicantRoles);
   }

   [Fact]
   public void SchemaEventEnvelope_allows_missing_applicant_contact_fields()
   {
      const string rawJson = """
      {
        "messageType": "SignificantChangeApplicationSubmitted",
        "version": "2.0",
        "topicName": "significant-change-application-submitted",
        "payload": {
          "applicationId": "ID_APP_CONTACT_4",
          "applicationReference": "APP_REF_CONTACT_4",
          "urn": "654332",
          "tier": 1
        },
        "metadata": {
          "templateId": "template-a"
        }
      }
      """;

      SchemaEventEnvelope? message = JsonSerializer.Deserialize<SchemaEventEnvelope>(rawJson);

      Assert.NotNull(message);
      Assert.Null(message.Payload.ApplicantFullName);
      Assert.Null(message.Payload.ApplicantEmailAddress);
      Assert.Null(message.Payload.ApplicantPhoneNumber);
      Assert.Null(message.Payload.OtherEmailAddress1);
      Assert.Null(message.Payload.OtherEmailAddress2);
      Assert.Null(message.Payload.OtherEmailAddress3);
      Assert.Null(message.Payload.ApplicantRoles);
   }

   [Fact]
   public async Task Consume_throws_when_academisation_api_does_not_create_project()
   {
      var repository = new Mock<ISignificantChangeProjectRepository>();
      repository
         .Setup(x => x.CreateProject(It.IsAny<CreateSignificantProjectCommand>()))
         .ReturnsAsync(new ApiResponse<SignificantChangeProjectResponse>(HttpStatusCode.BadRequest, null!));

      var correlationContext = new Mock<ICorrelationContext>();
      var logger = new Mock<ILogger<SignificantChangeApplicationSubmittedConsumer>>();
      var sut = new SignificantChangeApplicationSubmittedConsumer(repository.Object, correlationContext.Object, logger.Object);

      var context = BuildContext(BuildValidEnvelope());

      await Assert.ThrowsAsync<InvalidOperationException>(() => sut.Consume(context.Object));
   }

   [Fact]
   public async Task Consume_uses_payload_tier_and_route_when_present()
   {
      var repository = new Mock<ISignificantChangeProjectRepository>();
      repository
         .Setup(x => x.CreateProject(It.IsAny<CreateSignificantProjectCommand>()))
         .ReturnsAsync(new ApiResponse<SignificantChangeProjectResponse>(HttpStatusCode.Created, BuildProjectResponse()));

      var correlationContext = new Mock<ICorrelationContext>();
      var logger = new Mock<ILogger<SignificantChangeApplicationSubmittedConsumer>>();

      var sut = new SignificantChangeApplicationSubmittedConsumer(repository.Object, correlationContext.Object, logger.Object);
      var context = BuildContext(new SchemaEventEnvelope
      {
         MessageType = "SignificantChangeApplicationSubmitted",
         TopicName = "significant-change-application-submitted",
         Payload = new SchemaEventPayload
         {
            ApplicationId = "ID_APP_124",
            ApplicationReference = "APP_REF_124",
            Urn = "654321",
            Tier = 1,
            TypeOfSignificantChange = "TypeOfSignificantChange A"
         },
         Metadata = new SchemaEventMetadata
         {
            TemplateId = "unknown-template"
         }
      });

      await sut.Consume(context.Object);

      repository.Verify(x => x.CreateProject(
         It.Is<CreateSignificantProjectCommand>(command =>
            command.Urn == 654321 &&
            command.Tier == 1 &&
            command.Route == "TypeOfSignificantChange A" &&
            command.ApplicationId == "ID_APP_124" &&
            command.ApplicationReference == "APP_REF_124" &&
            command.SubmittedByUserId == null &&
            command.SubmittedByEmail == null &&
            command.SubmittedByFullName == null &&
            command.SubmittedOn == null)), Times.Once);
   }

   [Fact]
   public async Task Consume_throws_when_tier_missing()
   {
      var repository = new Mock<ISignificantChangeProjectRepository>();
      repository
         .Setup(x => x.CreateProject(It.IsAny<CreateSignificantProjectCommand>()))
         .ReturnsAsync(new ApiResponse<SignificantChangeProjectResponse>(HttpStatusCode.Created, BuildProjectResponse()));

      var correlationContext = new Mock<ICorrelationContext>();
      var logger = new Mock<ILogger<SignificantChangeApplicationSubmittedConsumer>>();

      var sut = new SignificantChangeApplicationSubmittedConsumer(repository.Object, correlationContext.Object, logger.Object);
      var context = BuildContext(new SchemaEventEnvelope
      {
         MessageType = "SignificantChangeApplicationSubmitted",
         TopicName = "significant-change-application-submitted",
         Payload = new SchemaEventPayload
         {
            ApplicationReference = "SIG-20260916-047",
            ApplicationId = "ID_APP_MISSING_TIER",
            Urn = "100010",
         },
         Metadata = new SchemaEventMetadata
         {
            TemplateId = "f12e2d96-c4bf-4135-919c-f04f4f1a7449"
         }
      });

      await Assert.ThrowsAsync<InvalidOperationException>(() => sut.Consume(context.Object));

      repository.Verify(x => x.CreateProject(It.IsAny<CreateSignificantProjectCommand>()), Times.Never);
   }

   [Fact]
   public async Task Consume_does_nothing_for_unrelated_message_type()
   {
      var repository = new Mock<ISignificantChangeProjectRepository>();
      var correlationContext = new Mock<ICorrelationContext>();
      var logger = new Mock<ILogger<SignificantChangeApplicationSubmittedConsumer>>();
      logger.Setup(x => x.IsEnabled(LogLevel.Information)).Returns(true);

      var sut = new SignificantChangeApplicationSubmittedConsumer(repository.Object, correlationContext.Object, logger.Object);
      var context = BuildContext(new SchemaEventEnvelope
      {
         MessageType = "SomethingElse",
         TopicName = "another-topic",
         Payload = new SchemaEventPayload(),
         Metadata = new SchemaEventMetadata()
      });

      await sut.Consume(context.Object);

      repository.Verify(x => x.CreateProject(It.IsAny<CreateSignificantProjectCommand>()), Times.Never);
   }

   [Fact]
   public async Task Consume_creates_project_when_only_topic_name_matches()
   {
      var repository = new Mock<ISignificantChangeProjectRepository>();
      repository
         .Setup(x => x.CreateProject(It.IsAny<CreateSignificantProjectCommand>()))
         .ReturnsAsync(new ApiResponse<SignificantChangeProjectResponse>(HttpStatusCode.Created, BuildProjectResponse()));

      var correlationContext = new Mock<ICorrelationContext>();
      var logger = new Mock<ILogger<SignificantChangeApplicationSubmittedConsumer>>();

      var sut = new SignificantChangeApplicationSubmittedConsumer(repository.Object, correlationContext.Object, logger.Object);
      var context = BuildContext(new SchemaEventEnvelope
      {
         MessageType = "SomethingElse",
         TopicName = "significant-change-application-submitted",
         Payload = new SchemaEventPayload
         {
            ApplicationId = "ID_APP_123",
            ApplicationReference = "APP_REF_123",
            Urn = "123456",
            Tier = 1,
            TypeOfSignificantChange = "TypeOfSignificantChange A"
         },
         Metadata = new SchemaEventMetadata
         {
            ApplicationReference = "APP_REF_123",
            TemplateId = "template-a"
         }
      });

      await sut.Consume(context.Object);

      repository.Verify(x => x.CreateProject(It.IsAny<CreateSignificantProjectCommand>()), Times.Once);
   }

   [Fact]
   public async Task Consume_creates_project_when_only_message_type_matches()
   {
      var repository = new Mock<ISignificantChangeProjectRepository>();
      repository
         .Setup(x => x.CreateProject(It.IsAny<CreateSignificantProjectCommand>()))
         .ReturnsAsync(new ApiResponse<SignificantChangeProjectResponse>(HttpStatusCode.Created, BuildProjectResponse()));

      var correlationContext = new Mock<ICorrelationContext>();
      var logger = new Mock<ILogger<SignificantChangeApplicationSubmittedConsumer>>();

      var sut = new SignificantChangeApplicationSubmittedConsumer(repository.Object, correlationContext.Object, logger.Object);
      var context = BuildContext(new SchemaEventEnvelope
      {
         MessageType = "SignificantChangeApplicationSubmitted",
         TopicName = "another-topic",
         Payload = new SchemaEventPayload
         {
            ApplicationId = "ID_APP_123",
            ApplicationReference = "APP_REF_123",
            Urn = "123456",
            Tier = 1
         },
         Metadata = new SchemaEventMetadata
         {
            ApplicationReference = "APP_REF_123",
            TemplateId = "template-a"
         }
      });

      await sut.Consume(context.Object);

      repository.Verify(x => x.CreateProject(It.IsAny<CreateSignificantProjectCommand>()), Times.Once);
   }

   [Fact]
   public async Task Consume_uses_header_correlation_id_when_valid_header_exists()
   {
      var repository = new Mock<ISignificantChangeProjectRepository>();
      repository
         .Setup(x => x.CreateProject(It.IsAny<CreateSignificantProjectCommand>()))
         .ReturnsAsync(new ApiResponse<SignificantChangeProjectResponse>(HttpStatusCode.Created, BuildProjectResponse()));

      Guid headerCorrelationId = Guid.NewGuid();
      Guid capturedCorrelationId = Guid.Empty;

      var correlationContext = new Mock<ICorrelationContext>();
      correlationContext
         .Setup(x => x.SetContext(It.IsAny<Guid>()))
         .Callback<Guid>(id => capturedCorrelationId = id);

      var logger = new Mock<ILogger<SignificantChangeApplicationSubmittedConsumer>>();
      logger.Setup(x => x.IsEnabled(LogLevel.Information)).Returns(true);

      var sut = new SignificantChangeApplicationSubmittedConsumer(repository.Object, correlationContext.Object, logger.Object);
      var context = BuildContext(BuildValidEnvelope(), headerCorrelationId.ToString(), Guid.NewGuid());

      await sut.Consume(context.Object);

      Assert.Equal(headerCorrelationId, capturedCorrelationId);
   }

   [Fact]
   public async Task Consume_generates_correlation_id_when_header_and_message_id_are_missing()
   {
      var repository = new Mock<ISignificantChangeProjectRepository>();
      repository
         .Setup(x => x.CreateProject(It.IsAny<CreateSignificantProjectCommand>()))
         .ReturnsAsync(new ApiResponse<SignificantChangeProjectResponse>(HttpStatusCode.Created, BuildProjectResponse()));

      Guid capturedCorrelationId = Guid.Empty;

      var correlationContext = new Mock<ICorrelationContext>();
      correlationContext
         .Setup(x => x.SetContext(It.IsAny<Guid>()))
         .Callback<Guid>(id => capturedCorrelationId = id);

      var logger = new Mock<ILogger<SignificantChangeApplicationSubmittedConsumer>>();

      var sut = new SignificantChangeApplicationSubmittedConsumer(repository.Object, correlationContext.Object, logger.Object);
      var context = BuildContext(BuildValidEnvelope(), messageId: null, includeGeneratedMessageId: false);

      await sut.Consume(context.Object);

      Assert.NotEqual(Guid.Empty, capturedCorrelationId);
   }

   [Fact]
   public async Task Consume_does_nothing_when_message_is_null()
   {
      var repository = new Mock<ISignificantChangeProjectRepository>();
      var correlationContext = new Mock<ICorrelationContext>();
      var logger = new Mock<ILogger<SignificantChangeApplicationSubmittedConsumer>>();
      logger.Setup(x => x.IsEnabled(LogLevel.Information)).Returns(true);

      var sut = new SignificantChangeApplicationSubmittedConsumer(repository.Object, correlationContext.Object, logger.Object);
      var context = BuildContext(message: null);

      await sut.Consume(context.Object);

      repository.Verify(x => x.CreateProject(It.IsAny<CreateSignificantProjectCommand>()), Times.Never);
      correlationContext.Verify(x => x.SetContext(It.IsAny<Guid>()), Times.Once);
   }

   [Fact]
   public async Task Consume_wraps_exception_from_repository_with_context()
   {
      var repository = new Mock<ISignificantChangeProjectRepository>();
      var expectedException = new HttpRequestException("boom");
      repository
         .Setup(x => x.CreateProject(It.IsAny<CreateSignificantProjectCommand>()))
         .ThrowsAsync(expectedException);

      var correlationContext = new Mock<ICorrelationContext>();
      var logger = new Mock<ILogger<SignificantChangeApplicationSubmittedConsumer>>();

      var sut = new SignificantChangeApplicationSubmittedConsumer(repository.Object, correlationContext.Object, logger.Object);
      var context = BuildContext(BuildValidEnvelope());

      var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => sut.Consume(context.Object));

      Assert.Same(expectedException, ex.InnerException);
      Assert.Contains("APP_REF_123", ex.Message);
   }

   [Fact]
   public async Task Consume_throws_when_payload_is_null()
   {
      var repository = new Mock<ISignificantChangeProjectRepository>();
      var correlationContext = new Mock<ICorrelationContext>();
      var logger = new Mock<ILogger<SignificantChangeApplicationSubmittedConsumer>>();

      var message = BuildValidEnvelope();
      message.Payload = null!;

      var sut = new SignificantChangeApplicationSubmittedConsumer(repository.Object, correlationContext.Object, logger.Object);
      var context = BuildContext(message);

      var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => sut.Consume(context.Object));

      Assert.Equal("Schema event payload is missing.", ex.InnerException?.Message);
   }

   [Fact]
   public async Task Consume_throws_when_application_id_is_missing()
   {
      var repository = new Mock<ISignificantChangeProjectRepository>();
      var correlationContext = new Mock<ICorrelationContext>();
      var logger = new Mock<ILogger<SignificantChangeApplicationSubmittedConsumer>>();

      var message = BuildValidEnvelope();
      message.Payload.ApplicationId = null!;

      var sut = new SignificantChangeApplicationSubmittedConsumer(repository.Object, correlationContext.Object, logger.Object);
      var context = BuildContext(message);

      var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => sut.Consume(context.Object));

      Assert.Equal("Schema event payload applicationId is missing.", ex.InnerException?.Message);
   }

   [Fact]
   public async Task Consume_throws_when_application_reference_is_missing()
   {
      var repository = new Mock<ISignificantChangeProjectRepository>();
      var correlationContext = new Mock<ICorrelationContext>();
      var logger = new Mock<ILogger<SignificantChangeApplicationSubmittedConsumer>>();

      var message = BuildValidEnvelope();
      message.Payload.ApplicationReference = null!;

      var sut = new SignificantChangeApplicationSubmittedConsumer(repository.Object, correlationContext.Object, logger.Object);
      var context = BuildContext(message);

      var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => sut.Consume(context.Object));

      Assert.Equal("Schema event payload applicationReference is missing.", ex.InnerException?.Message);
   }

   [Fact]
   public async Task Consume_throws_when_urn_is_invalid()
   {
      var repository = new Mock<ISignificantChangeProjectRepository>();
      var correlationContext = new Mock<ICorrelationContext>();
      var logger = new Mock<ILogger<SignificantChangeApplicationSubmittedConsumer>>();

      var message = BuildValidEnvelope();
      message.Payload.Urn = "not-a-number";

      var sut = new SignificantChangeApplicationSubmittedConsumer(repository.Object, correlationContext.Object, logger.Object);
      var context = BuildContext(message);

      var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => sut.Consume(context.Object));

      Assert.Equal("Schema event payload urn is missing or invalid.", ex.InnerException?.Message);
   }

   [Fact]
   public async Task Consume_allows_missing_trust_ukprn()
   {
      var repository = new Mock<ISignificantChangeProjectRepository>();
      repository
         .Setup(x => x.CreateProject(It.IsAny<CreateSignificantProjectCommand>()))
         .ReturnsAsync(new ApiResponse<SignificantChangeProjectResponse>(HttpStatusCode.Created, BuildProjectResponse()));
      var correlationContext = new Mock<ICorrelationContext>();
      var logger = new Mock<ILogger<SignificantChangeApplicationSubmittedConsumer>>();

      var message = BuildValidEnvelope();

      var sut = new SignificantChangeApplicationSubmittedConsumer(repository.Object, correlationContext.Object, logger.Object);
      var context = BuildContext(message);

      await sut.Consume(context.Object);

      repository.Verify(x => x.CreateProject(It.IsAny<CreateSignificantProjectCommand>()), Times.Once);
   }

   [Fact]
   public async Task Consume_throws_when_tier_is_invalid()
   {
      var repository = new Mock<ISignificantChangeProjectRepository>();
      var correlationContext = new Mock<ICorrelationContext>();
      var logger = new Mock<ILogger<SignificantChangeApplicationSubmittedConsumer>>();

      var message = BuildValidEnvelope();
      message.Payload.Tier = 2;

      var sut = new SignificantChangeApplicationSubmittedConsumer(repository.Object, correlationContext.Object, logger.Object);
      var context = BuildContext(message);

      var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => sut.Consume(context.Object));

      Assert.Equal("Schema event payload tier is invalid.", ex.InnerException?.Message);
   }

   [Fact]
   public async Task Consume_prefers_submitter_metadata_from_payload()
   {
      CreateSignificantProjectCommand? capturedCommand = null;
      var repository = new Mock<ISignificantChangeProjectRepository>();
      repository.Setup(x => x.CreateProject(It.IsAny<CreateSignificantProjectCommand>()))
         .Callback<CreateSignificantProjectCommand>(command => capturedCommand = command)
         .ReturnsAsync(new ApiResponse<SignificantChangeProjectResponse>(HttpStatusCode.Created, BuildProjectResponse()));

      var correlationContext = new Mock<ICorrelationContext>();
      var logger = new Mock<ILogger<SignificantChangeApplicationSubmittedConsumer>>();

      Guid payloadUserId = Guid.Parse("d95d8254-cf97-4ce8-83e4-d5f9556d95ad");
      DateTimeOffset payloadSubmittedOn = new(2026, 12, 1, 10, 15, 30, TimeSpan.Zero);

      var message = BuildValidEnvelope();
      message.Payload.SubmittedByUserId = payloadUserId;
      message.Payload.SubmittedByEmail = "payload.user@education.gov.uk";
      message.Payload.SubmittedByFullName = "Payload User";
      message.Payload.SubmittedOn = payloadSubmittedOn;
      message.Metadata.SubmittedByUserId = Guid.NewGuid();
      message.Metadata.SubmittedByEmail = "metadata.user@education.gov.uk";
      message.Metadata.SubmittedByFullName = "Metadata User";
      message.Metadata.SubmittedOn = payloadSubmittedOn.AddHours(-2);

      var sut = new SignificantChangeApplicationSubmittedConsumer(repository.Object, correlationContext.Object, logger.Object);
      var context = BuildContext(message);

      await sut.Consume(context.Object);

      Assert.NotNull(capturedCommand);
      Assert.Equal(payloadUserId, capturedCommand.SubmittedByUserId);
      Assert.Equal("payload.user@education.gov.uk", capturedCommand.SubmittedByEmail);
      Assert.Equal("Payload User", capturedCommand.SubmittedByFullName);
      Assert.Equal(payloadSubmittedOn, capturedCommand.SubmittedOn);
   }

   [Fact]
   public async Task Consume_extracts_valid_file_ids_and_records_invalid_entries_as_warnings()
   {
      CreateSignificantProjectCommand? capturedCommand = null;
      var repository = new Mock<ISignificantChangeProjectRepository>();
      repository.Setup(x => x.CreateProject(It.IsAny<CreateSignificantProjectCommand>()))
         .Callback<CreateSignificantProjectCommand>(command => capturedCommand = command)
         .ReturnsAsync(new ApiResponse<SignificantChangeProjectResponse>(HttpStatusCode.Created, BuildProjectResponse()));

      var correlationContext = new Mock<ICorrelationContext>();
      var logger = new Mock<ILogger<SignificantChangeApplicationSubmittedConsumer>>();

      var message = BuildValidEnvelope();
      message.Payload.DraftAdmissionsArrangementsFiles = JsonSerializer.Deserialize<JsonElement>(
         "[{\"id\":\"22222222-2222-4222-8222-222222222222\"},{\"Id\":\"not-a-guid\"},{\"name\":\"missing-id\"}]");

      var sut = new SignificantChangeApplicationSubmittedConsumer(repository.Object, correlationContext.Object, logger.Object);
      var context = BuildContext(message);

      await sut.Consume(context.Object);

      Assert.NotNull(capturedCommand);
      Assert.Equal(ValidDraftAdmissionsArrangementsFileIds, capturedCommand.DraftAdmissionsArrangementsFileIds);
      Assert.NotNull(capturedCommand.SupplementaryImportWarnings);
      Assert.Contains(capturedCommand.SupplementaryImportWarnings, warning => warning.ErrorCode == "INVALID_FILE_ID");
      Assert.Contains(capturedCommand.SupplementaryImportWarnings, warning => warning.ErrorCode == "MISSING_FILE_ID");
   }

   private static SchemaEventEnvelope BuildValidEnvelope()
   {
      return new SchemaEventEnvelope
      {
         MessageType = "SignificantChangeApplicationSubmitted",
         TopicName = "significant-change-application-submitted",
         Version = "2.0",
         Payload = new SchemaEventPayload
         {
            ApplicationId = "ID_APP_123",
            ApplicationReference = "APP_REF_123",
            Urn = "123456",
            Tier = 1
         },
         Metadata = new SchemaEventMetadata
         {
            ApplicationReference = "APP_REF_123",
            TemplateId = "template-a"
         }
      };
   }

   private static SignificantChangeProjectResponse BuildProjectResponse()
   {
      return new SignificantChangeProjectResponse
      {
         Id = 1,
         Urn = 123456,
         Tier = 1,
         SchoolName = "School",
         TrustName = "Trust",
         TrustUkprn = "10001234",
         LocalAuthorityName = "Test local authority",
         TypeOfSignificantChange = "TypeOfSignificantChange A",
         ApplicationId = "ID_APP_123",
         ApplicationReference = "APP_REF_123",
         Status = "Pre decision"
      };
   }

   private static Mock<ConsumeContext<SchemaEventEnvelope>> BuildContext(
      SchemaEventEnvelope? message,
      object? correlationHeaderValue = null,
      Guid? messageId = null,
      bool includeGeneratedMessageId = true)
   {
      var headers = new Mock<Headers>();
      object? headerValue = correlationHeaderValue;
      headers
         .Setup(x => x.TryGetHeader("x-correlationId", out headerValue))
         .Returns(correlationHeaderValue != null);

      object? emptyValue = null;
      headers
         .Setup(x => x.TryGetHeader(It.Is<string>(key => key != "x-correlationId"), out emptyValue))
         .Returns(false);

      var context = new Mock<ConsumeContext<SchemaEventEnvelope>>();
      context.SetupGet(x => x.Message).Returns(message!);
      context.SetupGet(x => x.Headers).Returns(headers.Object);

      Guid? resolvedMessageId = messageId;
      if (!resolvedMessageId.HasValue && includeGeneratedMessageId)
      {
         resolvedMessageId = Guid.NewGuid();
      }

      if (message is not null && string.IsNullOrWhiteSpace(message.Version))
      {
         message.Version = "2.0";
      }

      context.SetupGet(x => x.MessageId).Returns(resolvedMessageId);

      return context;
   }
}

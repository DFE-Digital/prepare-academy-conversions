using Dfe.Academisation.CorrelationIdMiddleware;
using Dfe.PrepareConversions.Data;
using Dfe.PrepareConversions.Data.Models.SignificantChange;
using Dfe.PrepareConversions.Data.Services.Interfaces;
using GovUK.Dfe.FlexForms.Domain.Models.Messaging;
using MassTransit;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Logging;
using System;
using System.Net;
using System.Threading.Tasks;

namespace Dfe.PrepareConversions.Consumers;

public class SignificantChangeApplicationSubmittedConsumer(
   ISignificantChangeProjectRepository significantChangeProjectRepository,
   ICorrelationContext correlationContext,
   ILogger<SignificantChangeApplicationSubmittedConsumer> logger) : IConsumer<SchemaEventEnvelope>
{
   private sealed record PayloadValues(
      string ApplicationReference,
      string ApplicationId,
      int Urn,
      string TrustUkprn,
      byte Tier,
      string TypeOfSignificantChange);

   private const string ExpectedMessageType = "SignificantChangeApplicationSubmitted";
   private const string ExpectedTopicName = "significant-change-application-submitted";

   public async Task Consume(ConsumeContext<SchemaEventEnvelope> context)
   {
      SetCorrelationId(context, correlationContext);
      bool isInformationEnabled = logger.IsEnabled(LogLevel.Information);

      SchemaEventEnvelope message = context.Message;
      if (!ShouldProcess(message))
      {
         if (isInformationEnabled)
         {
            logger.LogInformation(
               "Skipping schema event with MessageType {MessageType} and TopicName {TopicName}",
               message?.MessageType,
               message?.TopicName);
         }

         return;
      }

      try
      {
         var resolvedPayload = ParsePayload(message.Payload);

         var command = new CreateSignificantProjectCommand(
            Urn: resolvedPayload.Urn,
            Tier: resolvedPayload.Tier,
            Route: resolvedPayload.TypeOfSignificantChange,
            TrustUkprn: resolvedPayload.TrustUkprn,
            ApplicationId: resolvedPayload.ApplicationId,
            ApplicationReference: resolvedPayload.ApplicationReference)
         {
            SourceMessageId = context.MessageId?.ToString(),
            SourceMessageSchemaVersion = message.Version,
            SubmittedByUserId = message.Metadata?.SubmittedByUserId,
            SubmittedByEmail = message.Metadata?.SubmittedByEmail,
            SubmittedByFullName = message.Metadata?.SubmittedByFullName,
            SubmittedOn = message.Metadata?.SubmittedOn,
            SignificantChangeDate = message.Payload?.SignificantChangeDate,
            SignificantChangeAlreadyMade = message.Payload?.SignificantChangeAlreadyMade,
            RequestAdmissionsVariation = message.Payload?.RequestAdmissionsVariation,
            ProposedAdmissionsChanges = SignificantChangeNarrativeTextNormalizer.Normalize(message.Payload?.ProposedAdmissionsChanges),
            DraftAdmissionsArrangementsFileIds = message.Payload?.DraftAdmissionsArrangementsFileIds,
            NewSixthFormWithoutExternalPan = message.Payload?.NewSixthFormWithoutExternalPan,
            ThreeWeekConsultationCompleted = message.Payload?.ThreeWeekConsultationCompleted,
            ConsultationStartDate = message.Payload?.ConsultationStartDate,
            ConsultationEndDate = message.Payload?.ConsultationEndDate,
            ConsultationOutcomesSummary = SignificantChangeNarrativeTextNormalizer.Normalize(message.Payload?.ConsultationOutcomesSummary),
            ConsultationEvidenceFileIds = message.Payload?.ConsultationEvidenceFileIds,
            LocalAuthorityRaisedAnyObjections = message.Payload?.LocalAuthorityRaisedAnyObjections,
            LocalAuthorityObjections = SignificantChangeNarrativeTextNormalizer.Normalize(message.Payload?.LocalAuthorityObjections),
            NoLocalAuthorityObjectionsEvidenceFileIds = message.Payload?.NoLocalAuthorityObjectionsEvidenceFileIds,
            ReligiousBodyConsentRequired = message.Payload?.ReligiousBodyConsentRequired,
            ReligiousBodyConsentSecured = message.Payload?.ReligiousBodyConsentSecured,
            ReligiousBodyConsentSecuredEvidenceFileIds = message.Payload?.ReligiousBodyConsentSecuredEvidenceFileIds,
            ReligiousBodyConsentNotSecuredReason = SignificantChangeNarrativeTextNormalizer.Normalize(message.Payload?.ReligiousBodyConsentNotSecuredReason),
            RemovingSixthForm = SignificantChangeNarrativeTextNormalizer.Normalize(message.Payload?.RemovingSixthForm),
            SpecialistBaseParentalEngagement = SignificantChangeNarrativeTextNormalizer.Normalize(message.Payload?.SpecialistBaseParentalEngagement),
            InspectionInLastTwoMonths = message.Payload?.InspectionInLastTwoMonths,
            OfstedOutcomeIfKnown = SignificantChangeNarrativeTextNormalizer.Normalize(message.Payload?.OfstedOutcomeIfKnown),
            ChangeImpactSenProvision = message.Payload?.ChangeImpactSenProvision,
            SenProvision = SignificantChangeNarrativeTextNormalizer.Normalize(message.Payload?.SenProvision),
            SignificantChangeDescriptionAndRationale = SignificantChangeNarrativeTextNormalizer.Normalize(message.Payload?.SignificantChangeDescriptionAndRationale),
            SpecialistBaseCurriculumOffer = SignificantChangeNarrativeTextNormalizer.Normalize(message.Payload?.SpecialistBaseCurriculumOffer),
            SpecialistBasePupilOutcomesAndProgress = SignificantChangeNarrativeTextNormalizer.Normalize(message.Payload?.SpecialistBasePupilOutcomesAndProgress),
            LocalAreaSendPlanIntegration = SignificantChangeNarrativeTextNormalizer.Normalize(message.Payload?.LocalAreaSendPlanIntegration),
            SatelliteSiteChangeType = message.Payload?.SatelliteSiteChangeType,
            SatelliteSiteUse = SignificantChangeNarrativeTextNormalizer.Normalize(message.Payload?.SatelliteSiteUse),
            SatelliteSiteAdmissionChangesReason = SignificantChangeNarrativeTextNormalizer.Normalize(message.Payload?.SatelliteSiteAdmissionChangesReason),
            SatelliteSitePupilMovementReason = SignificantChangeNarrativeTextNormalizer.Normalize(message.Payload?.SatelliteSitePupilMovementReason),
            SatelliteSiteFacilitiesUse = SignificantChangeNarrativeTextNormalizer.Normalize(message.Payload?.SatelliteSiteFacilitiesUse),
            SatelliteSiteAccessibilityReason = SignificantChangeNarrativeTextNormalizer.Normalize(message.Payload?.SatelliteSiteAccessibilityReason),
            SatelliteSiteCapacityReason = SignificantChangeNarrativeTextNormalizer.Normalize(message.Payload?.SatelliteSiteCapacityReason),
            SatelliteSiteCurriculumSuitabilityReason = SignificantChangeNarrativeTextNormalizer.Normalize(message.Payload?.SatelliteSiteCurriculumSuitabilityReason),
            GovernanceAndLeadership = SignificantChangeNarrativeTextNormalizer.Normalize(message.Payload?.GovernanceAndLeadership),
            SatelliteSiteUsedForSpecialSchoolProvision = message.Payload?.SatelliteSiteUsedForSpecialSchoolProvision,
            SatelliteSiteProvisionManagement = SignificantChangeNarrativeTextNormalizer.Normalize(message.Payload?.SatelliteSiteProvisionManagement),
            SatelliteSiteSafeguardingResponsibility = SignificantChangeNarrativeTextNormalizer.Normalize(message.Payload?.SatelliteSiteSafeguardingResponsibility),
            SatelliteSiteMainstreamSupportReason = SignificantChangeNarrativeTextNormalizer.Normalize(message.Payload?.SatelliteSiteMainstreamSupportReason),
            SatelliteSiteAccommodationAgreementReason = SignificantChangeNarrativeTextNormalizer.Normalize(message.Payload?.SatelliteSiteAccommodationAgreementReason),
            SatelliteSiteParentAndPupilViews = SignificantChangeNarrativeTextNormalizer.Normalize(message.Payload?.SatelliteSiteParentAndPupilViews),
            SpecialistBaseChangeType = message.Payload?.SpecialistBaseChangeType,
            LocalAuthorityPlacements = SignificantChangeNarrativeTextNormalizer.Normalize(message.Payload?.LocalAuthorityPlacements),
            IntegrationWithSchoolCommunity = SignificantChangeNarrativeTextNormalizer.Normalize(message.Payload?.IntegrationWithSchoolCommunity),
            LargeSpecialistBaseJustification = SignificantChangeNarrativeTextNormalizer.Normalize(message.Payload?.LargeSpecialistBaseJustification),
            EligibleForInterventionMeasures = message.Payload?.EligibleForInterventionMeasures,
            EligibleForInterventionMeasuresReason = SignificantChangeNarrativeTextNormalizer.Normalize(message.Payload?.EligibleForInterventionMeasuresReason),
            ContinueMeetIndependentSchoolStandards = message.Payload?.ContinueMeetIndependentSchoolStandards,
            NotMeetIndependentSchoolStandardsReason = SignificantChangeNarrativeTextNormalizer.Normalize(message.Payload?.NotMeetIndependentSchoolStandardsReason),
            ContinueComplyWithFireSafetyOrder = message.Payload?.ContinueComplyWithFireSafetyOrder,
            NotComplyWithFireSafetyOrderReason = SignificantChangeNarrativeTextNormalizer.Normalize(message.Payload?.NotComplyWithFireSafetyOrderReason),
            SenMainstreamPupilPlaceChangeType = message.Payload?.SenMainstreamPupilPlaceChangeType,
            PublicSectorEqualityDutyStatement = message.Payload?.PublicSectorEqualityDutyStatement,
            PsedImpactMitigation = SignificantChangeNarrativeTextNormalizer.Normalize(message.Payload?.PsedImpactMitigation),
            PupilEquityConsiderations = SignificantChangeNarrativeTextNormalizer.Normalize(message.Payload?.PupilEquityConsiderations),
            LandTransactionProposalRequired = message.Payload?.LandTransactionProposalRequired,
            LandTransactionProposalSubmitted = message.Payload?.LandTransactionProposalSubmitted,
            LandTransactionProposalNotSubmittedReason = SignificantChangeNarrativeTextNormalizer.Normalize(message.Payload?.LandTransactionProposalNotSubmittedReason),
            PlanningPermissionRequired = message.Payload?.PlanningPermissionRequired,
            PlanningPermissionObtained = message.Payload?.PlanningPermissionObtained,
            PlanningPermissionNotObtainedReason = SignificantChangeNarrativeTextNormalizer.Normalize(message.Payload?.PlanningPermissionNotObtainedReason),
            FundingRequired = message.Payload?.FundingRequired,
            FundingSecured = message.Payload?.FundingSecured,
            FundingDetails = SignificantChangeNarrativeTextNormalizer.Normalize(message.Payload?.FundingDetails)
         };

         ApiResponse<SignificantChangeProjectResponse> response = await significantChangeProjectRepository.CreateProject(command);
         if (response.StatusCode != HttpStatusCode.Created && response.StatusCode != HttpStatusCode.OK)
         {
            throw new InvalidOperationException(
               $"Failed to create significant change project for application reference '{resolvedPayload.ApplicationReference}'. API status: {(int)response.StatusCode} {response.StatusCode}.");
         }

         if (isInformationEnabled)
         {
            string applicationReference = message.Payload?.ApplicationReference ?? message.Metadata?.ApplicationReference;

            logger.LogInformation(
               "Created significant change project for application reference {ApplicationReference}, template {TemplateId}, urn {Urn}",
               applicationReference,
               message.Metadata?.TemplateId,
               resolvedPayload.Urn);
         }
      }
      catch (Exception ex)
      {
         logger.LogError(
            ex,
            "Error processing Significant Change Application Submitted schema event");
         throw new InvalidOperationException(
            $"Failed to process significant change schema event for application reference '{message?.Payload?.ApplicationReference ?? message?.Metadata?.ApplicationReference ?? "<unknown>"}'.",
            ex);
      }
   }

   private static PayloadValues ParsePayload(SchemaEventPayload payload)
   {
      if (payload == null) 
         throw new InvalidOperationException("Schema event payload is missing.");

      if (string.IsNullOrWhiteSpace(payload.ApplicationId))
         throw new InvalidOperationException("Schema event payload applicationId is missing.");
         
      if (string.IsNullOrWhiteSpace(payload.ApplicationReference))
         throw new InvalidOperationException("Schema event payload applicationReference is missing.");
      
      if (!int.TryParse(payload.Urn, out int urn))
         throw new InvalidOperationException("Schema event payload urn is missing or invalid.");

      if (string.IsNullOrWhiteSpace(payload.TrustUkprn))
         throw new InvalidOperationException("Schema event payload trustUkprn is missing.");
      
      if (!payload.Tier.HasValue)
         throw new InvalidOperationException("Schema event payload tier is missing.");
      
      if (payload.Tier.Value != 1 && payload.Tier.Value != 3)
         throw new InvalidOperationException("Schema event payload tier is invalid.");


      return new PayloadValues(
         ApplicationId: payload.ApplicationId,
         ApplicationReference: payload.ApplicationReference,
         Urn: urn,
         TrustUkprn: payload.TrustUkprn,
         Tier: payload.Tier.Value,
         TypeOfSignificantChange: string.IsNullOrWhiteSpace(payload.TypeOfSignificantChange)
            ? "Hardcoded temporary value"
            : payload.TypeOfSignificantChange);
   }

   private static bool ShouldProcess(SchemaEventEnvelope message)
   {
      if (message is null)
      {
         return false;
      }

      bool messageTypeMatches = string.Equals(message.MessageType, ExpectedMessageType, StringComparison.OrdinalIgnoreCase);
      bool topicMatches = string.Equals(message.TopicName, ExpectedTopicName, StringComparison.OrdinalIgnoreCase);

      return messageTypeMatches || topicMatches;
   }

   private void SetCorrelationId(ConsumeContext context, ICorrelationContext correlationContext)
   {
      bool isInformationEnabled = logger.IsEnabled(LogLevel.Information);


        if (context.Headers.TryGetHeader("x-correlationId", out var headerValue) &&
           Guid.TryParse(Convert.ToString(headerValue), out Guid correlationId))
      {
         if (isInformationEnabled)
         {
            logger.LogInformation(
               "Using correlation ID from message headers: {CorrelationId}",
               correlationId);
         }
      }
      else if (context.MessageId.HasValue)
      {
         correlationId = context.MessageId.Value;

         if (isInformationEnabled)
         {
            logger.LogInformation(
               "Using MassTransit MessageId as correlation ID: {CorrelationId}",
               correlationId);
         }
      }
      else
      {
         correlationId = Guid.NewGuid();
         logger.LogWarning(
            "No correlation ID found in message. Generated new correlation ID: {CorrelationId}",
            correlationId);
      }

      correlationContext.SetContext(correlationId);

      if (isInformationEnabled)
      {
         logger.LogInformation(
            "Correlation ID set for consumer processing: {CorrelationId}",
            correlationId);
      }
   }
}
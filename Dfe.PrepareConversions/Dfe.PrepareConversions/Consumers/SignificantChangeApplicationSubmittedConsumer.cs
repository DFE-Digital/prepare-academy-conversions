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
            SourceMessageSchemaVersion = NullIfWhiteSpace(message.Version),
            SubmittedByUserId = message.Metadata?.SubmittedByUserId,
            SubmittedByEmail = NullIfWhiteSpace(message.Metadata?.SubmittedByEmail),
            SubmittedByFullName = NullIfWhiteSpace(message.Metadata?.SubmittedByFullName),
            SubmittedOn = message.Metadata?.SubmittedOn,
            SignificantChangeDate = message.Payload?.SignificantChangeDate,
            SignificantChangeAlreadyMade = message.Payload?.SignificantChangeAlreadyMade,
            RequestAdmissionsVariation = message.Payload?.RequestAdmissionsVariation,
            ProposedAdmissionsChanges = NormalizeOptionalNarrative(message.Payload?.ProposedAdmissionsChanges),
            DraftAdmissionsArrangementsFileIds = message.Payload?.DraftAdmissionsArrangementsFileIds,
            NewSixthFormWithoutExternalPan = message.Payload?.NewSixthFormWithoutExternalPan,
            ThreeWeekConsultationCompleted = message.Payload?.ThreeWeekConsultationCompleted,
            ConsultationStartDate = message.Payload?.ConsultationStartDate,
            ConsultationEndDate = message.Payload?.ConsultationEndDate,
            ConsultationOutcomesSummary = NormalizeOptionalNarrative(message.Payload?.ConsultationOutcomesSummary),
            ConsultationEvidenceFileIds = message.Payload?.ConsultationEvidenceFileIds,
            LocalAuthorityRaisedAnyObjections = message.Payload?.LocalAuthorityRaisedAnyObjections,
            LocalAuthorityObjections = NormalizeOptionalNarrative(message.Payload?.LocalAuthorityObjections),
            NoLocalAuthorityObjectionsEvidenceFileIds = message.Payload?.NoLocalAuthorityObjectionsEvidenceFileIds,
            ReligiousBodyConsentRequired = message.Payload?.ReligiousBodyConsentRequired,
            ReligiousBodyConsentSecured = message.Payload?.ReligiousBodyConsentSecured,
            ReligiousBodyConsentSecuredEvidenceFileIds = message.Payload?.ReligiousBodyConsentSecuredEvidenceFileIds,
            ReligiousBodyConsentNotSecuredReason = NormalizeOptionalNarrative(message.Payload?.ReligiousBodyConsentNotSecuredReason),
            RemovingSixthForm = NormalizeOptionalNarrative(message.Payload?.RemovingSixthForm),
            SpecialistBaseParentalEngagement = NormalizeOptionalNarrative(message.Payload?.SpecialistBaseParentalEngagement),
            InspectionInLastTwoMonths = message.Payload?.InspectionInLastTwoMonths,
            OfstedOutcomeIfKnown = NormalizeOptionalNarrative(message.Payload?.OfstedOutcomeIfKnown),
            ChangeImpactSenProvision = message.Payload?.ChangeImpactSenProvision,
            SenProvision = NormalizeOptionalNarrative(message.Payload?.SenProvision),
            SignificantChangeDescriptionAndRationale = NormalizeOptionalNarrative(message.Payload?.SignificantChangeDescriptionAndRationale),
            SpecialistBaseCurriculumOffer = NormalizeOptionalNarrative(message.Payload?.SpecialistBaseCurriculumOffer),
            SpecialistBasePupilOutcomesAndProgress = NormalizeOptionalNarrative(message.Payload?.SpecialistBasePupilOutcomesAndProgress),
            LocalAreaSendPlanIntegration = NormalizeOptionalNarrative(message.Payload?.LocalAreaSendPlanIntegration),
            SatelliteSiteChangeType = NullIfWhiteSpace(message.Payload?.SatelliteSiteChangeType),
            SatelliteSiteUse = NormalizeOptionalNarrative(message.Payload?.SatelliteSiteUse),
            SatelliteSiteAdmissionChangesReason = NormalizeOptionalNarrative(message.Payload?.SatelliteSiteAdmissionChangesReason),
            SatelliteSitePupilMovementReason = NormalizeOptionalNarrative(message.Payload?.SatelliteSitePupilMovementReason),
            SatelliteSiteFacilitiesUse = NormalizeOptionalNarrative(message.Payload?.SatelliteSiteFacilitiesUse),
            SatelliteSiteAccessibilityReason = NormalizeOptionalNarrative(message.Payload?.SatelliteSiteAccessibilityReason),
            SatelliteSiteCapacityReason = NormalizeOptionalNarrative(message.Payload?.SatelliteSiteCapacityReason),
            SatelliteSiteCurriculumSuitabilityReason = NormalizeOptionalNarrative(message.Payload?.SatelliteSiteCurriculumSuitabilityReason),
            GovernanceAndLeadership = NormalizeOptionalNarrative(message.Payload?.GovernanceAndLeadership),
            SatelliteSiteUsedForSpecialSchoolProvision = message.Payload?.SatelliteSiteUsedForSpecialSchoolProvision,
            SatelliteSiteProvisionManagement = NormalizeOptionalNarrative(message.Payload?.SatelliteSiteProvisionManagement),
            SatelliteSiteSafeguardingResponsibility = NormalizeOptionalNarrative(message.Payload?.SatelliteSiteSafeguardingResponsibility),
            SatelliteSiteMainstreamSupportReason = NormalizeOptionalNarrative(message.Payload?.SatelliteSiteMainstreamSupportReason),
            SatelliteSiteAccommodationAgreementReason = NormalizeOptionalNarrative(message.Payload?.SatelliteSiteAccommodationAgreementReason),
            SatelliteSiteParentAndPupilViews = NormalizeOptionalNarrative(message.Payload?.SatelliteSiteParentAndPupilViews),
            SpecialistBaseChangeType = NullIfWhiteSpace(message.Payload?.SpecialistBaseChangeType),
            LocalAuthorityPlacements = NormalizeOptionalNarrative(message.Payload?.LocalAuthorityPlacements),
            IntegrationWithSchoolCommunity = NormalizeOptionalNarrative(message.Payload?.IntegrationWithSchoolCommunity),
            LargeSpecialistBaseJustification = NormalizeOptionalNarrative(message.Payload?.LargeSpecialistBaseJustification),
            EligibleForInterventionMeasures = message.Payload?.EligibleForInterventionMeasures,
            EligibleForInterventionMeasuresReason = NormalizeOptionalNarrative(message.Payload?.EligibleForInterventionMeasuresReason),
            ContinueMeetIndependentSchoolStandards = message.Payload?.ContinueMeetIndependentSchoolStandards,
            NotMeetIndependentSchoolStandardsReason = NormalizeOptionalNarrative(message.Payload?.NotMeetIndependentSchoolStandardsReason),
            ContinueComplyWithFireSafetyOrder = message.Payload?.ContinueComplyWithFireSafetyOrder,
            NotComplyWithFireSafetyOrderReason = NormalizeOptionalNarrative(message.Payload?.NotComplyWithFireSafetyOrderReason),
            SenMainstreamPupilPlaceChangeType = NullIfWhiteSpace(message.Payload?.SenMainstreamPupilPlaceChangeType),
            PublicSectorEqualityDutyStatement = NullIfWhiteSpace(message.Payload?.PublicSectorEqualityDutyStatement),
            PsedImpactMitigation = NormalizeOptionalNarrative(message.Payload?.PsedImpactMitigation),
            PupilEquityConsiderations = NormalizeOptionalNarrative(message.Payload?.PupilEquityConsiderations),
            LandTransactionProposalRequired = message.Payload?.LandTransactionProposalRequired,
            LandTransactionProposalSubmitted = message.Payload?.LandTransactionProposalSubmitted,
            LandTransactionProposalNotSubmittedReason = NormalizeOptionalNarrative(message.Payload?.LandTransactionProposalNotSubmittedReason),
            PlanningPermissionRequired = message.Payload?.PlanningPermissionRequired,
            PlanningPermissionObtained = message.Payload?.PlanningPermissionObtained,
            PlanningPermissionNotObtainedReason = NormalizeOptionalNarrative(message.Payload?.PlanningPermissionNotObtainedReason),
            FundingRequired = message.Payload?.FundingRequired,
            FundingSecured = message.Payload?.FundingSecured,
            FundingDetails = NormalizeOptionalNarrative(message.Payload?.FundingDetails)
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

   private static string? NormalizeOptionalNarrative(string? value)
   {
      return NullIfWhiteSpace(SignificantChangeNarrativeTextNormalizer.Normalize(value));
   }

   private static string? NullIfWhiteSpace(string? value)
   {
      return string.IsNullOrWhiteSpace(value) ? null : value;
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
         TypeOfSignificantChange: payload.TypeOfSignificantChange);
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
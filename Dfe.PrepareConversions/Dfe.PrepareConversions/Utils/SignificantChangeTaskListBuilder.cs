using Dfe.PrepareConversions.Models;
using Dfe.PrepareConversions.ViewModels;
using Dfe.PrepareConversions.Data.Models.SignificantChange;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Dfe.PrepareConversions.Utils;

public static class SignificantChangeTaskListBuilder
{
   private static readonly IReadOnlyList<SignificantChangeTaskSectionDefinition> TaskSections =
   [
      KeyProjectsDatesSection(1),
      AdmissionsVariationSection(2),
      ConsultationDetailsSection(3),
      AcademyPerformanceSection(4),
      SenConsiderationsSection(5),
      PublicSectorEqualityDutySection(6),
      LandTransactionAndPlanningPermissionSection(7),
      FinancialDetailsSection(8),
      HighQualityTrustFrameworkSection(9),
      RecommendationOnHowToProceedSection(10),
   ];

   private static SignificantChangeTaskSectionDefinition KeyProjectsDatesSection(int displayOrder)
   {
      return new SignificantChangeTaskSectionDefinition(
         "key-project-dates",
         "Key project dates",
         displayOrder,
         [
            new SignificantChangeTaskDefinition(
               "decision-and-implementation-dates",
               "Decision and implementation dates",
               1,
               Links.SignificantChange.DecisionAndImplementationDates,
               project => GetTaskStatus(project.ProjectDatesStatus))
         ]
      );
   }

   private static SignificantChangeTaskSectionDefinition AdmissionsVariationSection(int displayOrder)
   {
      return new SignificantChangeTaskSectionDefinition(
         "admissions-variation",
         "Admissions variation",
         displayOrder,
         [
            new SignificantChangeTaskDefinition(
               "admissions-variation-details",
               "Admissions variation details",
               1,
               Links.SignificantChange.AdmissionsVariationDetails,
               project => GetTaskStatus(project.AdmissionsVariationStatus))
         ]
      );
   }

   private static SignificantChangeTaskSectionDefinition ConsultationDetailsSection(int displayOrder)
   {
      return new SignificantChangeTaskSectionDefinition(
         "consultation-details",
         "Consultation details",
         displayOrder,
         [
            new SignificantChangeTaskDefinition(
               "consultation",
               "Consultation",
               1,
               Links.SignificantChange.ConsultationDuration,
               project => GetTaskStatus(project.ConsultationDurationStatus)),
            new SignificantChangeTaskDefinition(
               "local-authority-objections",
               "Local authority objections",
               2,
               Links.SignificantChange.LocalAuthorityObjections,
               project => GetTaskStatus(project.LocalAuthorityObjectionsStatus)),
            new SignificantChangeTaskDefinition(
               "other-stakeholder-engagement",
               "Other stakeholder engagement",
               4,
               Links.SignificantChange.OtherStakeholderEngagement,
               project => GetTaskStatus(project.OtherStakeholderEngagementStatus)),
            new SignificantChangeTaskDefinition(
               "religious-bodies",
               "Religious bodies",
               3,
               Links.SignificantChange.ReligiousBodyConsultation,
               project => GetTaskStatus(project.ReligiousBodyConsultationStatus))
         ]
      );
   }

   private static SignificantChangeTaskSectionDefinition AcademyPerformanceSection(int displayOrder)
   {
      return new SignificantChangeTaskSectionDefinition(
         "academy-performance",
         "Academy performance",
         displayOrder,
         [
            new SignificantChangeTaskDefinition(
               "ofsted",
               "Ofsted",
               1,
               Links.SignificantChange.OfstedInspection,
               project => GetTaskStatus(project.OfstedInspectionStatus))
         ]
      );
   }

   private static SignificantChangeTaskSectionDefinition SenConsiderationsSection(int displayOrder)
   {
      return new SignificantChangeTaskSectionDefinition(
         "sen-considerations",
         "SEN and alternative provision considerations",
         displayOrder,
         [
            new SignificantChangeTaskDefinition(
               "impact-on-sen-provision",
               "Impact on SEN provision",
               1,
               Links.SignificantChange.ImpactOnSenProvision,
               project => GetTaskStatus(project.ImpactOnSenProvisionStatus)),
            new SignificantChangeTaskDefinition(
               "local-sen-plans",
               "Local SEN plans",
               2,
               Links.SignificantChange.LocalSenPlans,
               project => GetTaskStatus(project.LocalSenPlansStatus)),
            new SignificantChangeTaskDefinition(
               "satellite-site-arrangement",
               "Satellite site arrangement",
               3,
               Links.SignificantChange.SatelliteSiteArrangement,
               project => GetTaskStatus(project.SatelliteSiteArrangementStatus)),
            new SignificantChangeTaskDefinition(
               "special-school-satellite-site-considerations",
               "Special school satellite site considerations",
               4,
               Links.SignificantChange.SpecialSchoolSatelliteConsiderations,
               project => GetTaskStatus(project.SpecialSchoolSatelliteConsiderationsStatus)),
             new SignificantChangeTaskDefinition(
               "mainstream-school-satellite-considerations",
               "Mainstream school satellite considerations",
               5,
               Links.SignificantChange.MainstreamSchoolSatelliteConsiderations,
               project => GetTaskStatus(project.MainstreamSchoolSatelliteConsiderationsStatus)),
            new SignificantChangeTaskDefinition(
               "trust-experience-and-governance",
               "Trust experience and governance",
               6,
               Links.SignificantChange.TrustExperienceAndGovernance,
               project => GetTaskStatus(project.TrustExperienceAndGovernanceStatus)),
            new SignificantChangeTaskDefinition(
               "specialist-base-considerations",
               "Specialist base considerations",
               7,
               Links.SignificantChange.SpecialistBaseConsiderations,
               project => GetTaskStatus(project.SpecialistBaseConsiderationsStatus)),
            new SignificantChangeTaskDefinition(
               "academy-performance-concerns",
               "Academy performance concerns",
               8,
               Links.SignificantChange.AcademyPerformanceConcerns,
               project => GetTaskStatus(project.AcademyPerformanceConcernsStatus))
         ]
      );
   }

   private static SignificantChangeTaskSectionDefinition PublicSectorEqualityDutySection(int displayOrder)
   {
      return new SignificantChangeTaskSectionDefinition(
         "public-sector-equality-duty",
         "Public Sector Equality Duty",
         displayOrder,
         [
            new SignificantChangeTaskDefinition(
               "public-sector-equality-duty",
               "Public Sector Equality Duty",
               1,
               Links.SignificantChange.PublicSectorEqualityDuty,
               project => GetTaskStatus(project.EqualitiesImpactAssessmentStatus))
         ]
      );
   }

   private static SignificantChangeTaskSectionDefinition LandTransactionAndPlanningPermissionSection(int displayOrder)
   {
      return new SignificantChangeTaskSectionDefinition(
         "land-transaction-application-and-planning-permission",
         "Land transaction application and planning permission",
         displayOrder,
         [
            new SignificantChangeTaskDefinition(
               "land-transaction-application",
               "Land transaction application",
               1,
               Links.SignificantChange.LandTransactionConsent,
               project => GetTaskStatus(project.LandTransactionTaskStatus)),
            new SignificantChangeTaskDefinition(
               "planning-permission",
               "Planning permission",
               2,
               Links.SignificantChange.PlanningPermission,
               project => GetTaskStatus(project.PlanningPermissionTaskStatus))
         ]
      );
   }

   private static SignificantChangeTaskSectionDefinition FinancialDetailsSection(int displayOrder)
   {
      return new SignificantChangeTaskSectionDefinition(
         "financial-details",
         "Financial details",
         displayOrder,
         [
            new SignificantChangeTaskDefinition(
               "funding",
               "Funding",
               1,
               Links.SignificantChange.Funding,
               project => GetTaskStatus(project.FundingStatus)),
            new SignificantChangeTaskDefinition(
               "fha-risks-or-issues-raised",
               "Financial Health Assessment (FHA) outcomes",
               2,
               Links.SignificantChange.FhaRisksOrIssuesRaised,
               project => GetTaskStatus(project.FHARisksOrIssuesRaisedStatus))
         ]
      );
   }

   private static SignificantChangeTaskSectionDefinition HighQualityTrustFrameworkSection(int displayOrder)
   {
      return new SignificantChangeTaskSectionDefinition(
         "high-quality-trust-framework",
         "High Quality Trust Framework",
         displayOrder,
         [
            new SignificantChangeTaskDefinition(
               "hqtf-consideration",
               "High Quality Trust Framework (HQTF) consideration",
               1,
               Links.SignificantChange.HqtfConsideration,
               project => GetTaskStatus(project.HQTFConsiderationStatus))
         ]
      );
   }

   private static SignificantChangeTaskSectionDefinition RecommendationOnHowToProceedSection(int displayOrder)
   {
      return new SignificantChangeTaskSectionDefinition(
         "clearance-and-recommendations",
         "Clearance and recommendations",
         displayOrder,
         [
            new SignificantChangeTaskDefinition(
               "significant-change-recommendation",
               "Significant change recommendation",
               1,
               Links.SignificantChange.SignificantChangeRecommendation,
               project => GetTaskStatus(project.RecommendationStatus)),
            new SignificantChangeTaskDefinition(
               "admissions-variation-recommendation",
               "Admissions variation recommendation",
               2,
               Links.SignificantChange.AdmissionsVariationRecommendation,
               project => GetTaskStatus(project.AdmissionsVariationRecommendationStatus)),
            new SignificantChangeTaskDefinition(
               "clearance-details",
               "Clearance Details",
               3,
               Links.SignificantChange.ClearanceDetails,
               project => GetTaskStatus(project.ClearanceStatus))
         ]
      );
   }

   public static SignificantChangeTaskListViewModel Build(SignificantChangeProjectViewBaseModel project)
   {
      List<SignificantChangeTaskSectionViewModel> sections = [.. TaskSections
         .OrderBy(section => section.DisplayOrder)
         .Select(section => new SignificantChangeTaskSectionViewModel
         {
            Key = section.Key,
            Title = section.Title,
            DisplayOrder = section.DisplayOrder,
            Tasks = [.. section.Tasks
               .Where(task => task.IsVisible(project))
               .OrderBy(task => task.DisplayOrder)
               .Select(task => new SignificantChangeTaskItemViewModel
               {
                  Key = task.Key,
                  Title = task.Title,
                  Page = task.Link.Page,
                  DisplayOrder = task.DisplayOrder,
                  Status = task.GetStatus(project)
               })]
         })];

      return new SignificantChangeTaskListViewModel
      {
         Sections = sections
      };
   }

   private sealed record SignificantChangeTaskSectionDefinition(
      string Key,
      string Title,
      int DisplayOrder,
      IReadOnlyList<SignificantChangeTaskDefinition> Tasks);

   private sealed record SignificantChangeTaskDefinition(
      string Key,
      string Title,
      int DisplayOrder,
      LinkItem Link,
      Func<SignificantChangeProjectViewBaseModel, TaskListItemViewModel> GetStatus)
   {
      public Func<SignificantChangeProjectViewBaseModel, bool> IsVisible { get; init; } = _ => true;
   }

    private static TaskListItemViewModel GetTaskStatus(SignificantChangeTaskStatus status)
    {
        return status switch
        {
            SignificantChangeTaskStatus.Completed => TaskListItemViewModel.Completed,
            SignificantChangeTaskStatus.InProgress => TaskListItemViewModel.InProgress,
            _ => TaskListItemViewModel.NotStarted
        };
    }
}

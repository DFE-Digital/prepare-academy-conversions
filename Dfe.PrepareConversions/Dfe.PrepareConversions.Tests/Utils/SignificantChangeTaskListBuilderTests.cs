using System;
using System.Linq;
using Dfe.PrepareConversions.Data.Models.SignificantChange;
using Dfe.PrepareConversions.Utils;
using Dfe.PrepareConversions.ViewModels;
using FluentAssertions;
using Xunit;

namespace Dfe.PrepareConversions.Tests.Utils;

public class SignificantChangeTaskListBuilderTests
{
   [Theory]
   [MemberData(nameof(StatusCases))]
   public void Build_maps_satellite_site_arrangement_status_and_display_order(
      SignificantChangeTaskStatus taskStatus, string expectedTaskStatus)
   {
      var project = BuildProject(p => p.SatelliteSiteArrangementStatus = taskStatus);
      var result = SignificantChangeTaskListBuilder.Build(project);
      var section = Assert.Single(result.Sections, s => s.Key == "sen-considerations");
      var task = Assert.Single(section.Tasks, t => t.Key == "satellite-site-arrangement");

      Assert.Equal(3, task.DisplayOrder);
      Assert.Equal("Satellite site arrangement", task.Title);
      Assert.Equal(Dfe.PrepareConversions.Models.Links.SignificantChange.SatelliteSiteArrangement.Page, task.Page);
      Assert.Equal(expectedTaskStatus, task.Status.Status);
   }

   [Theory]
   [InlineData(1, "key-project-dates", "Key project dates", new[] { "decision-and-implementation-dates" })]
   [InlineData(2, "admissions-variation", "Admissions variation", new[] { "admissions-variation-details" })]
   [InlineData(3, "consultation-details", "Consultation details", new[] { "consultation", "local-authority-objections", "religious-bodies", "other-stakeholder-engagement" })]
   [InlineData(4, "academy-performance", "Academy performance", new[] { "ofsted" })]
   [InlineData(5, "sen-considerations", "SEN and alternative provision considerations", new[] { "impact-on-sen-provision", "local-sen-plans", "satellite-site-arrangement", "special-school-satellite-site-considerations", "mainstream-school-satellite-considerations", "trust-experience-and-governance", "specialist-base-considerations", "academy-performance-concerns" })]
   [InlineData(6, "public-sector-equality-duty", "Public Sector Equality Duty", new[] { "public-sector-equality-duty" })]
   [InlineData(7, "land-transaction-application-and-planning-permission", "Land transaction application and planning permission", new[] {"land-transaction-application", "planning-permission" })]
   [InlineData(8, "financial-details", "Financial details", new[] { "funding", "fha-risks-or-issues-raised" })]
   [InlineData(9, "high-quality-trust-framework", "High Quality Trust Framework", new[] { "hqtf-consideration" })]
   [InlineData(10, "clearance-and-recommendations", "Clearance and recommendations", new[] { "significant-change-recommendation", "admissions-variation-recommendation", "clearance-details" })]
   public void Build_includes_ordered_sections_and_tasks_when_supplied(int sectionDisplayOrder, string sectionKey, string sectionTitle, string[] taskKeys)
   {
      const int expectedSectionCount = 10;

      SignificantChangeProjectViewBaseModel project = BuildProject();
      SignificantChangeTaskListViewModel result = SignificantChangeTaskListBuilder.Build(project);

      Assert.Equal(expectedSectionCount, result.Sections.Count);

      var section = Assert.Single(result.Sections, s => s.Key == sectionKey);

      Assert.Equal(sectionDisplayOrder, section.DisplayOrder);
      Assert.Equal(sectionTitle, section.Title);

      var tasks = section.Tasks;

      Assert.Equal(taskKeys.Length, tasks.Count);
      Assert.Equal(taskKeys, tasks.OrderBy(t => t.DisplayOrder).Select(t => t.Key).ToArray());
   }

   public static TheoryData<SignificantChangeTaskStatus, string> StatusCases =>
      new()
      {
         { SignificantChangeTaskStatus.Completed, TaskListItemViewModel.Completed.Status },
         { SignificantChangeTaskStatus.InProgress, TaskListItemViewModel.InProgress.Status },
         { SignificantChangeTaskStatus.NotStarted, TaskListItemViewModel.NotStarted.Status },
         { default, TaskListItemViewModel.NotStarted.Status }
      };

   [Theory]
   [MemberData(nameof(StatusCases))]
   public void Build_maps_mainstream_satellite_status_and_order(SignificantChangeTaskStatus taskStatus, string expectedTaskStatus)
   {
      var project = BuildProject(p => p.MainstreamSchoolSatelliteConsiderationsStatus = taskStatus);
      var result = SignificantChangeTaskListBuilder.Build(project);
      var section = Assert.Single(result.Sections, s => s.Key == "sen-considerations");
      var task = Assert.Single(section.Tasks, t => t.Key == "mainstream-school-satellite-considerations");

      Assert.Equal(5, task.DisplayOrder);
      Assert.Equal("Mainstream school satellite considerations", task.Title);
      task.Status.Status.Should().Be(expectedTaskStatus);
   }

   [Fact]
   public void Build_maps_specialist_base_considerations_status_and_order()
   {
      var project = BuildProject(p => p.SpecialistBaseConsiderationsStatus = SignificantChangeTaskStatus.InProgress);
      var result = SignificantChangeTaskListBuilder.Build(project);
      var section = Assert.Single(result.Sections, s => s.Key == "sen-considerations");
      var task = Assert.Single(section.Tasks, t => t.Key == "specialist-base-considerations");

      Assert.Equal(7, task.DisplayOrder);
      Assert.Equal("Specialist base considerations", task.Title);
      Assert.Equal(Dfe.PrepareConversions.Models.Links.SignificantChange.SpecialistBaseConsiderations.Page, task.Page);
      task.Status.Status.Should().Be(TaskListItemViewModel.InProgress.Status);
   }

   [Fact]
   public void Build_maps_trust_experience_and_governance_status_and_order()
   {
      var project = BuildProject(p => p.TrustExperienceAndGovernanceStatus = SignificantChangeTaskStatus.InProgress);
      var result = SignificantChangeTaskListBuilder.Build(project);
      var section = Assert.Single(result.Sections, s => s.Key == "sen-considerations");
      var task = Assert.Single(section.Tasks, t => t.Key == "trust-experience-and-governance");

      Assert.Equal(6, task.DisplayOrder);
      Assert.Equal("Trust experience and governance", task.Title);
      task.Status.Status.Should().Be(TaskListItemViewModel.InProgress.Status);
   }

   [Theory]
   [MemberData(nameof(StatusCases))]
   public void Build_maps_impact_on_sen_provision_status_and_order(SignificantChangeTaskStatus taskStatus, string expectedTaskStatus)
   {
      var project = BuildProject(p => p.ImpactOnSenProvisionStatus = taskStatus);
      var result = SignificantChangeTaskListBuilder.Build(project);
      var section = Assert.Single(result.Sections, s => s.Key == "sen-considerations");
      var task = Assert.Single(section.Tasks, t => t.Key == "impact-on-sen-provision");

      Assert.Equal(1, task.DisplayOrder);
      Assert.Equal("Impact on SEN provision", task.Title);
      Assert.Equal(Dfe.PrepareConversions.Models.Links.SignificantChange.ImpactOnSenProvision.Page, task.Page);
      task.Status.Status.Should().Be(expectedTaskStatus);
   }

   [Theory]
   [MemberData(nameof(StatusCases))]
   public void Build_maps_consultation_status_to_task_status(SignificantChangeTaskStatus taskStatus, string expectedTaskStatus)
   {
      const string sectionKey = "consultation-details";
      const string taskKey = "consultation";

      SignificantChangeProjectViewBaseModel project = BuildProject(p => p.ConsultationDurationStatus = taskStatus);
      SignificantChangeTaskListViewModel result = SignificantChangeTaskListBuilder.Build(project);

      var section = Assert.Single(result.Sections, s => s.Key == sectionKey);
      var task = Assert.Single(section.Tasks, t => t.Key == taskKey);

      task.Status.Status.Should().Be(expectedTaskStatus);
   }

   [Theory]
   [MemberData(nameof(StatusCases))]
   public void Build_maps_other_stakeholder_engagement_status_to_task_status(SignificantChangeTaskStatus taskStatus, string expectedTaskStatus)
   {
      const string sectionKey = "consultation-details";
      const string taskKey = "other-stakeholder-engagement";
      
      SignificantChangeProjectViewBaseModel project = BuildProject(p => p.OtherStakeholderEngagementStatus = taskStatus);
      SignificantChangeTaskListViewModel result = SignificantChangeTaskListBuilder.Build(project);

      var section = Assert.Single(result.Sections, s => s.Key == sectionKey);
      var task = Assert.Single(section.Tasks, t => t.Key == taskKey);

      task.Status.Status.Should().Be(expectedTaskStatus);
   }

   [Theory]
   [MemberData(nameof(StatusCases))]
   public void Build_maps_religious_body_consultation_status_to_task_status(SignificantChangeTaskStatus taskStatus, string expectedTaskStatus)
   {
      const string sectionKey = "consultation-details";
      const string taskKey = "religious-bodies";

      SignificantChangeProjectViewBaseModel project = BuildProject(p => p.ReligiousBodyConsultationStatus = taskStatus);
      SignificantChangeTaskListViewModel result = SignificantChangeTaskListBuilder.Build(project);

      var section = Assert.Single(result.Sections, s => s.Key == sectionKey);
      var task = Assert.Single(section.Tasks, t => t.Key == taskKey);

      task.Status.Status.Should().Be(expectedTaskStatus);
   }

   [Theory]
   [MemberData(nameof(StatusCases))]
   public void Build_maps_decision_and_implementation_dates_status_to_task_status(SignificantChangeTaskStatus taskStatus, string expectedTaskStatus)
   {
      const string sectionKey = "key-project-dates";
      const string taskKey = "decision-and-implementation-dates";

      SignificantChangeProjectViewBaseModel project = BuildProject(p => p.ProjectDatesStatus = taskStatus);
      SignificantChangeTaskListViewModel result = SignificantChangeTaskListBuilder.Build(project);

      var section = Assert.Single(result.Sections, s => s.Key == sectionKey);
      var task = Assert.Single(section.Tasks, t => t.Key == taskKey);

      task.Status.Status.Should().Be(expectedTaskStatus);
   }

   [Theory]
   [MemberData(nameof(StatusCases))]
   public void Build_maps_public_sector_equality_duty_status_to_task_status(SignificantChangeTaskStatus taskStatus, string expectedTaskStatus)
   {
      const string sectionKey = "public-sector-equality-duty";
      const string taskKey = "public-sector-equality-duty";

      SignificantChangeProjectViewBaseModel project = BuildProject(p => p.EqualitiesImpactAssessmentStatus = taskStatus);
      SignificantChangeTaskListViewModel result = SignificantChangeTaskListBuilder.Build(project);

      var section = Assert.Single(result.Sections, s => s.Key == sectionKey);
      var task = Assert.Single(section.Tasks, t => t.Key == taskKey);

      task.Status.Status.Should().Be(expectedTaskStatus);
   }

   [Theory]
   [MemberData(nameof(StatusCases))]
   public void Build_maps_planning_permission_status_to_task_status(SignificantChangeTaskStatus taskStatus, string expectedTaskStatus)
   {
      const string sectionKey = "land-transaction-application-and-planning-permission";
      const string taskKey = "planning-permission";

      SignificantChangeProjectViewBaseModel project = BuildProject(p => p.PlanningPermissionTaskStatus = taskStatus);
      SignificantChangeTaskListViewModel result = SignificantChangeTaskListBuilder.Build(project);

      var section = Assert.Single(result.Sections, s => s.Key == sectionKey);
      var task = Assert.Single(section.Tasks, t => t.Key == taskKey);

      task.Status.Status.Should().Be(expectedTaskStatus);
   }

   [Theory]
   [MemberData(nameof(StatusCases))]
   public void Build_maps_land_transaction_status_to_task_status(SignificantChangeTaskStatus taskStatus, string expectedTaskStatus)
   {
      const string sectionKey = "land-transaction-application-and-planning-permission";
      const string taskKey = "land-transaction-application";

      SignificantChangeProjectViewBaseModel project = BuildProject(p => p.LandTransactionTaskStatus = taskStatus);
      SignificantChangeTaskListViewModel result = SignificantChangeTaskListBuilder.Build(project);

      var section = Assert.Single(result.Sections, s => s.Key == sectionKey);
      var task = Assert.Single(section.Tasks, t => t.Key == taskKey);

      task.Status.Status.Should().Be(expectedTaskStatus);
   }

   [Theory]
   [MemberData(nameof(StatusCases))]
   public void Build_maps_ofsted_inspection_status_to_task_status(SignificantChangeTaskStatus taskStatus, string expectedTaskStatus)
   {
      const string sectionKey = "academy-performance";
      const string taskKey = "ofsted";

      SignificantChangeProjectViewBaseModel project = BuildProject(p => p.OfstedInspectionStatus = taskStatus);
      SignificantChangeTaskListViewModel result = SignificantChangeTaskListBuilder.Build(project);

      var section = Assert.Single(result.Sections, s => s.Key == sectionKey);
      var task = Assert.Single(section.Tasks, t => t.Key == taskKey);

      task.Status.Status.Should().Be(expectedTaskStatus);
   }

   [Theory]
   [MemberData(nameof(StatusCases))]
   public void Build_maps_funding_status_to_task_status(SignificantChangeTaskStatus taskStatus, string expectedTaskStatus)
   {
      const string sectionKey = "financial-details";
      const string taskKey = "funding";

      SignificantChangeProjectViewBaseModel project = BuildProject(p => p.FundingStatus = taskStatus);
      SignificantChangeTaskListViewModel result = SignificantChangeTaskListBuilder.Build(project);

      var section = Assert.Single(result.Sections, s => s.Key == sectionKey);
      var task = Assert.Single(section.Tasks, t => t.Key == taskKey);

      task.Status.Status.Should().Be(expectedTaskStatus);
   }

   [Theory]
   [MemberData(nameof(StatusCases))]
   public void Build_maps_fha_risks_or_issues_raised_status_to_task_status(SignificantChangeTaskStatus taskStatus, string expectedTaskStatus)
   {
      const string sectionKey = "financial-details";
      const string taskKey = "fha-risks-or-issues-raised";

      SignificantChangeProjectViewBaseModel project = BuildProject(p => p.FHARisksOrIssuesRaisedStatus = taskStatus);
      SignificantChangeTaskListViewModel result = SignificantChangeTaskListBuilder.Build(project);

      var section = Assert.Single(result.Sections, s => s.Key == sectionKey);
      var task = Assert.Single(section.Tasks, t => t.Key == taskKey);

      task.Status.Status.Should().Be(expectedTaskStatus);
   }

   [Theory]
   [MemberData(nameof(StatusCases))]
   public void Build_maps_special_school_satellite_considerations_status_to_task_status(
      SignificantChangeTaskStatus taskStatus, string expectedTaskStatus)
   {
      const string sectionKey = "sen-considerations";
      const string taskKey = "special-school-satellite-site-considerations";

      SignificantChangeProjectViewBaseModel project = BuildProject(p => p.SpecialSchoolSatelliteConsiderationsStatus = taskStatus);
      SignificantChangeTaskListViewModel result = SignificantChangeTaskListBuilder.Build(project);

      var section = Assert.Single(result.Sections, s => s.Key == sectionKey);
      var task = Assert.Single(section.Tasks, t => t.Key == taskKey);

      task.Status.Status.Should().Be(expectedTaskStatus);
   }

   [Theory]
   [MemberData(nameof(StatusCases))]
   public void Build_maps_recommendation_status_to_task_status(SignificantChangeTaskStatus taskStatus, string expectedTaskStatus)
   {
      const string sectionKey = "clearance-and-recommendations";
      const string taskKey = "significant-change-recommendation";

      SignificantChangeProjectViewBaseModel project = BuildProject(p => p.RecommendationStatus = taskStatus);
      SignificantChangeTaskListViewModel result = SignificantChangeTaskListBuilder.Build(project);

      var section = Assert.Single(result.Sections, s => s.Key == sectionKey);
      var task = Assert.Single(section.Tasks, t => t.Key == taskKey);

      task.Status.Status.Should().Be(expectedTaskStatus);
   }

   [Theory]
   [MemberData(nameof(StatusCases))]
   public void Build_maps_hqtf_consideration_status_to_task_status(SignificantChangeTaskStatus taskStatus, string expectedTaskStatus)
   {
      const string sectionKey = "high-quality-trust-framework";
      const string taskKey = "hqtf-consideration";

      SignificantChangeProjectViewBaseModel project = BuildProject(p => p.HQTFConsiderationStatus = taskStatus);
      SignificantChangeTaskListViewModel result = SignificantChangeTaskListBuilder.Build(project);

      var section = Assert.Single(result.Sections, s => s.Key == sectionKey);
      var task = Assert.Single(section.Tasks, t => t.Key == taskKey);

      task.Status.Status.Should().Be(expectedTaskStatus);
   }

   [Theory]
   [MemberData(nameof(StatusCases))]
   public void Build_maps_admissions_variations_recommendation_status_to_task_status(SignificantChangeTaskStatus taskStatus, string expectedTaskStatus)
   {
      const string sectionKey = "clearance-and-recommendations";
      const string taskKey = "admissions-variation-recommendation";

      SignificantChangeProjectViewBaseModel project = BuildProject(p => p.AdmissionsVariationRecommendationStatus = taskStatus);
      SignificantChangeTaskListViewModel result = SignificantChangeTaskListBuilder.Build(project);

      var section = Assert.Single(result.Sections, s => s.Key == sectionKey);
      var task = Assert.Single(section.Tasks, t => t.Key == taskKey);

      task.Status.Status.Should().Be(expectedTaskStatus);
   }

   [Theory]
   [MemberData(nameof(StatusCases))]
   public void Build_maps_clearance_status_to_task_status(SignificantChangeTaskStatus taskStatus, string expectedTaskStatus)
   {
      const string sectionKey = "clearance-and-recommendations";
      const string taskKey = "clearance-details";

      SignificantChangeProjectViewBaseModel project = BuildProject(p => p.ClearanceStatus = taskStatus);
      SignificantChangeTaskListViewModel result = SignificantChangeTaskListBuilder.Build(project);

      var section = Assert.Single(result.Sections, s => s.Key == sectionKey);
      var task = Assert.Single(section.Tasks, t => t.Key == taskKey);

      task.Status.Status.Should().Be(expectedTaskStatus);
   }

   private static SignificantChangeProjectViewBaseModel BuildProject(Action<SignificantChangeProjectViewBaseModel> configure = null)
   {
      SignificantChangeProjectViewBaseModel project = new()
      {
         Id = 1,
         Urn = 10000001,
         SchoolName = "Test school",
         Tier = 1,
         TrustName = "Test trust",
         TrustUkprn = "12345678",
         TypeOfSignificantChange = "Route A",
         Status = "Pre decision",
         StatusColour = "yellow"
      };

      configure?.Invoke(project);

      return project;
   }
}

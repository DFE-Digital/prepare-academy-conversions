using Dfe.PrepareConversions.Data.Features;
using Dfe.PrepareConversions.Data.Models;
using Dfe.PrepareConversions.Data.Models.SignificantChange;
using FluentAssertions;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace Dfe.PrepareConversions.Tests.Pages.SignificantChange.TaskList;

public class SignificantChangeTaskListIntegrationTests(IntegrationTestingWebApplicationFactory factory)
   : BaseIntegrationTests(factory)
{
   [Fact]
   public async Task Should_display_significant_change_project_header_and_submenu_details()
   {
      SignificantChangeProjectResponse project = BuildProject(
         id: 101,
         status: "approved with conditions",
         assignedUser: new User("user-id", "assigned.user@test.local", "Assigned User"));

      _factory.AddGetWithJsonResponse(string.Format(PathFor.GetSignificantChangeProjectById, project.Id), project);

      await OpenAndConfirmPathAsync($"/significant-change/task-list/{project.Id}");

      Document.QuerySelector(".govuk-caption-xl")?.TextContent.Should().Contain($"URN: {project.Urn}");
      Document.QuerySelector("h1[data-cy='select-heading']")?.TextContent.Should().Contain(project.SchoolName);
      Document.QuerySelectorAll("p.govuk-body")
         .FirstOrDefault(p => p.TextContent != null && p.TextContent.Contains("Route:"))?.TextContent
         .Should().Contain(project.TypeOfSignificantChange);

      Document.QuerySelector("strong[data-id='assigned-user']")?.TextContent.Should().Contain("Assigned User");

      var statusTag = Document.QuerySelector($"#project-status-{project.Id}");
      statusTag.Should().NotBeNull();
      statusTag.TextContent.Should().Contain("Approved with conditions");
      statusTag.ClassName.Should().Contain("govuk-tag--green");

      var projectDetailsLink = Document.QuerySelectorAll("a")
         .SingleOrDefault(a => a.TextContent != null && a.TextContent.Contains("Project details"));

      projectDetailsLink.Should().NotBeNull();
      projectDetailsLink.GetAttribute("href").Should().Contain($"/significant-change/task-list/{project.Id}");
   }

   [Fact]
   public async Task Should_display_empty_project_owner_when_assigned_user_is_missing()
   {
      SignificantChangeProjectResponse project = BuildProject(
         id: 102,
         status: "pre decision",
         assignedUser: null);

      _factory.AddGetWithJsonResponse(string.Format(PathFor.GetSignificantChangeProjectById, project.Id), project);

      await OpenAndConfirmPathAsync($"/significant-change/task-list/{project.Id}");

      Document.QuerySelector("span[data-id='assigned-user']")?.TextContent.Should().Contain("Empty");

      var statusTag = Document.QuerySelector($"#project-status-{project.Id}");
      statusTag.Should().NotBeNull();
      statusTag.TextContent.Should().Contain("Pre decision");
      statusTag.ClassName.Should().Contain("govuk-tag--yellow");
   }

   [Fact]
   public async Task Should_render_ordered_task_sections_and_links()
   {
      SignificantChangeProjectResponse project = BuildProject(
         id: 103,
         status: "pre decision",
         assignedUser: null);

      _factory.AddGetWithJsonResponse(string.Format(PathFor.GetSignificantChangeProjectById, project.Id), project);

      await OpenAndConfirmPathAsync($"/significant-change/task-list/{project.Id}");

      Document.QuerySelectorAll("h3.app-task-list__section").Select(x => x.TextContent.Trim())
         .Should().Equal(
            "Key project dates",
            "Admissions variation",
            "Consultation details",
            "Academy performance",
            "SEN and alternative provision considerations",
            "Public Sector Equality Duty",
            "Land transaction application and planning permission",
            "Financial details",
            "High Quality Trust Framework",
            "Clearance and recommendations");

      var consultationLink = Document.QuerySelectorAll("a")
         .SingleOrDefault(a => a.TextContent != null && a.TextContent.Trim() == "Consultation");

      consultationLink.Should().NotBeNull();
      consultationLink.GetAttribute("href").Should().Contain($"/significant-change/task-list/{project.Id}/consultation");

      var engagementLink = Document.QuerySelectorAll("a")
         .SingleOrDefault(a => a.TextContent != null && a.TextContent.Contains("Other stakeholder engagement"));

      engagementLink.Should().NotBeNull();
      engagementLink.GetAttribute("href").Should().Contain($"/significant-change/task-list/{project.Id}/other-stakeholder-engagement");

      var religiousBodyConsultationLink = Document.QuerySelectorAll("a")
         .SingleOrDefault(a => a.TextContent != null && a.TextContent.Contains("Religious bodies"));

      religiousBodyConsultationLink.Should().NotBeNull();
      religiousBodyConsultationLink.GetAttribute("href").Should().Contain($"/significant-change/task-list/{project.Id}/religious-bodies");

      var planningPermissionLink = Document.QuerySelectorAll("a")
         .SingleOrDefault(a => a.TextContent != null && a.TextContent.Contains("Planning permission"));

      planningPermissionLink.Should().NotBeNull();
      planningPermissionLink.GetAttribute("href").Should().Contain($"/significant-change/task-list/{project.Id}/planning-permission");
      
      var decisionAndImplementationDates = Document.QuerySelectorAll("a")
         .SingleOrDefault(a => a.TextContent != null && a.TextContent.Contains("Decision and implementation dates"));
      decisionAndImplementationDates.Should().NotBeNull();
      decisionAndImplementationDates.GetAttribute("href").Should().Contain($"/significant-change/task-list/{project.Id}/decision-and-implementation-dates");

      var ofstedLink = Document.QuerySelectorAll("a")
         .SingleOrDefault(a => a.TextContent != null && a.TextContent.Trim() == "Ofsted");

      ofstedLink.Should().NotBeNull();
      ofstedLink.GetAttribute("href").Should().Contain($"/significant-change/task-list/{project.Id}/ofsted");
      Document.QuerySelector("#task-status-ofsted")!.TextContent.Should().Contain("Not started");

      var publicSectorEqualityDutyLink = Document.QuerySelectorAll("a")
         .SingleOrDefault(a => a.TextContent != null && a.TextContent.Contains("Public Sector Equality Duty"));

      publicSectorEqualityDutyLink.Should().NotBeNull();
      publicSectorEqualityDutyLink!.GetAttribute("href").Should().Contain($"/significant-change/task-list/{project.Id}/public-sector-equality-duty");

      var localAuthorityObjectionsLink = Document.QuerySelectorAll("a")
         .SingleOrDefault(a => a.TextContent != null && a.TextContent.Contains("Local authority objections"));

      localAuthorityObjectionsLink.Should().NotBeNull();
      localAuthorityObjectionsLink!.GetAttribute("href").Should().Contain($"/significant-change/task-list/{project.Id}/local-authority-objections");

      var admissionsVariationLink = Document.QuerySelectorAll("a")
         .SingleOrDefault(a => a.TextContent != null && a.TextContent.Contains("Admissions variation details"));

      admissionsVariationLink.Should().NotBeNull();
      admissionsVariationLink.GetAttribute("href").Should()
         .Contain($"/significant-change/task-list/{project.Id}/admissions-variation-details");
      Document.QuerySelector("#task-status-admissions-variation-details")?.TextContent
         .Should().Contain("Not started");

      var landTransactionLink = Document.QuerySelectorAll("a")
         .SingleOrDefault(a => a.TextContent != null && a.TextContent.Contains("Land transaction application"));

      landTransactionLink.Should().NotBeNull();
      landTransactionLink.GetAttribute("href").Should().Contain($"/significant-change/task-list/{project.Id}/land-transaction");

      Document.QuerySelectorAll("a").Any(a => a.TextContent != null && a.TextContent.Contains("Gather trust feedback"))
         .Should().BeFalse();

      Document.QuerySelectorAll("a").Any(a => a.TextContent != null && a.TextContent.Contains("Record rationale"))
         .Should().BeFalse();

      var equalityDutyStatusTag = Document.QuerySelector("#task-status-public-sector-equality-duty");
      equalityDutyStatusTag.Should().NotBeNull();
      equalityDutyStatusTag.TextContent.Should().Contain("Not started");

      var consultationStatusTag = Document.QuerySelector("#task-status-consultation");
      consultationStatusTag.Should().NotBeNull();
      consultationStatusTag.TextContent.Should().Contain("Not started");

      var engagementStatusTag = Document.QuerySelector("#task-status-other-stakeholder-engagement");
      engagementStatusTag.Should().NotBeNull();
      engagementStatusTag.TextContent.Should().Contain("Not started");

      var religiousBodyStatusTag = Document.QuerySelector("#task-status-religious-bodies");
      religiousBodyStatusTag.Should().NotBeNull();
      religiousBodyStatusTag.TextContent.Should().Contain("Not started");

      var fundingStatusTag = Document.QuerySelector("#task-status-funding");
      fundingStatusTag.Should().NotBeNull();
      fundingStatusTag.TextContent.Should().Contain("Not started");

      var localAuthorityObjectionsStatusTag = Document.QuerySelector("#task-status-local-authority-objections");
      localAuthorityObjectionsStatusTag.Should().NotBeNull();
      localAuthorityObjectionsStatusTag.TextContent.Should().Contain("Not started");

      var landTransactionStatusTag = Document.QuerySelector("#task-status-land-transaction-application");
      landTransactionStatusTag.Should().NotBeNull();
      landTransactionStatusTag.TextContent.Should().Contain("Not started");

      var fhaRisksOrIssuesRaisedLink = Document.QuerySelectorAll("a")
         .SingleOrDefault(a => a.TextContent != null && a.TextContent.Contains("Financial Health Assessment (FHA) outcomes"));

      fhaRisksOrIssuesRaisedLink.Should().NotBeNull();
      fhaRisksOrIssuesRaisedLink.GetAttribute("href").Should().Contain($"/significant-change/task-list/{project.Id}/fha-risks-or-issues-raised");

      var fhaRisksOrIssuesRaisedStatusTag = Document.QuerySelector("#task-status-fha-risks-or-issues-raised");
      fhaRisksOrIssuesRaisedStatusTag.Should().NotBeNull();
      fhaRisksOrIssuesRaisedStatusTag.TextContent.Should().Contain("Not started");

      var recommendationLink = Document.QuerySelectorAll("a")
         .SingleOrDefault(a => a.TextContent != null && a.TextContent.Contains("Admissions variation recommendation"));

      recommendationLink.Should().NotBeNull();
      recommendationLink.GetAttribute("href").Should().Contain($"/significant-change/task-list/{project.Id}/admissions-variation-recommendation");

      Document.QuerySelector("#task-status-admissions-variation-recommendation").TextContent.Should().Contain("Not started");
      var recommendationStatusTag = Document.QuerySelector("#task-status-significant-change-recommendation");
      recommendationStatusTag.Should().NotBeNull();
      recommendationStatusTag.TextContent.Should().Contain("Not started");
      var hqtfConsiderationLink = Document.QuerySelectorAll("a")
         .SingleOrDefault(a => a.TextContent != null && a.TextContent.Contains("High Quality Trust Framework (HQTF) consideration"));

      hqtfConsiderationLink.Should().NotBeNull();
      hqtfConsiderationLink!.GetAttribute("href").Should().Contain($"/significant-change/task-list/{project.Id}/hqtf-consideration");

      var hqtfConsiderationStatusTag = Document.QuerySelector("#task-status-hqtf-consideration");
      hqtfConsiderationStatusTag.Should().NotBeNull();
      hqtfConsiderationStatusTag!.TextContent.Should().Contain("Not started");
   }

   [Fact]
   public async Task Should_show_other_stakeholder_engagement_task_as_completed_when_status_is_completed()
   {
      SignificantChangeProjectResponse project = BuildProject(
         id: 104,
         status: "pre decision",
         assignedUser: null,
         route: "Route B",
         otherStakeholderEngagementStatus: SignificantChangeTaskStatus.Completed);

      _factory.AddGetWithJsonResponse(string.Format(PathFor.GetSignificantChangeProjectById, project.Id), project);

      await OpenAndConfirmPathAsync($"/significant-change/task-list/{project.Id}");

      var statusTag = Document.QuerySelector("#task-status-other-stakeholder-engagement");
      statusTag.Should().NotBeNull();
      statusTag.TextContent.Should().Contain("Completed");
   }

   [Fact]
   public async Task Should_show_admissions_variation_recommendation_task_as_completed_when_status_is_completed()
   {
      SignificantChangeProjectResponse project = BuildProject(
         id: 106,
         status: "pre decision",
         assignedUser: null,
         admissionsVariationRecommendationStatus: SignificantChangeTaskStatus.Completed);

      _factory.AddGetWithJsonResponse(string.Format(PathFor.GetSignificantChangeProjectById, project.Id), project);

      await OpenAndConfirmPathAsync($"/significant-change/task-list/{project.Id}");

      var statusTag = Document.QuerySelector("#task-status-admissions-variation-recommendation");
      statusTag.Should().NotBeNull();
      statusTag.TextContent.Should().Contain("Completed");
   }

   private static SignificantChangeProjectResponse BuildProject(
      int id,
      string status,
      User assignedUser,
      string route = "Route A",
      SignificantChangeTaskStatus otherStakeholderEngagementStatus = SignificantChangeTaskStatus.NotStarted,
      SignificantChangeTaskStatus admissionsVariationRecommendationStatus = SignificantChangeTaskStatus.NotStarted)
   {
      return new SignificantChangeProjectResponse
      {
         Id = id,
         Urn = 10000000 + id,
         SchoolName = $"Significant change school {id}",
         Tier = 1,
         TrustName = "Example Trust",
         TrustUkprn = "12345678",
         AssignedUser = assignedUser,
         TypeOfSignificantChange = route,
         ApplicationId = "ID_APP_123",
         ApplicationReference = "APP_REF_123",
         Status = status,
         LocalAuthorityName = "Test local authority",
         OtherStakeholderEngagement = new SignificantChangeOtherStakeholderEngagementResponse
         {
            Status = otherStakeholderEngagementStatus
         },
         ReligiousBodyConsultation = new SignificantChangeReligiousBodyConsultationResponse
         {
            Status = SignificantChangeTaskStatus.NotStarted
         },
         ConsultationDuration = new SignificantChangeConsultationDurationResponse
         {
            Status = SignificantChangeTaskStatus.NotStarted
         },
         LocalAuthorityObjections = new SignificantChangeLocalAuthorityObjectionsResponse
         {
            Status = SignificantChangeTaskStatus.NotStarted
         },
         AdmissionsVariationRecommendation = new SignificantChangeAdmissionsVariationRecommendationResponse
         {
            Status = admissionsVariationRecommendationStatus,
            AdmissionsVariationRecommendationAnswer = AdmissionsVariationRecommendationAnswer.Approve
         }
      };
   }
}
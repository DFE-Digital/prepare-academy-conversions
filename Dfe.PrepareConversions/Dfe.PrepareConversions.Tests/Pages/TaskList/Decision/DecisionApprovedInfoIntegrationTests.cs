using AngleSharp.Dom;
using AngleSharp.Html.Dom;
using Dfe.PrepareConversions.Data.Models;
using Dfe.PrepareConversions.Data.Models.AdvisoryBoardDecision;
using FluentAssertions;
using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace Dfe.PrepareConversions.Tests.Pages.TaskList.Decision;

public class DecisionApprovedInfoIntegrationTests(IntegrationTestingWebApplicationFactory factory)
   : BaseIntegrationTests(factory)
{
   private const string CompleteHandoverLinkTemplate =
      "https://test.complete.education.gov.uk/project-handover/{0}";

   private static string ExpectedCompleteHandoverUrl(int projectId) =>
      string.Format(CompleteHandoverLinkTemplate, projectId);

   private IHtmlAnchorElement OpenInCompleteButton =>
      Document.QuerySelector<IHtmlAnchorElement>("[data-cy='open-in-compelete-btn']");

   private IHtmlAnchorElement AddHandoverDetailsLink =>
      Document.QuerySelectorAll<IHtmlAnchorElement>("a.govuk-link")
         .Single(a => a.TextContent.Trim().Equals("add handover details", StringComparison.OrdinalIgnoreCase));

   [Fact]
   public async Task Should_point_complete_handover_links_at_project_id()
   {
      AcademyConversionProject project = AddGetProject();

      _factory.AddGetWithJsonResponse(
         $"/conversion-project/advisory-board-decision/{project.Id}",
         new AdvisoryBoardDecision { Decision = AdvisoryBoardDecisions.Approved });

      string expectedUrl = ExpectedCompleteHandoverUrl(project.Id);

      await OpenAndConfirmPathAsync($"/task-list/{project.Id}/decision/approved-info");

      OpenInCompleteButton.Should().NotBeNull();
      OpenInCompleteButton!.Href.Should().Be(expectedUrl);

      AddHandoverDetailsLink.Should().NotBeNull();
      AddHandoverDetailsLink!.Href.Should().Be(expectedUrl);
   }

   [Fact]
   public async Task Should_inject_different_project_ids_into_complete_handover_links()
   {
      AcademyConversionProject first = AddGetProject();
      AcademyConversionProject second = AddGetProject();

      _factory.AddGetWithJsonResponse(
         $"/conversion-project/advisory-board-decision/{first.Id}",
         new AdvisoryBoardDecision { Decision = AdvisoryBoardDecisions.Approved });
      _factory.AddGetWithJsonResponse(
         $"/conversion-project/advisory-board-decision/{second.Id}",
         new AdvisoryBoardDecision { Decision = AdvisoryBoardDecisions.Approved });

      await OpenAndConfirmPathAsync($"/task-list/{first.Id}/decision/approved-info");
      OpenInCompleteButton!.Href.Should().Be(ExpectedCompleteHandoverUrl(first.Id));

      await OpenAndConfirmPathAsync($"/task-list/{second.Id}/decision/approved-info");
      OpenInCompleteButton!.Href.Should().Be(ExpectedCompleteHandoverUrl(second.Id));
   }
}
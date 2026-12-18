using AngleSharp.Dom;
using AngleSharp.Html.Dom;
using FluentAssertions;
using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace Dfe.PrepareConversions.Tests.Pages.TaskList.Decision;

public class TransfersDecisionApprovedInfoIntegrationTests(IntegrationTestingWebApplicationFactory factory)
   : BaseIntegrationTests(factory)
{
   private const string CompleteHandoverLinkTemplate =
      "https://test.complete.education.gov.uk/project-handover/{0}";

   private const string TransferUrn = "1234";

   private static string ExpectedCompleteHandoverUrl(int projectId) =>
      string.Format(CompleteHandoverLinkTemplate, projectId);

   private IHtmlAnchorElement OpenInCompleteButton =>
      Document.QuerySelector<IHtmlAnchorElement>("[data-cy='open-in-compelete-btn']");

   private IHtmlAnchorElement AddHandoverDetailsLink =>
      Document.QuerySelectorAll<IHtmlAnchorElement>("a.govuk-link")
         .Single(a => a.TextContent.Trim().Equals("add handover details", StringComparison.OrdinalIgnoreCase));

   [Fact]
   public async Task Should_point_complete_handover_links_at_transfer_project_id_not_urn()
   {
      int transferProjectId = AddGetTransferProject(TransferUrn, projectId: 9001);
      string expectedUrl = ExpectedCompleteHandoverUrl(transferProjectId);

      await OpenAndConfirmPathAsync(
         $"/transfers/task-list/{TransferUrn}/decision/transfers-decision-approved-info");

      OpenInCompleteButton.Should().NotBeNull();
      OpenInCompleteButton!.Href.Should().Be(expectedUrl);
      AddHandoverDetailsLink!.Href.Should().Be(expectedUrl);
      OpenInCompleteButton!.Href.Should().NotContain(TransferUrn);
   }
}
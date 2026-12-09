using AngleSharp.Dom;
using AngleSharp.Html.Dom;
using Dfe.PrepareConversions.Data.Features;
using Dfe.PrepareConversions.Data.Models.SignificantChange;
using FluentAssertions;
using System.Threading.Tasks;
using Xunit;

namespace Dfe.PrepareConversions.Tests.Pages.SignificantChange.TaskList.Subtype;

public class SubtypeIntegrationTests(IntegrationTestingWebApplicationFactory factory)
   : BaseIntegrationTests(factory)
{
   private const int ProjectId = 718;
   private const string PagePath = "/significant-change/task-list/718/subtype";
   private const string ApiPath = "/significant-change/718/Subtype";

   [Fact]
   public async Task Should_display_title_description_and_all_small_radio_options()
   {
      StubProject();

      await OpenAndConfirmPathAsync(PagePath);

      Document.QuerySelector("h1").TextContent.Trim().Should().Be("Select subtype");
      Document.QuerySelector("#subtype-hint").TextContent.Trim().Should().Be(
         "Select a subtype that best describes the significant change");
      Document.QuerySelector(".govuk-radios--small").Should().NotBeNull();
      Document.QuerySelectorAll("input[name='Subtype']").Should().HaveCount(30);
      Document.QuerySelector("label[for='subtype-1']").TextContent.Trim().Should().Be("Adding a satellite site");
      Document.QuerySelector("label[for='subtype-30']").TextContent.Trim().Should().Be("Transfer academy to another site");
   }

   [Fact]
   public async Task Should_preselect_the_saved_subtype()
   {
      StubProject(new() { Subtype = SignificantChangeSubtype.ThreeTierToTwoTier });

      await OpenAndConfirmPathAsync(PagePath);

      Document.QuerySelector<IHtmlInputElement>("#subtype-19").IsChecked.Should().BeTrue();
   }

   [Fact]
   public async Task Should_render_error_and_not_call_api_when_nothing_selected()
   {
      StubProject();
      await OpenAndConfirmPathAsync(PagePath);

      await Document.QuerySelector<IHtmlFormElement>("form").SubmitAsync();

      Document.Url.Should().EndWith(PagePath);
      Document.QuerySelector(".govuk-error-summary").TextContent.Should().Contain("Select a subtype");
      Document.QuerySelector("#Subtype-error").TextContent.Should().Contain("Select a subtype");
      _factory.GetMockServerLogs(ApiPath).Should().BeEmpty();
   }

   [Fact]
   public async Task Should_submit_selected_subtype_to_the_api()
   {
      StubProject();
      _factory.AddPutWithJsonRequest(
         ApiPath,
         new SetSignificantChangeSubtypeCommand(SignificantChangeSubtype.TransferAcademyToAnotherSite),
         new object());
      await OpenAndConfirmPathAsync(PagePath);

      Document.QuerySelector<IHtmlInputElement>("#subtype-30").IsChecked = true;
      await Document.QuerySelector<IHtmlFormElement>("form").SubmitAsync();

      Document.Url.Should().EndWith("/significant-change/task-list/718");
      _factory.GetMockServerLogs(ApiPath).Should().ContainSingle();
   }

   private void StubProject(SignificantChangeSubtypeResponse task = null)
   {
      SignificantChangeProjectResponse project = new()
      {
         Id = ProjectId,
         Urn = 123456,
         Tier = 1,
         SchoolName = "Test school",
         TrustName = "Example trust",
         TrustUkprn = "12345678",
         TypeOfSignificantChange = "Route A",
         ApplicationId = "ID_APP_123",
         ApplicationReference = "APP_REF_123",
         Status = "pre decision",
         LocalAuthorityName = "Test local authority",
         Subtype = task ?? new()
      };
      _factory.AddGetWithJsonResponse(string.Format(PathFor.GetSignificantChangeProjectById, ProjectId), project);
   }
}

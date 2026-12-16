using AngleSharp.Dom;
using AngleSharp.Html.Dom;
using Dfe.PrepareConversions.Data.Features;
using Dfe.PrepareConversions.Data.Models;
using Dfe.PrepareConversions.Data.Models.SignificantChange;
using FluentAssertions;
using System.Threading.Tasks;
using Xunit;

namespace Dfe.PrepareConversions.Tests.Pages.SignificantChange.TaskList.Funding;

public class FundingIntegrationTests(IntegrationTestingWebApplicationFactory factory)
   : BaseIntegrationTests(factory)
{
   [Fact]
   public async Task Should_display_funding_page_with_existing_values()
   {
      SignificantChangeProjectResponse project = BuildProject(id: 711);
      project.Funding.FundingAnswer = FundingAnswer.No;
      project.Funding.AdditionalInformation = "Funding gap identified";
      project.Funding.SupportingEvidence = "https://educationgovuk.sharepoint.com/sites/funding/board-minutes";

      _factory.AddGetWithJsonResponse(string.Format(PathFor.GetSignificantChangeProjectById, project.Id), project);

      await OpenAndConfirmPathAsync($"/significant-change/task-list/{project.Id}/funding");

      Document.QuerySelector<IHtmlHeadingElement>("h1")!.TextContent.Trim().Should().Be("Funding");
      Document.QuerySelector<IHtmlInputElement>("#funding-no")!.IsChecked.Should().BeTrue();
      Document.QuerySelector<IHtmlTextAreaElement>("[data-test='funding-additional-information']")!.Value
         .Should().Be("Funding gap identified");
      Document.QuerySelector<IHtmlInputElement>("[data-test='funding-supporting-evidence']")!.Value
         .Should().Be("https://educationgovuk.sharepoint.com/sites/funding/board-minutes");
   }

   [Fact]
   public async Task Should_display_mapped_application_information_when_import_succeeds()
   {
      SignificantChangeProjectResponse project = BuildProject(id: 716);
      project.ApplicationImportStatus = SignificantChangeApplicationImportStatus.Succeeded;
      project.Funding.ApplicationData = new SignificantChangeFundingApplicationDataResponse
      {
         ImportStatus = SignificantChangeApplicationImportGroupStatus.Succeeded,
         FundingRequired = true,
         FundingSecured = false,
         FundingDetails = "Trust reserves will fund this proposal"
      };

      _factory.AddGetWithJsonResponse(string.Format(PathFor.GetSignificantChangeProjectById, project.Id), project);

      await OpenAndConfirmPathAsync($"/significant-change/task-list/{project.Id}/funding");

      Document.QuerySelector(".govuk-grid-column-two-thirds details.govuk-details .govuk-details__summary-text")!.TextContent
         .Trim()
         .Should()
         .Be("Details from the application form");
      Document.QuerySelector(".govuk-grid-column-one-third details.govuk-details").Should().BeNull();
      Document.QuerySelector("#aside-title")!.TextContent.Should().Contain("Useful information");
      Document.Body.TextContent.Should().Contain("Is funding required?");
      Document.Body.TextContent.Should().Contain("Yes");
      Document.Body.TextContent.Should().Contain("Has funding been secured?");
      Document.Body.TextContent.Should().Contain("No");
      Document.Body.TextContent.Should().Contain("Trust reserves will fund this proposal");
   }

   [Fact]
   public async Task Should_show_not_answered_for_unanswered_fields_when_group_import_succeeds()
   {
      SignificantChangeProjectResponse project = BuildProject(id: 717);
      project.ApplicationImportStatus = SignificantChangeApplicationImportStatus.Succeeded;
      project.Funding.ApplicationData = new SignificantChangeFundingApplicationDataResponse
      {
         ImportStatus = SignificantChangeApplicationImportGroupStatus.Succeeded
      };

      _factory.AddGetWithJsonResponse(string.Format(PathFor.GetSignificantChangeProjectById, project.Id), project);

      await OpenAndConfirmPathAsync($"/significant-change/task-list/{project.Id}/funding");

      Document.Body.TextContent.Should().Contain("Details from the application form");
      Document.Body.TextContent.Should().Contain("Is funding required?");
      Document.Body.TextContent.Should().Contain("Not answered");
      Document.Body.TextContent.Should().NotContain("Application details unavailable");
   }

   [Fact]
   public async Task Should_show_unavailable_message_when_import_failed()
   {
      SignificantChangeProjectResponse project = BuildProject(id: 718);
      project.ApplicationImportStatus = SignificantChangeApplicationImportStatus.Failed;
      project.Funding.ApplicationData = new SignificantChangeFundingApplicationDataResponse
      {
         ImportStatus = SignificantChangeApplicationImportGroupStatus.Failed
      };

      _factory.AddGetWithJsonResponse(string.Format(PathFor.GetSignificantChangeProjectById, project.Id), project);

      await OpenAndConfirmPathAsync($"/significant-change/task-list/{project.Id}/funding");

      Document.Body.TextContent.Should().Contain("Application details unavailable");
      Document.QuerySelectorAll<IHtmlAnchorElement>("a")
         .Should().Contain(link => link.TextContent.Contains("Application Overview"));
   }

   [Fact]
   public async Task Should_show_unavailable_message_when_group_import_not_attempted()
   {
      SignificantChangeProjectResponse project = BuildProject(id: 719);
      project.ApplicationImportStatus = SignificantChangeApplicationImportStatus.NotAttempted;
      project.Funding.ApplicationData = new SignificantChangeFundingApplicationDataResponse
      {
         ImportStatus = SignificantChangeApplicationImportGroupStatus.NotAttempted
      };

      _factory.AddGetWithJsonResponse(string.Format(PathFor.GetSignificantChangeProjectById, project.Id), project);

      await OpenAndConfirmPathAsync($"/significant-change/task-list/{project.Id}/funding");

      Document.Body.TextContent.Should().Contain("Application details unavailable");
      Document.Body.TextContent.Should().Contain("Application details for this task are not available yet.");
   }

   [Fact]
   public async Task Should_hide_application_information_when_group_is_not_applicable()
   {
      SignificantChangeProjectResponse project = BuildProject(id: 720);
      project.ApplicationImportStatus = SignificantChangeApplicationImportStatus.PartiallySucceeded;
      project.Funding.ApplicationData = new SignificantChangeFundingApplicationDataResponse
      {
         ImportStatus = SignificantChangeApplicationImportGroupStatus.NotApplicable
      };

      _factory.AddGetWithJsonResponse(string.Format(PathFor.GetSignificantChangeProjectById, project.Id), project);

      await OpenAndConfirmPathAsync($"/significant-change/task-list/{project.Id}/funding");

      Document.Body.TextContent.Should().NotContain("Details from the application form");
      Document.Body.TextContent.Should().NotContain("Application details unavailable");
   }

   [Fact]
   public async Task Should_display_task_application_information_when_overall_import_is_partial()
   {
      SignificantChangeProjectResponse project = BuildProject(id: 721);
      project.ApplicationImportStatus = SignificantChangeApplicationImportStatus.PartiallySucceeded;
      project.Funding.ApplicationData = new SignificantChangeFundingApplicationDataResponse
      {
         ImportStatus = SignificantChangeApplicationImportGroupStatus.Succeeded,
         FundingRequired = true,
         FundingSecured = true,
         FundingDetails = "Funding confirmed by trust board"
      };

      _factory.AddGetWithJsonResponse(string.Format(PathFor.GetSignificantChangeProjectById, project.Id), project);

      await OpenAndConfirmPathAsync($"/significant-change/task-list/{project.Id}/funding");

      Document.Body.TextContent.Should().Contain("Details from the application form");
      Document.Body.TextContent.Should().Contain("Funding confirmed by trust board");
   }

   [Theory]
   [InlineData(null)]
   [InlineData("https://educationgovuk.sharepoint.com/sites/funding/evidence")]
   [InlineData("https://educationgovuk-my.sharepoint.com/personal/user/funding-evidence")]
   public async Task Should_save_yes_answer_and_redirect_to_task_list(string supportingEvidence)
   {
      SignificantChangeProjectResponse project = BuildProject(id: 712);
      _factory.AddGetWithJsonResponse(string.Format(PathFor.GetSignificantChangeProjectById, project.Id), project);

      _factory.AddPutWithJsonRequest(
         string.Format(PathFor.SetSignificantChangeFunding, project.Id),
         new SetSignificantChangeFundingCommand(FundingAnswer.Yes, null, supportingEvidence),
         new object());

      await OpenAndConfirmPathAsync($"/significant-change/task-list/{project.Id}/funding");

      Document.QuerySelector<IHtmlInputElement>("#funding-yes")!.IsChecked = true;
      Document.QuerySelector<IHtmlInputElement>("[data-test='funding-supporting-evidence']")!.Value = supportingEvidence ?? string.Empty;
      await Document.QuerySelector<IHtmlFormElement>("form")!.SubmitAsync();

      Document.Url.Should().EndWith($"significant-change/task-list/{project.Id}");
   }

   [Fact]
   public async Task Should_save_not_applicable_answer_without_additional_information()
   {
      SignificantChangeProjectResponse project = BuildProject(id: 713);
      _factory.AddGetWithJsonResponse(string.Format(PathFor.GetSignificantChangeProjectById, project.Id), project);

      _factory.AddPutWithJsonRequest(
         string.Format(PathFor.SetSignificantChangeFunding, project.Id),
         new SetSignificantChangeFundingCommand(FundingAnswer.NotApplicable, null, null),
         new object());

      await OpenAndConfirmPathAsync($"/significant-change/task-list/{project.Id}/funding");

      Document.QuerySelector<IHtmlInputElement>("#funding-not-applicable")!.IsChecked = true;
      await Document.QuerySelector<IHtmlFormElement>("form")!.SubmitAsync();

      Document.Url.Should().EndWith($"significant-change/task-list/{project.Id}");
   }

   [Fact]
   public async Task Should_save_no_answer_with_additional_information_and_redirect_to_task_list()
   {
      SignificantChangeProjectResponse project = BuildProject(id: 714);
      _factory.AddGetWithJsonResponse(string.Format(PathFor.GetSignificantChangeProjectById, project.Id), project);

      const string additionalInformation = "Funding gap identified";
      _factory.AddPutWithJsonRequest(
         string.Format(PathFor.SetSignificantChangeFunding, project.Id),
         new SetSignificantChangeFundingCommand(FundingAnswer.No, additionalInformation, null),
         new object());

      await OpenAndConfirmPathAsync($"/significant-change/task-list/{project.Id}/funding");

      Document.QuerySelector<IHtmlInputElement>("#funding-no")!.IsChecked = true;
      Document.QuerySelector<IHtmlTextAreaElement>("[data-test='funding-additional-information']")!.Value = additionalInformation;
      await Document.QuerySelector<IHtmlFormElement>("form")!.SubmitAsync();

      Document.Url.Should().EndWith($"significant-change/task-list/{project.Id}");
   }

   [Fact]
   public async Task Should_show_validation_error_when_no_is_selected_without_additional_information()
   {
      SignificantChangeProjectResponse project = BuildProject(id: 715);
      _factory.AddGetWithJsonResponse(string.Format(PathFor.GetSignificantChangeProjectById, project.Id), project);

      await OpenAndConfirmPathAsync($"/significant-change/task-list/{project.Id}/funding");

      Document.QuerySelector<IHtmlInputElement>("#funding-no")!.IsChecked = true;
      Document.QuerySelector<IHtmlTextAreaElement>("[data-test='funding-additional-information']")!.Value = "";
      await Document.QuerySelector<IHtmlFormElement>("form")!.SubmitAsync();

      Document.Url.Should().EndWith($"significant-change/task-list/{project.Id}/funding");
      Document.QuerySelector<IHtmlElement>("#AdditionalInformation-error")!
         .TextContent.Should().Contain("Add additional information");
   }

   [Fact]
   public async Task Should_keep_application_information_visible_when_post_validation_fails()
   {
      SignificantChangeProjectResponse project = BuildProject(id: 722);
      project.ApplicationImportStatus = SignificantChangeApplicationImportStatus.Succeeded;
      project.Funding.ApplicationData = new SignificantChangeFundingApplicationDataResponse
      {
         ImportStatus = SignificantChangeApplicationImportGroupStatus.Succeeded,
         FundingRequired = true,
         FundingSecured = false,
         FundingDetails = "Funding details from application"
      };

      _factory.AddGetWithJsonResponse(string.Format(PathFor.GetSignificantChangeProjectById, project.Id), project);

      await OpenAndConfirmPathAsync($"/significant-change/task-list/{project.Id}/funding");

      Document.QuerySelector<IHtmlInputElement>("#funding-no")!.IsChecked = true;
      Document.QuerySelector<IHtmlTextAreaElement>("[data-test='funding-additional-information']")!.Value = "";
      await Document.QuerySelector<IHtmlFormElement>("form")!.SubmitAsync();

      Document.Url.Should().EndWith($"significant-change/task-list/{project.Id}/funding");
      Document.QuerySelector<IHtmlElement>("#AdditionalInformation-error")!
         .TextContent.Should().Contain("Add additional information");
      Document.Body.TextContent.Should().Contain("Details from the application form");
      Document.Body.TextContent.Should().Contain("Funding details from application");
   }

   private static SignificantChangeProjectResponse BuildProject(int id)
   {
      return new SignificantChangeProjectResponse
      {
         Id = id,
         Urn = 10000000 + id,
         SchoolName = "Significant change school",
         Tier = 1,
         TrustName = "Example Trust",
         TrustUkprn = "12345678",
         AssignedUser = new User("user-id", "assigned.user@test.local", "Assigned User"),
         TypeOfSignificantChange = "Route A",
         ApplicationId = "ID_APP_123",
         ApplicationReference = "APP_REF_123",
         Status = "pre decision",
         Funding = new SignificantChangeFundingResponse(),
         LocalAuthorityName = "Test local authority"
      };
   }
}

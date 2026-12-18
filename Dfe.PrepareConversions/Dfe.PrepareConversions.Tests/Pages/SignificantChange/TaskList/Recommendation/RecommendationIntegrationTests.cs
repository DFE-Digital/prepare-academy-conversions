using AngleSharp.Dom;
using AngleSharp.Html.Dom;
using Dfe.PrepareConversions.Data.Features;
using Dfe.PrepareConversions.Data.Models;
using Dfe.PrepareConversions.Data.Models.SignificantChange;
using Dfe.PrepareConversions.Utils;
using Dfe.PrepareConversions.ViewModels;
using FluentAssertions;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using RecommendationOptions = Dfe.PrepareConversions.Data.Models.SignificantChange.SignificantChangeRecommendation;

namespace Dfe.PrepareConversions.Tests.Pages.SignificantChange.TaskList.Recommendation;

public class RecommendationIntegrationTests(IntegrationTestingWebApplicationFactory factory)
   : BaseIntegrationTests(factory)
{
   [Fact]
   public void Recommendation_enum_should_be_in_alphabetical_order()
   {
      var names = System.Enum.GetValues<RecommendationOptions>().OrderBy(v => (int)v).Select(v => v.ToString()).ToList();

      names.Should().Equal(names.OrderBy(n => n, System.StringComparer.Ordinal));
      names.Should().Equal("Approve", "ApproveWithConditions", "Decline", "Withdraw");
   }

   [Fact]
   public async Task Should_display_recommendation_page_with_existing_values()
   {
      SignificantChangeProjectResponse project = BuildProject(id: 711);
      project.Recommendation.Recommendation = RecommendationOptions.Decline;
      project.Recommendation.RecommendationMoreInformation = "No thanks";

      _factory.AddGetWithJsonResponse(string.Format(PathFor.GetSignificantChangeProjectById, project.Id), project);

      await OpenAndConfirmPathAsync($"/significant-change/task-list/{project.Id}/significant-change-recommendation");

      Document.QuerySelector<IHtmlHeadingElement>("h1").TextContent.Trim().Should().Be("Significant change recommendation");
      Document.QuerySelector<IHtmlInputElement>("#decline-radio").IsChecked.Should().BeTrue();
      Document.QuerySelectorAll<IHtmlInputElement>("input[name=Recommendation]").Select(x => x.Id)
         .Should().Equal("approve-radio", "approve-with-conditions-radio", "withdraw-radio", "decline-radio");
      Document.QuerySelectorAll("label[for=ApproveWithConditionsMoreInformation], label[for=WithdrawMoreInformation], label[for=DeclineMoreInformation]")
         .Select(x => x.TextContent.Trim()).Should().OnlyContain(x => x == "Give details").And.HaveCount(3);
      Document.QuerySelector<IHtmlTextAreaElement>("#DeclineMoreInformation").Value.Should().Be("No thanks");
   }

   [Fact]
   public async Task Should_save_recommendation_and_redirect_to_task_list()
   {
      SignificantChangeProjectResponse project = BuildProject(id: 712);
      _factory.AddGetWithJsonResponse(string.Format(PathFor.GetSignificantChangeProjectById, project.Id), project);

      const string additionalInformation = "Some extra detail";
      _factory.AddPutWithJsonRequest(
         string.Format(PathFor.SetSignificantChangeRecommendation, project.Id),
         new SetSignificantChangeRecommendationCommand(RecommendationOptions.ApproveWithConditions, additionalInformation),
         new object());

      await OpenAndConfirmPathAsync($"/significant-change/task-list/{project.Id}/significant-change-recommendation");

      Document.QuerySelector<IHtmlInputElement>("#approve-with-conditions-radio").IsChecked = true;
      Document.QuerySelector<IHtmlTextAreaElement>("#ApproveWithConditionsMoreInformation").Value = additionalInformation;
      await Document.QuerySelector<IHtmlFormElement>("form").SubmitAsync();

      Document.Url.Should().EndWith($"significant-change/task-list/{project.Id}");
   }

   [Fact]
   public async Task Should_show_validation_error_when_no_recommendation_is_selected()
   {
      SignificantChangeProjectResponse project = BuildProject(id: 713);
      _factory.AddGetWithJsonResponse(string.Format(PathFor.GetSignificantChangeProjectById, project.Id), project);

      await OpenAndConfirmPathAsync($"/significant-change/task-list/{project.Id}/significant-change-recommendation");

      await Document.QuerySelector<IHtmlFormElement>("form").SubmitAsync();

      Document.Url.Should().EndWith($"significant-change/task-list/{project.Id}/significant-change-recommendation");
      Document.QuerySelector<IHtmlElement>("#Recommendation-error")
         .TextContent.Should().Contain("Select a recommendation");
   }

   [Fact]
   public async Task Should_show_validation_error_when_details_missing_for_selected_option()
   {
      SignificantChangeProjectResponse project = BuildProject(id: 714);
      _factory.AddGetWithJsonResponse(string.Format(PathFor.GetSignificantChangeProjectById, project.Id), project);

      await OpenAndConfirmPathAsync($"/significant-change/task-list/{project.Id}/significant-change-recommendation");

      Document.QuerySelector<IHtmlInputElement>("#withdraw-radio").IsChecked = true;
      await Document.QuerySelector<IHtmlFormElement>("form").SubmitAsync();

      Document.Url.Should().EndWith($"significant-change/task-list/{project.Id}/significant-change-recommendation");
      Document.QuerySelector<IHtmlElement>("#WithdrawMoreInformation-error")
         .TextContent.Should().Contain("Enter details");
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
         Recommendation = new SignificantChangeRecommendationResponse(),
         LocalAuthorityName = "Test local authority"
      };
   }
}

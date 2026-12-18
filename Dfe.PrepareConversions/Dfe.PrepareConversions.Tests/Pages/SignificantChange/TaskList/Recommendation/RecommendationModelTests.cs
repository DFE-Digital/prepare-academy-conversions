using Dfe.PrepareConversions.Data;
using Dfe.PrepareConversions.Data.Models.SignificantChange;
using Dfe.PrepareConversions.Data.Services.Interfaces;
using Dfe.PrepareConversions.Models;
using Dfe.PrepareConversions.Pages.SignificantChange.TaskList.Recommendation;
using Dfe.PrepareConversions.Services;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Routing;
using Moq;
using System.Net;
using System.Threading.Tasks;
using Xunit;

using RecommendationOptions = Dfe.PrepareConversions.Data.Models.SignificantChange.SignificantChangeRecommendation;

namespace Dfe.PrepareConversions.Tests.Pages.SignificantChange.TaskList.Recommendation;

public class RecommendationModelTests
{
   [Fact]
   public async Task OnGetAsync_WhenProjectExists_ShouldPopulateValuesAndReturnPage()
   {
      const int id = 611;
      SignificantChangeProjectResponse project = BuildProject(id);
      project.Recommendation.Recommendation = RecommendationOptions.Decline;
      project.Recommendation.RecommendationMoreInformation = "More information about decline";

      Mock<ISignificantChangeProjectRepository> repository = BuildRepository(id, project);

      IndexModel sut = BuildModel(repository.Object);

      IActionResult result = await sut.OnGetAsync(id);

      result.Should().BeOfType<PageResult>();
      sut.Recommendation.Should().Be(RecommendationOptions.Decline);
      sut.DeclineMoreInformation.Should().Be("More information about decline");
      sut.WithdrawMoreInformation.Should().BeNull();
      repository.Verify(x => x.GetProjectById(id), Times.Once);
   }

   [Fact]
   public async Task OnPostAsync_WhenDataIsProvided_ShouldSaveAndRedirect()
   {
      const int id = 613;

      Mock<ISignificantChangeProjectRepository> repository = BuildRepository(id, BuildProject(id));
      repository
         .Setup(x => x.SetRecommendation(id, It.IsAny<SetSignificantChangeRecommendationCommand>()))
         .Returns(Task.CompletedTask);

      IndexModel sut = BuildModel(repository.Object);
      sut.Recommendation = RecommendationOptions.Approve;
      sut.DeclineMoreInformation = "This should be cleared.";

      IActionResult result = await sut.OnPostAsync(id);

      RedirectToPageResult redirect = Assert.IsType<RedirectToPageResult>(result);
      redirect.PageName.Should().Be(Links.SignificantChange.SignificantChangeTaskList.Page);
      redirect.RouteValues.Should().ContainKey("id").WhoseValue.Should().Be(id);

      repository.Verify(x => x.SetRecommendation(
         id,
         It.Is<SetSignificantChangeRecommendationCommand>(command =>
            command.Recommendation == RecommendationOptions.Approve
            && command.RecommendationMoreInformation == null)), Times.Once);
   }

   [Theory]
   [InlineData(RecommendationOptions.ApproveWithConditions, "Conditions")]
   [InlineData(RecommendationOptions.Withdraw, "Withdrawn")]
   [InlineData(RecommendationOptions.Decline, "Declined")]
   public async Task OnPostAsync_WhenNotApprove_ShouldSaveDetailsForSelectedOption(RecommendationOptions option, string expected)
   {
      const int id = 614;

      Mock<ISignificantChangeProjectRepository> repository = BuildRepository(id, BuildProject(id));
      repository
         .Setup(x => x.SetRecommendation(id, It.IsAny<SetSignificantChangeRecommendationCommand>()))
         .Returns(Task.CompletedTask);

      IndexModel sut = BuildModel(repository.Object);
      sut.Recommendation = option;
      sut.ApproveWithConditionsMoreInformation = "Conditions";
      sut.WithdrawMoreInformation = "Withdrawn";
      sut.DeclineMoreInformation = "Declined";

      await sut.OnPostAsync(id);

      repository.Verify(x => x.SetRecommendation(
         id,
         It.Is<SetSignificantChangeRecommendationCommand>(command =>
            command.Recommendation == option && command.RecommendationMoreInformation == expected)), Times.Once);
   }

   [Theory]
   [InlineData(RecommendationOptions.ApproveWithConditions, "ApproveWithConditionsMoreInformation")]
   [InlineData(RecommendationOptions.Withdraw, "WithdrawMoreInformation")]
   [InlineData(RecommendationOptions.Decline, "DeclineMoreInformation")]
   public async Task OnPostAsync_WhenDetailsMissing_ShouldReturnPageWithError(RecommendationOptions option, string field)
   {
      const int id = 615;

      Mock<ISignificantChangeProjectRepository> repository = BuildRepository(id, BuildProject(id));
      IndexModel sut = BuildModel(repository.Object);
      sut.Recommendation = option;
      sut.ApproveWithConditionsMoreInformation = " ";

      IActionResult result = await sut.OnPostAsync(id);

      result.Should().BeOfType<PageResult>();
      sut.ModelState[field].Errors.Should().ContainSingle().Which.ErrorMessage.Should().Be("Enter details");
      repository.Verify(x => x.SetRecommendation(id, It.IsAny<SetSignificantChangeRecommendationCommand>()), Times.Never);
   }

   [Fact]
   public async Task OnPostAsync_WhenApproveWithNoDetails_ShouldSave()
   {
      const int id = 616;

      Mock<ISignificantChangeProjectRepository> repository = BuildRepository(id, BuildProject(id));
      repository
         .Setup(x => x.SetRecommendation(id, It.IsAny<SetSignificantChangeRecommendationCommand>()))
         .Returns(Task.CompletedTask);
      IndexModel sut = BuildModel(repository.Object);
      sut.Recommendation = RecommendationOptions.Approve;

      IActionResult result = await sut.OnPostAsync(id);

      result.Should().BeOfType<RedirectToPageResult>();
   }

   private static Mock<ISignificantChangeProjectRepository> BuildRepository(int id, SignificantChangeProjectResponse project)
   {
      Mock<ISignificantChangeProjectRepository> repository = new();
      repository
         .Setup(x => x.GetProjectById(id))
         .ReturnsAsync(new ApiResponse<SignificantChangeProjectResponse>(HttpStatusCode.OK, project));

      return repository;
   }

   private static IndexModel BuildModel(ISignificantChangeProjectRepository repository)
   {
      DefaultHttpContext httpContext = new();
      ModelStateDictionary modelState = new();
      ActionContext actionContext = new(httpContext, new RouteData(), new ActionDescriptor(), modelState);
      PageContext pageContext = new(actionContext)
      {
         ViewData = new ViewDataDictionary(new EmptyModelMetadataProvider(), modelState)
      };

      return new IndexModel(repository, new ErrorService())
      {
         PageContext = pageContext
      };
   }

   private static SignificantChangeProjectResponse BuildProject(int id)
   {
      return new SignificantChangeProjectResponse
      {
         Id = id,
         Urn = 10000000 + id,
         SchoolName = "Test school",
         Tier = 1,
         TrustName = "Example trust",
         TrustUkprn = "12345678",
         TypeOfSignificantChange = "Route A",
         ApplicationId = "ID_APP_123",
         ApplicationReference = "APP_REF_123",
         Status = "pre decision",
         Recommendation = new SignificantChangeRecommendationResponse(),
         LocalAuthorityName = "Test local authority"
      };
   }
}

using Dfe.PrepareConversions.Data;
using Dfe.PrepareConversions.Data.Models.SignificantChange;
using Dfe.PrepareConversions.Data.Services.Interfaces;
using Dfe.PrepareConversions.Models;
using Dfe.PrepareConversions.Pages.SignificantChange.TaskList;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Moq;
using System.Net;
using System.Threading.Tasks;
using Xunit;

namespace Dfe.PrepareConversions.Tests.Pages.SignificantChange.TaskList;

public class BaseSignificantChangeTaskPageModelTests
{
   [Fact]
   public async Task OnGetAsync_WhenProjectExists_SetsProjectAndTaskMetadata()
   {
      Mock<ISignificantChangeProjectRepository> repository = new();
      repository.Setup(r => r.GetProjectById(123))
         .ReturnsAsync(new ApiResponse<SignificantChangeProjectResponse>(HttpStatusCode.OK,
            new SignificantChangeProjectResponse
            {
               Id = 123,
               SchoolName = "Test school",
               TrustName = "Test trust",
               TrustUkprn = "12345678",
               TypeOfSignificantChange = "Route B",
               ApplicationId = "ID_APP_123",
               ApplicationReference = "APP_REF_123",
               Status = "pre decision",
               LocalAuthorityName = "Test local authority"
            }));
      TestTaskPageModel model = BuildModel(repository.Object);

      IActionResult result = await model.OnGetAsync(123);

      Assert.IsType<PageResult>(result);
      Assert.Equal(123, model.Project.Id);
      Assert.Equal("Test school", model.ViewData["SchoolName"]);
      Assert.Equal("Test task", model.ViewData["TaskTitle"]);
      Assert.Equal("Test task", model.ViewData["Title"]);
      repository.Verify(r => r.GetProjectById(123), Times.Once);
   }

   [Theory]
   [InlineData(HttpStatusCode.NotFound)]
   [InlineData(HttpStatusCode.OK)]
   public async Task OnGetAsync_WhenProjectIsMissing_ReturnsNotFoundWithoutTaskMetadata(HttpStatusCode statusCode)
   {
      Mock<ISignificantChangeProjectRepository> repository = new();
      repository.Setup(r => r.GetProjectById(123))
         .ReturnsAsync(new ApiResponse<SignificantChangeProjectResponse>(statusCode, null));
      TestTaskPageModel model = BuildModel(repository.Object);

      IActionResult result = await model.OnGetAsync(123);

      Assert.IsType<NotFoundResult>(result);
      Assert.Null(model.Project);
      Assert.False(model.ViewData.ContainsKey("TaskTitle"));
      repository.Verify(r => r.GetProjectById(123), Times.Once);
   }

   [Theory]
   [InlineData("")]
   [InlineData("?unrelated=value")]
   public void RedirectToTaskListOrReturnPage_WhenNoReturnPageIsSpecified_RedirectsToTaskList(string query)
   {
      TestTaskPageModel model = BuildModel(Mock.Of<ISignificantChangeProjectRepository>(), query);

      RedirectToPageResult result = Assert.IsType<RedirectToPageResult>(model.CompleteTask(123));

      Assert.Equal(Links.SignificantChange.SignificantChangeTaskList.Page, result.PageName);
      Assert.Equal(123, result.RouteValues["id"]);
      Assert.Single(result.RouteValues);
   }

   [Fact]
   public void RedirectToTaskListOrReturnPage_WhenReturningToRecordDecision_RedirectsWithProjectId()
   {
      TestTaskPageModel model = BuildModel(
         Mock.Of<ISignificantChangeProjectRepository>(),
         "?return=%2FSignificantChange%2FDecision%2FRecordDecision");

      RedirectToPageResult result = Assert.IsType<RedirectToPageResult>(model.CompleteTask(456));

      Assert.Equal(Links.SignificantChangeDecision.RecordDecision.Page, result.PageName);
      Assert.Equal(456, result.RouteValues["id"]);
      Assert.Single(result.RouteValues);
   }

   private static TestTaskPageModel BuildModel(ISignificantChangeProjectRepository repository, string query = "")
   {
      DefaultHttpContext httpContext = new();
      httpContext.Request.QueryString = new QueryString(query);
      return new TestTaskPageModel(repository)
      {
         PageContext = new PageContext
         {
            HttpContext = httpContext,
            ViewData = new ViewDataDictionary(new EmptyModelMetadataProvider(), new ModelStateDictionary())
         }
      };
   }

   private sealed class TestTaskPageModel(ISignificantChangeProjectRepository repository)
      : BaseSignificantChangeTaskPageModel(repository)
   {
      protected override string TaskTitle => "Test task";

      public IActionResult CompleteTask(int id) => RedirectToTaskListOrReturnPage(id);
   }
}

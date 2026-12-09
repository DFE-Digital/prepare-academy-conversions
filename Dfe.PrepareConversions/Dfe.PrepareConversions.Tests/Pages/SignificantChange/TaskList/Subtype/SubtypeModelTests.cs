using Dfe.PrepareConversions.Data;
using Dfe.PrepareConversions.Data.Models.SignificantChange;
using Dfe.PrepareConversions.Data.Services.Interfaces;
using Dfe.PrepareConversions.Models;
using Dfe.PrepareConversions.Pages.SignificantChange.TaskList.Subtype;
using Dfe.PrepareConversions.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Routing;
using Moq;
using System;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Xunit;

namespace Dfe.PrepareConversions.Tests.Pages.SignificantChange.TaskList.Subtype;

public class SubtypeModelTests
{
   private const int ProjectId = 612;
   private readonly Mock<ISignificantChangeProjectRepository> _repository = new();

   [Fact]
   public async Task OnGet_PopulatesSavedValue()
   {
      var model = BuildModel(new() { Subtype = SignificantChangeSubtype.RemoveSatelliteSite });

      Assert.IsType<PageResult>(await model.OnGetAsync(ProjectId));

      Assert.Equal(SignificantChangeSubtype.RemoveSatelliteSite, model.Subtype);
   }

   [Fact]
   public async Task OnPost_ValidSubtype_SavesAndRedirects()
   {
      var model = BuildModel();
      model.Subtype = SignificantChangeSubtype.AddSixthForm;
      _repository.Setup(x => x.SetSubtype(ProjectId, It.IsAny<SetSignificantChangeSubtypeCommand>()))
         .Returns(Task.CompletedTask);

      var result = Assert.IsType<RedirectToPageResult>(await model.OnPostAsync(ProjectId));

      Assert.Equal(Links.SignificantChange.SignificantChangeTaskList.Page, result.PageName);
      Assert.Equal(ProjectId, result.RouteValues["id"]);
      _repository.Verify(x => x.SetSubtype(ProjectId,
         new SetSignificantChangeSubtypeCommand(SignificantChangeSubtype.AddSixthForm)), Times.Once);
   }

   [Theory]
   [InlineData(null)]
   [InlineData(999)]
   public async Task OnPost_MissingOrUndefinedSubtype_ShowsErrorWithoutSaving(int? value)
   {
      var model = BuildModel();
      model.Subtype = (SignificantChangeSubtype?)value;

      Assert.IsType<PageResult>(await model.OnPostAsync(ProjectId));

      Assert.Equal("Select a subtype", Assert.Single(model.ModelState["Subtype"].Errors).ErrorMessage);
      _repository.Verify(x => x.SetSubtype(It.IsAny<int>(), It.IsAny<SetSignificantChangeSubtypeCommand>()), Times.Never);
   }

   [Theory]
   [InlineData(false)]
   [InlineData(true)]
   public async Task MissingProject_ReturnsNotFound(bool post)
   {
      var model = BuildModel();
      _repository.Setup(x => x.GetProjectById(ProjectId))
         .ReturnsAsync(new ApiResponse<SignificantChangeProjectResponse>(HttpStatusCode.NotFound, null));

      Assert.IsType<NotFoundResult>(post ? await model.OnPostAsync(ProjectId) : await model.OnGetAsync(ProjectId));
   }

   [Fact]
   public void Every_subtype_has_its_own_display_text()
   {
      var texts = Enum.GetValues<SignificantChangeSubtype>().Select(s => s.ToDisplayText()).ToList();

      Assert.Equal(30, texts.Count);
      Assert.Equal(texts.Count, texts.Distinct().Count());
      Assert.DoesNotContain(texts, t => Enum.GetNames<SignificantChangeSubtype>().Contains(t));
   }

   private IndexModel BuildModel(SignificantChangeSubtypeResponse task = null)
   {
      SignificantChangeProjectResponse project = new()
      {
         Id = ProjectId,
         Urn = 123456,
         SchoolName = "Test school",
         Tier = 1,
         TrustName = "Test trust",
         TrustUkprn = "12345678",
         TypeOfSignificantChange = "Route A",
         ApplicationId = "ID_APP_123",
         ApplicationReference = "APP_REF_123",
         Status = "pre decision",
         LocalAuthorityName = "Test local authority",
         Subtype = task ?? new()
      };
      _repository.Setup(x => x.GetProjectById(ProjectId))
         .ReturnsAsync(new ApiResponse<SignificantChangeProjectResponse>(HttpStatusCode.OK, project));

      ModelStateDictionary modelState = new();
      ActionContext actionContext = new(new DefaultHttpContext(), new RouteData(), new ActionDescriptor(), modelState);
      return new IndexModel(_repository.Object, new ErrorService())
      {
         PageContext = new PageContext(actionContext)
         {
            ViewData = new ViewDataDictionary(new EmptyModelMetadataProvider(), modelState)
         }
      };
   }
}

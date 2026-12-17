using Dfe.PrepareConversions.Data.Services.Interfaces;
using Dfe.PrepareConversions.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Primitives;
using System.Threading.Tasks;

namespace Dfe.PrepareConversions.Pages.SignificantChange.TaskList;

public abstract class BaseSignificantChangeTaskPageModel(ISignificantChangeProjectRepository repository) : BaseSignificantChangePageModel(repository)
{
   public string ReturnPage => Request.Query.TryGetValue("return", out StringValues returnPage)
      ? returnPage.ToString()
      : null;

   protected abstract string TaskTitle { get; }

   public virtual async Task<IActionResult> OnGetAsync(int id)
   {
      return await SetProjectAndMetadata(id);
   }

   protected async Task<IActionResult> SetProjectAndMetadata(int id)
   {
      IActionResult result = await SetProject(id);

      if (result is NotFoundResult)
         return result;

      ViewData["SchoolName"] = Project.SchoolName;
      ViewData["TaskTitle"] = TaskTitle;
      ViewData["Title"] = (ViewData.ModelState.IsValid ? string.Empty : "Error: ") + TaskTitle;

      return Page();
   }

   protected IActionResult RedirectToTaskListOrReturnPage(int id)
   {
      if (ReturnPage != null)
      {
         return RedirectToPage(ReturnPage, null, new { id });
      }

      return RedirectToPage(Links.SignificantChange.SignificantChangeTaskList.Page, new { id });
   }
}

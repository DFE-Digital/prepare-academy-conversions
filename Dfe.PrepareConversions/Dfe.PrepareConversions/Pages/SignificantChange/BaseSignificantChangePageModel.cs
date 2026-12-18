using Dfe.PrepareConversions.Data.Services.Interfaces;
using Dfe.PrepareConversions.Utils;
using Dfe.PrepareConversions.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net;
using System.Threading.Tasks;

namespace Dfe.PrepareConversions.Pages.SignificantChange;

public abstract class BaseSignificantChangePageModel(ISignificantChangeProjectRepository repository) : PageModel
{
   public SignificantChangeProjectViewBaseModel Project { get; private set; }

   protected async Task<IActionResult> SetProject(int id)
   {
      var result = await repository.GetProjectById(id);

      if (result.StatusCode == HttpStatusCode.NotFound || result.Body == null)
         return NotFound();

      Project = SignificantChangeProjectHelper.Build(result.Body);

      return Page();
   }
}

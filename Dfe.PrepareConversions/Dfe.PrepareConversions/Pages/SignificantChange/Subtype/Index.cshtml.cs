using Dfe.PrepareConversions.Data.Models.SignificantChange;
using Dfe.PrepareConversions.Data.Services.Interfaces;
using Dfe.PrepareConversions.Models;
using Dfe.PrepareConversions.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Primitives;
using System.Net;
using System.Threading.Tasks;

namespace Dfe.PrepareConversions.Pages.SignificantChange.Subtype;

public class IndexModel(ISignificantChangeProjectRepository repository, ErrorService errorService) : PageModel
{
   public string SchoolName { get; private set; }
   public int Id { get; set; }

   [BindProperty]
   public SignificantChangeSubtype? Subtype { get; set; }

   public async Task<IActionResult> OnGetAsync(int id)
   {
      if (!await LoadProject(id, setSubtype: true))
      {
         return NotFound();
      }

      return Page();
   }

   public async Task<IActionResult> OnPostAsync(int id)
   {
      if (!await LoadProject(id, setSubtype: false))
      {
         return NotFound();
      }

      if (!Subtype.HasValue || !System.Enum.IsDefined(Subtype.Value))
      {
         ModelState.Remove(nameof(Subtype));
         ModelState.AddModelError(nameof(Subtype), "Select a subtype");
      }

      if (!ModelState.IsValid)
      {
         errorService.AddErrors([nameof(Subtype)], ModelState);

         return Page();
      }

      await repository.SetSubtype(id, new SetSignificantChangeSubtypeCommand(Subtype));

      Request.Query.TryGetValue("return", out StringValues returnPage);

      return string.IsNullOrWhiteSpace(returnPage)
         ? RedirectToPage(Links.SignificantChange.SignificantChangeTaskList.Page, new { id })
         : RedirectToPage(returnPage, null, new { id });
   }

   private async Task<bool> LoadProject(int id, bool setSubtype)
   {
      var result = await repository.GetProjectById(id);

      if (result.StatusCode == HttpStatusCode.NotFound || result.Body == null)
      {
         return false;
      }

      Id = id;
      SchoolName = result.Body.SchoolName;
      ViewData["Title"] = (ViewData.ModelState.IsValid ? string.Empty : "Error: ") + "Select subtype";

      if (setSubtype)
      {
         Subtype = result.Body.SignificantChangeSubtype;
      }

      return true;
   }
}

using Dfe.PrepareConversions.Data.Models.SignificantChange;
using Dfe.PrepareConversions.Data.Services.Interfaces;
using Dfe.PrepareConversions.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Dfe.PrepareConversions.Pages.SignificantChange.TaskList.Subtype;

public class IndexModel(ISignificantChangeProjectRepository repository, ErrorService errorService) : BaseSignificantChangeTaskPageModel(repository)
{
   [BindProperty]
   public SignificantChangeSubtype? Subtype { get; set; }

   protected override string TaskTitle => "Select subtype";

   public override async Task<IActionResult> OnGetAsync(int id)
   {
      IActionResult result = await SetProjectAndMetadata(id);

      if (result is NotFoundResult)
      {
         return result;
      }

      Subtype = Project.Subtype;

      return Page();
   }

   public async Task<IActionResult> OnPostAsync(int id)
   {
      IActionResult result = await SetProjectAndMetadata(id);

      if (result is NotFoundResult)
      {
         return result;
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

      return RedirectToTaskListOrReturnPage(id);
   }
}

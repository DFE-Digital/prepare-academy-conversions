using Dfe.PrepareConversions.Data.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Dfe.PrepareConversions.Pages.SignificantChange.Preview;

public class IndexModel(ISignificantChangeProjectRepository repository) : BaseSignificantChangePageModel(repository)
{
   public async Task<IActionResult> OnGetAsync(int id)
   {
      return await SetProject(id);
   }
}

using Dfe.Academisation.ExtensionMethods;
using Dfe.PrepareConversions.Data.Models.SignificantChange;
using Dfe.PrepareConversions.Data.Services.Interfaces;
using Dfe.PrepareConversions.Models;
using Dfe.PrepareConversions.Utils;
using Dfe.PrepareConversions.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Dfe.PrepareConversions.Pages.SignificantChange.TaskList;

public class IndexModel(ISignificantChangeProjectRepository repository) : BaseSignificantChangePageModel(repository)
{
   public SignificantChangeTaskListViewModel TaskList { get; set; }
   public BannerModel Banner { get; set; }

   public async Task<IActionResult> OnGetAsync(int id)
   {
      IActionResult result = await SetProject(id);

      if (result is NotFoundResult)
         return result;
   
      TaskList = SignificantChangeTaskListBuilder.Build(Project);

      if (Project.Decision is SignificantChangeDecisions.Approved)
      {
         Banner = new BannerModel(
               NotificationType.Warning.ToString(),
               "Important",
               [$"This project was approved on {Project.DecisionDate.ToDateString()}.", "You cannot make changes to this project in Prepare."],
               "Project approved"
         );
      }

      return Page();
   }
}

using Dfe.PrepareConversions.Data.Models.SignificantChange;
using Dfe.PrepareConversions.Data.Services.Interfaces;
using Dfe.PrepareConversions.Models;
using Dfe.PrepareConversions.Services;
using Dfe.PrepareConversions.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace Dfe.PrepareConversions.Pages.SignificantChange.TaskList.AcademyPerformanceConcerns;

public class IndexModel(ISignificantChangeProjectRepository repository, ErrorService errorService) : BaseSignificantChangeTaskPageModel(repository)
{
   [BindProperty]
   public YesNoNotApplicableAnswer? Answer { get; set; }

   [BindProperty]
   public string AdditionalInformation { get; set; }

   [BindProperty]
   [SharePointLink]
   [Display(Name = "Supporting Evidence")]
   public string SupportingEvidence { get; set; }

   protected override string TaskTitle => "Academy performance concerns";
   protected override SignificantChangeApplicationTask? ApplicationTask => SignificantChangeApplicationTask.AcademyPerformanceConcerns;

   public override async Task<IActionResult> OnGetAsync(int id)
   {
      IActionResult result = await SetProjectAndMetadata(id);

      if (result is NotFoundResult)
      {
         return result;
      }

      Answer = Project.AcademyPerformanceConcernsAnswer;
      AdditionalInformation = Project.AcademyPerformanceConcernsAdditionalInformation;
      SupportingEvidence = Project.AcademyPerformanceConcernsSupportingEvidenceLink;

      return Page();
   }

   public async Task<IActionResult> OnPostAsync(int id)
   {
      IActionResult result = await SetProjectAndMetadata(id);

      if (result is NotFoundResult)
      {
         return result;
      }

      if (!Answer.HasValue)
         ModelState.AddModelError(nameof(Answer), "Select whether there are any existing performance concerns that would make it a risk to increase SEN pupil places");

      if (Answer == YesNoNotApplicableAnswer.Yes && string.IsNullOrWhiteSpace(AdditionalInformation))
         ModelState.AddModelError(nameof(AdditionalInformation), "Enter details");

      if (!ModelState.IsValid)
      {
         errorService.AddErrors(
            [nameof(Answer), nameof(AdditionalInformation), nameof(SupportingEvidence)],
            ModelState);

         return Page();
      }

      SetSignificantChangeAcademyPerformanceConcernsCommand command = new(
         Answer,
         AdditionalInformation,
         SupportingEvidence);

      await repository.SetAcademyPerformanceConcerns(id, command);

      return RedirectToTaskListOrReturnPage(id);
   }
}

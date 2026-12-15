using Dfe.PrepareConversions.Data.Models.SignificantChange;
using Dfe.PrepareConversions.Data.Services.Interfaces;
using Dfe.PrepareConversions.Models;
using Dfe.PrepareConversions.Services;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace Dfe.PrepareConversions.Pages.SignificantChange.TaskList.ConsultationDuration;

public class IndexModel(ISignificantChangeProjectRepository repository, ErrorService errorService) : BaseSignificantChangeTaskPageModel(repository)
{
   private readonly ISignificantChangeProjectRepository _repository = repository;

   [BindProperty]
   public ConsultationDurationAnswer? ConsultationLastedMinimumThreeWeeks { get; set; }

   [BindProperty]
   public string ConsultationDurationNotMetReason { get; set; }

   [BindProperty]
   [SharePointLink]
   [Display(Name = "Supporting Evidence")]
   public string SupportingEvidence { get; set; }

   protected override string TaskTitle => "Consultation";

   public override async Task<IActionResult> OnGetAsync(int id)
   {
      IActionResult result = await SetProjectAndMetadata(id);

      if (result is NotFoundResult)
      {
         return result;
      }

      ConsultationLastedMinimumThreeWeeks = Project.ConsultationLastedMinimumThreeWeeks;
      ConsultationDurationNotMetReason = Project.ConsultationDurationNotMetReason;
      SupportingEvidence = Project.ConsultationDurationSupportingEvidence;

      return Page();
   }

   public async Task<IActionResult> OnPostAsync(int id)
   {
      IActionResult result = await SetProjectAndMetadata(id);

      if (result is NotFoundResult)
      {
         return result;
      }

      Validate();

      if (!ModelState.IsValid)
      {
         errorService.AddErrors(
            [nameof(ConsultationLastedMinimumThreeWeeks), nameof(ConsultationDurationNotMetReason), nameof(SupportingEvidence)],
            ModelState);

         return Page();
      }

      SetSignificantChangeConsultationDurationCommand command = new(
         ConsultationLastedMinimumThreeWeeks,
         ConsultationLastedMinimumThreeWeeks == ConsultationDurationAnswer.No ? ConsultationDurationNotMetReason : null,
         SupportingEvidence);

      await _repository.SetConsultationDuration(id, command);

      return RedirectToTaskListOrReturnPage(id);
   }


   private void Validate()
   {
      if (!ConsultationLastedMinimumThreeWeeks.HasValue)
         ModelState.AddModelError(nameof(ConsultationLastedMinimumThreeWeeks), "Select an option");

      if (ConsultationLastedMinimumThreeWeeks == ConsultationDurationAnswer.No
          && string.IsNullOrWhiteSpace(ConsultationDurationNotMetReason))
         ModelState.AddModelError(nameof(ConsultationDurationNotMetReason), "Add a reason");
   }
}
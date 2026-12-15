using Dfe.PrepareConversions.Data.Models.SignificantChange;
using Dfe.PrepareConversions.Data.Services.Interfaces;
using Dfe.PrepareConversions.Services;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace Dfe.PrepareConversions.Pages.SignificantChange.TaskList.Recommendation;

public class IndexModel(ISignificantChangeProjectRepository repository, ErrorService errorService) : BaseSignificantChangeTaskPageModel(repository)
{
   private readonly ISignificantChangeProjectRepository _repository = repository;

   [BindProperty]
   public string ApproveWithConditionsMoreInformation { get; set; }

   [BindProperty]
   public string WithdrawMoreInformation { get; set; }

   [BindProperty]
   public string DeclineMoreInformation { get; set; }

   [BindProperty]
   [Required(ErrorMessage = "Select a recommendation")]
   public SignificantChangeRecommendation? Recommendation { get; set; }

   protected override string TaskTitle => "Significant change recommendation";

   public override async Task<IActionResult> OnGetAsync(int id)
   {
      IActionResult result = await SetProjectAndMetadata(id);

      if (result is NotFoundResult)
      {
         return result;
      }

      if (Recommendation is null)
      {
         Recommendation = Project.Recommendation;
         string moreInformation = Project.RecommendationMoreInformation;
         ApproveWithConditionsMoreInformation = Recommendation == SignificantChangeRecommendation.ApproveWithConditions ? moreInformation : null;
         WithdrawMoreInformation = Recommendation == SignificantChangeRecommendation.Withdraw ? moreInformation : null;
         DeclineMoreInformation = Recommendation == SignificantChangeRecommendation.Decline ? moreInformation : null;
      }

      return Page();
   }

   public async Task<IActionResult> OnPostAsync(int id)
   {
      ValidateDetails();

      if (!ModelState.IsValid)
      {
         errorService.AddErrors(
            [
               nameof(Recommendation),
               nameof(ApproveWithConditionsMoreInformation),
               nameof(WithdrawMoreInformation),
               nameof(DeclineMoreInformation)
            ],
            ModelState);
         return await OnGetAsync(id);
      }

      IActionResult result = await SetProjectAndMetadata(id);

      if (result is NotFoundResult)
      {
         return result;
      }

      SetSignificantChangeRecommendationCommand command = new(
         Recommendation!.Value,
         Recommendation switch
         {
            SignificantChangeRecommendation.ApproveWithConditions => ApproveWithConditionsMoreInformation,
            SignificantChangeRecommendation.Withdraw => WithdrawMoreInformation,
            SignificantChangeRecommendation.Decline => DeclineMoreInformation,
            _ => null
         });

      await _repository.SetRecommendation(id, command);

      return RedirectToTaskListOrReturnPage(id);
   }

   private void ValidateDetails()
   {
      (string Field, string Value, SignificantChangeRecommendation Option)[] fields =
      [
         (nameof(ApproveWithConditionsMoreInformation), ApproveWithConditionsMoreInformation, SignificantChangeRecommendation.ApproveWithConditions),
         (nameof(WithdrawMoreInformation), WithdrawMoreInformation, SignificantChangeRecommendation.Withdraw),
         (nameof(DeclineMoreInformation), DeclineMoreInformation, SignificantChangeRecommendation.Decline)
      ];

      foreach ((string field, string value, SignificantChangeRecommendation option) in fields)
      {
         if (Recommendation == option && string.IsNullOrWhiteSpace(value))
         {
            ModelState.AddModelError(field, "Enter details");
         }
      }
   }
}
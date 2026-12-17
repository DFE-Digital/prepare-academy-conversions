using Dfe.PrepareTransfers.Data.Models.AdvisoryBoardDecision;
using Dfe.PrepareTransfers.Data;
using Dfe.PrepareTransfers.Data.Services.Interfaces;
using Dfe.PrepareTransfers.Pages.TaskList.Decision.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Links = Dfe.PrepareTransfers.Web.Models.Links;

namespace Dfe.PrepareTransfers.Pages.TaskList.Decision
{
   public class TransfersDecisionApprovedInfo(IProjects repository,
      IAcademyTransfersAdvisoryBoardDecisionRepository advisoryBoardDecisionRepository,
      ISession session) : DecisionBaseModel(repository, session)
   {
      public AdvisoryBoardDecision Decision { get; set; }
      
      public string IncomingTrust { get; set; }

      public async Task<IActionResult> OnGetAsync(int urn) {
         var savedDecision = await advisoryBoardDecisionRepository.Get(Id);
         IncomingTrust = _project.IncomingTrustName;
         
         if (savedDecision?.Result is not null)
            Decision = savedDecision.Result;

         SetBackLinkModel(Links.Project.Index, urn);

         return Page();
      }
   }
}
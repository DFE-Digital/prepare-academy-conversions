#nullable enable

using Dfe.PrepareConversions.Data.Exceptions;
using Dfe.PrepareConversions.Data.Features;
using Dfe.PrepareConversions.Data.Models.SignificantChange;
using Dfe.PrepareConversions.Data.Services.Interfaces;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace Dfe.PrepareConversions.Data.Services;

public class SignificantChangeProjectRepository(
   IDfeHttpClientFactory httpClientFactory,
   IHttpClientService httpClientService) : ISignificantChangeProjectRepository
{
   public async Task<ApiResponse<SignificantChangeProjectResponse>> CreateProject(CreateSignificantProjectCommand command)
   {
      HttpClient httpClient = httpClientFactory.CreateAcademisationClient();

      ApiResponse<SignificantChangeProjectResponse> result =
         await httpClientService.Post<CreateSignificantProjectCommand, SignificantChangeProjectResponse>(
            httpClient,
            PathFor.CreateSignificantChangeProject,
            command);

      if (!result.Success)
      {
         throw new ApiResponseException($"Request to Api failed | StatusCode - {result.StatusCode}");
      }

      return new ApiResponse<SignificantChangeProjectResponse>(result.StatusCode, result.Body);
   }

   public async Task<ApiResponse<ApiV2Wrapper<IEnumerable<SignificantChangeProjectSearchResponse>>>> GetAllProjects(
      int page,
      int count,
      ISignificantChangeProjectRepository.SignificantChangeFilterOptions? filterOptions = null)
   {
      HttpClient httpClient = httpClientFactory.CreateAcademisationClient();

      // Empty collections must normalise to null, not to empty lists. GetSignificantProjectsQuery is
      // a record and record equality on List<T> members is reference equality, so an empty list would
      // break both the Moq assertions in SignificantChangeProjectRepositoryTests and the
      // serialised-request-body matching the integration test stubs rely on.
      GetSignificantProjectsQuery query = new(
         page,
         count,
         string.IsNullOrWhiteSpace(filterOptions?.Keyword) ? null : filterOptions.Keyword.Trim(),
         filterOptions?.Statuses?.Length > 0 ? filterOptions.Statuses.ToList() : null,
         filterOptions?.Assignees?.Length > 0 ? filterOptions.Assignees.ToList() : null,
         filterOptions?.Tiers?.Length > 0 ? filterOptions.Tiers.ToList() : null,
         filterOptions?.Routes?.Length > 0 ? filterOptions.Routes.ToList() : null,
         filterOptions?.LocalAuthorities?.Length > 0 ? [.. filterOptions.LocalAuthorities] : null,
         filterOptions?.Regions?.Length > 0 ? [.. filterOptions.Regions] : null);

      ApiResponse<ApiV2Wrapper<IEnumerable<SignificantChangeProjectSearchResponse>>> result =
         await httpClientService.Post<GetSignificantProjectsQuery, ApiV2Wrapper<IEnumerable<SignificantChangeProjectSearchResponse>>>(
            httpClient,
            PathFor.GetAllSignificantChangeProjects,
            query);

      if (result.Success)
      {
         return new ApiResponse<ApiV2Wrapper<IEnumerable<SignificantChangeProjectSearchResponse>>>(result.StatusCode, result.Body);
      }

      return new ApiResponse<ApiV2Wrapper<IEnumerable<SignificantChangeProjectSearchResponse>>>(
         result.StatusCode,
         new ApiV2Wrapper<IEnumerable<SignificantChangeProjectSearchResponse>>
         {
            Data = Enumerable.Empty<SignificantChangeProjectSearchResponse>(),
            Paging = new ApiV2PagingInfo
            {
               Page = page,
               RecordCount = 0,
               NextPageUrl = null
            }
         });
   }

      public async Task<ApiResponse<SignificantChangeFilterParameters>> GetFilterParameters()
   {
      HttpClient httpClient = httpClientFactory.CreateAcademisationClient();

      ApiResponse<SignificantChangeFilterParameters> result =
         await httpClientService.Get<SignificantChangeFilterParameters>(
            httpClient,
            PathFor.GetSignificantChangeFilterParameters);

      // Fail soft, matching GetAllProjects above. An empty filter panel is a far better failure than
      // a 500 on the whole list page — and this endpoint may not be deployed yet.
      if (result.Success && result.Body is not null)
      {
         return new ApiResponse<SignificantChangeFilterParameters>(result.StatusCode, result.Body);
      }

      return new ApiResponse<SignificantChangeFilterParameters>(
         result.StatusCode,
         new SignificantChangeFilterParameters());
   }

   public async Task<ApiResponse<SignificantChangeProjectResponse>> GetProjectById(int id)
   {
      HttpClient httpClient = httpClientFactory.CreateAcademisationClient();
      string path = string.Format(PathFor.GetSignificantChangeProjectById, id);

      ApiResponse<SignificantChangeProjectResponse> result =
         await httpClientService.Get<SignificantChangeProjectResponse>(
            httpClient,
            path);

      return new ApiResponse<SignificantChangeProjectResponse>(result.StatusCode, result.Body);
   }

   public async Task SetAssignedUser(int id, SetAssignedUserSignificantChangeCommand updatedAssignedUser)
   {
      HttpClient httpClient = httpClientFactory.CreateAcademisationClient();
      string path = string.Format(PathFor.SetSignificantChangeAssignedUser, id);

      var result = await httpClientService.Put<SetAssignedUserSignificantChangeCommand, object>(
            httpClient,
            path,
            updatedAssignedUser);

      if (!result.Success)
      {
         throw new ApiResponseException($"Request to Api failed | StatusCode - {result.StatusCode}");
      }
   }

   public async Task RecordDecision(SignificantChangeDecision decision)
   {
      HttpClient httpClient = httpClientFactory.CreateAcademisationClient();

      ApiResponse<SignificantChangeDecision> result =
         await httpClientService.Post<SignificantChangeDecision, SignificantChangeDecision>(
            httpClient,
            PathFor.RecordSignificantChangeDecision,
            decision);

      if (!result.Success)
      {
         throw new ApiResponseException($"Request to Api failed | StatusCode - {result.StatusCode}");
      }
   }

   public async Task UpdateDecision(SignificantChangeDecision decision)
   {
      HttpClient httpClient = httpClientFactory.CreateAcademisationClient();

      ApiResponse<SignificantChangeDecision> result =
         await httpClientService.Put<SignificantChangeDecision, SignificantChangeDecision>(
            httpClient,
            PathFor.RecordSignificantChangeDecision,
            decision);

      if (!result.Success)
      {
         throw new ApiResponseException($"Request to Api failed | StatusCode - {result.StatusCode}");
      }
   }

   public async Task<ApiResponse<SignificantChangeDecision>> GetDecision(int id)
   {
      HttpClient httpClient = httpClientFactory.CreateAcademisationClient();
      string path = string.Format(PathFor.GetSignificantChangeDecision, id);

      ApiResponse<SignificantChangeDecision> result =
         await httpClientService.Get<SignificantChangeDecision>(
            httpClient,
            path);

      return new ApiResponse<SignificantChangeDecision>(result.StatusCode, result.Body);
   }

   public async Task SetReligiousBodyConsultation(int id, SetSignificantChangeReligiousBodyConsultationCommand command)
   {
      HttpClient httpClient = httpClientFactory.CreateAcademisationClient();
      string path = string.Format(PathFor.SetSignificantChangeReligiousBodyConsultation, id);

      var result = await httpClientService.Put<SetSignificantChangeReligiousBodyConsultationCommand, object>(
         httpClient,
         path,
         command);

      if (!result.Success)
      {
         throw new ApiResponseException($"Request to Api failed | StatusCode - {result.StatusCode}");
      }
   }

   public async Task SetLocalAuthorityObjections(int id, SetSignificantChangeLocalAuthorityObjectionsCommand command)
   {
      HttpClient httpClient = httpClientFactory.CreateAcademisationClient();
      string path = string.Format(PathFor.SetSignificantChangeLocalAuthorityObjections, id);

      var result = await httpClientService.Put<SetSignificantChangeLocalAuthorityObjectionsCommand, object>(
         httpClient,
         path,
         command);

      if (!result.Success)
      {
         throw new ApiResponseException($"Request to Api failed | StatusCode - {result.StatusCode}");
      }
   }

   public async Task SetProjectDates(int id, SetSignificantChangeProjectDatesCommand command)
   {
      HttpClient httpClient = httpClientFactory.CreateAcademisationClient();
      string path = string.Format(PathFor.SetSignificantChangeProjectDates, id);

      var result = await httpClientService.Put<SetSignificantChangeProjectDatesCommand, object>(
         httpClient,
         path,
         command);

      if (!result.Success)
      {
         throw new ApiResponseException($"Request to Api failed | StatusCode - {result.StatusCode}");
      }
   }

   public async Task SetPlanningPermission(int id, SetSignificantChangePlanningPermissionCommand command)
   {
      HttpClient httpClient = httpClientFactory.CreateAcademisationClient();
      string path = string.Format(PathFor.SetSignificantChangePlanningPermission, id);

      var result = await httpClientService.Put<SetSignificantChangePlanningPermissionCommand, object>(
         httpClient,
         path,
         command);

      if (!result.Success)
      {
         throw new ApiResponseException($"Request to Api failed | StatusCode - {result.StatusCode}");
      }
   }
   
   public async Task SetEqualitiesImpactAssessment(int id, SetSignificantChangeEqualitiesImpactAssessmentCommand command)
   {
      HttpClient httpClient = httpClientFactory.CreateAcademisationClient();
      string path = string.Format(PathFor.SetSignificantChangeEqualitiesImpactAssessment, id);

      var result = await httpClientService.Put<SetSignificantChangeEqualitiesImpactAssessmentCommand, object>(
         httpClient,
         path,
         command);

      if (!result.Success)
      {
         throw new ApiResponseException($"Request to Api failed | StatusCode - {result.StatusCode}");
      }
   }
      
   public async Task SetOtherStakeholderEngagement(int id, SetSignificantChangeOtherStakeholderEngagementCommand command)
   {
      HttpClient httpClient = httpClientFactory.CreateAcademisationClient();
      string path = string.Format(PathFor.SetSignificantChangeOtherStakeholderEngagement, id);

      var result = await httpClientService.Put<SetSignificantChangeOtherStakeholderEngagementCommand, object>(
         httpClient,
         path,
         command);

      if (!result.Success)
      {
         throw new ApiResponseException($"Request to Api failed | StatusCode - {result.StatusCode}");
      }
   }
   
   public async Task SetConsultationDuration(int id, SetSignificantChangeConsultationDurationCommand command)
   {
      HttpClient httpClient = httpClientFactory.CreateAcademisationClient();
      string path = string.Format(PathFor.SetSignificantChangeConsultationDuration, id);

      var result = await httpClientService.Put<SetSignificantChangeConsultationDurationCommand, object>(
         httpClient,
         path,
         command);

      if (!result.Success)
      {
         throw new ApiResponseException($"Request to Api failed | StatusCode - {result.StatusCode}");
      }
   }

   public async Task SetLandTransaction(int id, SetSignificantChangeLandTransactionCommand command)
   {
      HttpClient httpClient = httpClientFactory.CreateAcademisationClient();
      string path = string.Format(PathFor.SetSignificantChangeLandTransaction, id);

      
      var result = await httpClientService.Put<SetSignificantChangeLandTransactionCommand, object>(
          httpClient,
         path,
         command);

      if (!result.Success)
      {
         throw new ApiResponseException($"Request to Api failed | StatusCode - {result.StatusCode}");
      }
   }
   
   public async Task SetFunding(int id, SetSignificantChangeFundingCommand command)
   {
      HttpClient httpClient = httpClientFactory.CreateAcademisationClient();
      string path = string.Format(PathFor.SetSignificantChangeFunding, id);

      var result = await httpClientService.Put<SetSignificantChangeFundingCommand, object>(
         httpClient,
         path,
         command);

      if (!result.Success)
      {
         throw new ApiResponseException($"Request to Api failed | StatusCode - {result.StatusCode}");
      }
   }

   public async Task SetRecommendation(int id, SetSignificantChangeRecommendationCommand command)
   {
      HttpClient httpClient = httpClientFactory.CreateAcademisationClient();
      string path = string.Format(PathFor.SetSignificantChangeRecommendation, id);

      var result = await httpClientService.Put<SetSignificantChangeRecommendationCommand, object>(
         httpClient,
         path,
         command);

      if (!result.Success)
      {
         throw new ApiResponseException($"Request to Api failed | StatusCode - {result.StatusCode}");
      }
   }

   public async Task SetClearance(int id, SetSignificantChangeClearanceCommand command)
   {
      HttpClient httpClient = httpClientFactory.CreateAcademisationClient();
      string path = string.Format(PathFor.SetSignificantChangeClearance, id);

      var result = await httpClientService.Put<SetSignificantChangeClearanceCommand, object>(
         httpClient,
         path,
         command);

      if (!result.Success)
      {
         throw new ApiResponseException($"Request to Api failed | StatusCode - {result.StatusCode}");
      }
   }

   public async Task SetOfstedInspection(int id, SetSignificantChangeOfstedInspectionCommand command)
   {
      HttpClient httpClient = httpClientFactory.CreateAcademisationClient();
      string path = string.Format(PathFor.SetSignificantChangeOfstedInspection, id);

      var result = await httpClientService.Put<SetSignificantChangeOfstedInspectionCommand, object>(
         httpClient,
         path,
         command);

      if (!result.Success)
      {
         throw new ApiResponseException($"Request to Api failed | StatusCode - {result.StatusCode}");
      }
   }

   public async Task SetHQTFConsideration(int id, SetSignificantChangeHqtfConsiderationCommand command)
   {
      HttpClient httpClient = httpClientFactory.CreateAcademisationClient();
      string path = string.Format(PathFor.SetSignificantChangeHqtfConsideration, id);

      var result = await httpClientService.Put<SetSignificantChangeHqtfConsiderationCommand, object>(
         httpClient,
         path,
         command);

      if (!result.Success)
      {
         throw new ApiResponseException($"Request to Api failed | StatusCode - {result.StatusCode}");
      }
   }

   public async Task SetFhaRisksOrIssuesRaised(int id, SetSignificantChangeFhaRisksOrIssuesRaisedCommand command)
   {
      HttpClient httpClient = httpClientFactory.CreateAcademisationClient();
      string path = string.Format(PathFor.SetSignificantChangeFhaRisksOrIssuesRaised, id);

      var result = await httpClientService.Put<SetSignificantChangeFhaRisksOrIssuesRaisedCommand, object>(
         httpClient,
         path,
         command);

      if (!result.Success)
      {
         throw new ApiResponseException($"Request to Api failed | StatusCode - {result.StatusCode}");
      }
   }

   public async Task SetAdmissionsVariation(int id, SetSignificantChangeAdmissionsVariationCommand command)
   {
      HttpClient httpClient = httpClientFactory.CreateAcademisationClient();
      string path = string.Format(PathFor.SetSignificantChangeAdmissionsVariation, id);

      var result = await httpClientService.Put<SetSignificantChangeAdmissionsVariationCommand, object>(
         httpClient,
         path,
         command);

      if (!result.Success)
      {
         throw new ApiResponseException($"Request to Api failed | StatusCode - {result.StatusCode}");
      }
   }

   public async Task SetAdmissionsVariationRecommendation(int id, SetAdmissionsVariationRecommendationCommand command)
   {
      HttpClient httpClient = httpClientFactory.CreateAcademisationClient();
      string path = string.Format(PathFor.AdmissionsVariationRecommendation, id);

      var result = await httpClientService.Put<SetAdmissionsVariationRecommendationCommand, object>(
         httpClient,
         path,
         command);

      if (!result.Success)
      {
         throw new ApiResponseException($"Request to Api failed | StatusCode - {result.StatusCode}");
      }
   }

   public async Task SetSatelliteSiteArrangement(int id, SetSignificantChangeSatelliteSiteArrangementCommand command)
   {
      HttpClient httpClient = httpClientFactory.CreateAcademisationClient();
      string path = string.Format(PathFor.SetSignificantChangeSatelliteSiteArrangement, id);

      var result = await httpClientService.Put<SetSignificantChangeSatelliteSiteArrangementCommand, object>(
         httpClient,
         path,
         command);

      if (!result.Success)
      {
         throw new ApiResponseException($"Request to Api failed | StatusCode - {result.StatusCode}");
      }
   }

   public async Task SetSpecialSchoolSatelliteConsiderations(int id, SetSignificantChangeSpecialSchoolSatelliteConsiderationsCommand command)
   {
      HttpClient httpClient = httpClientFactory.CreateAcademisationClient();
      string path = string.Format(PathFor.SetSignificantChangeSpecialSchoolSatelliteConsiderations, id);

      var result = await httpClientService.Put<SetSignificantChangeSpecialSchoolSatelliteConsiderationsCommand, object>(
         httpClient,
         path,
         command);

      if (!result.Success)
      {
         throw new ApiResponseException($"Request to Api failed | StatusCode - {result.StatusCode}");
      }
   }

   public async Task SetMainstreamSchoolSatelliteConsiderations(int id, SetSignificantChangeMainstreamSchoolSatelliteConsiderationsCommand command)
   {
      HttpClient httpClient = httpClientFactory.CreateAcademisationClient();
      string path = string.Format(PathFor.SetSignificantChangeMainstreamSchoolSatelliteConsiderations, id);

      var result = await httpClientService.Put<SetSignificantChangeMainstreamSchoolSatelliteConsiderationsCommand, object>(
         httpClient,
         path,
         command);

      if (!result.Success)
      {
         throw new ApiResponseException($"Request to Api failed | StatusCode - {result.StatusCode}");
      }
   }

   public async Task SetSpecialistBaseConsiderations(int id, SetSignificantChangeSpecialistBaseConsiderationsCommand command)
   {
      HttpClient httpClient = httpClientFactory.CreateAcademisationClient();
      string path = string.Format(PathFor.SetSignificantChangeSpecialistBaseConsiderations, id);

      var result = await httpClientService.Put<SetSignificantChangeSpecialistBaseConsiderationsCommand, object>(
         httpClient,
         path,
         command);

      if (!result.Success)
      {
         throw new ApiResponseException($"Request to Api failed | StatusCode - {result.StatusCode}");
      }
   }

   public async Task SetTrustExperienceAndGovernance(int id, SetSignificantChangeTrustExperienceAndGovernanceCommand command)
   {
      HttpClient httpClient = httpClientFactory.CreateAcademisationClient();
      string path = string.Format(PathFor.SetSignificantChangeTrustExperienceAndGovernance, id);

      var result = await httpClientService.Put<SetSignificantChangeTrustExperienceAndGovernanceCommand, object>(
         httpClient,
         path,
         command);

      if (!result.Success)
      {
         throw new ApiResponseException($"Request to Api failed | StatusCode - {result.StatusCode}");
      }
   }

   public async Task SetImpactOnSenProvision(int id, SetSignificantChangeImpactOnSenProvisionCommand command)
   {
      HttpClient httpClient = httpClientFactory.CreateAcademisationClient();
      string path = string.Format(PathFor.SetSignificantChangeImpactOnSenProvision, id);

      var result = await httpClientService.Put<SetSignificantChangeImpactOnSenProvisionCommand, object>(
         httpClient,
         path,
         command);

      if (!result.Success)
      {
         throw new ApiResponseException($"Request to Api failed | StatusCode - {result.StatusCode}");
      }
   }

   public async Task SetSubtype(int id, SetSignificantChangeSubtypeCommand command)
   {
      HttpClient httpClient = httpClientFactory.CreateAcademisationClient();
      string path = string.Format(PathFor.SetSignificantChangeSubtype, id);

      var result = await httpClientService.Put<SetSignificantChangeSubtypeCommand, object>(
         httpClient,
         path,
         command);

      if (!result.Success)
      {
         throw new ApiResponseException($"Request to Api failed | StatusCode - {result.StatusCode}");
      }
   }

   public async Task SetLocalSenPlans(int id, SetSignificantChangeLocalSenPlansCommand command)
   {
      HttpClient httpClient = httpClientFactory.CreateAcademisationClient();
      string path = string.Format(PathFor.SetSignificantChangeLocalSenPlans, id);

      var result = await httpClientService.Put<SetSignificantChangeLocalSenPlansCommand, object>(
         httpClient,
         path,
         command);

      if (!result.Success)
      {
         throw new ApiResponseException($"Request to Api failed | StatusCode - {result.StatusCode}");
      }
   }

   public async Task SetAcademyPerformanceConcerns(int id, SetSignificantChangeAcademyPerformanceConcernsCommand command)
   {
      HttpClient httpClient = httpClientFactory.CreateAcademisationClient();
      string path = string.Format(PathFor.SetSignificantChangeAcademyPerformanceConcerns, id);

      var result = await httpClientService.Put<SetSignificantChangeAcademyPerformanceConcernsCommand, object>(
         httpClient,
         path,
         command);

      if (!result.Success)
      {
         throw new ApiResponseException($"Request to Api failed | StatusCode - {result.StatusCode}");
      }
   }

}

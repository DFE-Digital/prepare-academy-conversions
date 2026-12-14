
#nullable enable

using Dfe.PrepareConversions.Data.Models.SignificantChange;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Dfe.PrepareConversions.Data.Services.Interfaces;

public interface ISignificantChangeProjectRepository
{
   public record SignificantChangeFilterOptions(
      string? Keyword = null,
      string[]? Statuses = null,
      string[]? Assignees = null,
      byte[]? Tiers = null,
      string[]? Routes = null,
      string[]? LocalAuthorities = null,
      string[]? Regions = null);

   Task<ApiResponse<SignificantChangeProjectResponse>> CreateProject(CreateSignificantProjectCommand command);

   Task<ApiResponse<ApiV2Wrapper<IEnumerable<SignificantChangeProjectSearchResponse>>>> GetAllProjects(
      int page,
      int count,
      SignificantChangeFilterOptions? filterOptions = null);

   Task<ApiResponse<SignificantChangeProjectResponse>> GetProjectById(int id);

   Task<ApiResponse<SignificantChangeFilterParameters>> GetFilterParameters();

   Task SetAssignedUser(int id, SetAssignedUserSignificantChangeCommand updatedAssignedUser);
   Task RecordDecision(SignificantChangeDecision decision);
   Task UpdateDecision(SignificantChangeDecision decision);
   Task<ApiResponse<SignificantChangeDecision>> GetDecision(int id);
   Task SetConsultationDuration(int id, SetSignificantChangeConsultationDurationCommand command);
   Task SetEqualitiesImpactAssessment(int id, SetSignificantChangeEqualitiesImpactAssessmentCommand command);
   Task SetReligiousBodyConsultation(int id, SetSignificantChangeReligiousBodyConsultationCommand command);
   Task SetLocalAuthorityObjections(int id, SetSignificantChangeLocalAuthorityObjectionsCommand command);
   Task SetProjectDates(int id, SetSignificantChangeProjectDatesCommand command);
   Task SetPlanningPermission(int id, SetSignificantChangePlanningPermissionCommand command);
   Task SetLandTransaction(int id, SetSignificantChangeLandTransactionCommand command);
   Task SetOtherStakeholderEngagement(int id, SetSignificantChangeOtherStakeholderEngagementCommand command);
   Task SetFunding(int id, SetSignificantChangeFundingCommand command);
   Task SetOfstedInspection(int id, SetSignificantChangeOfstedInspectionCommand command);
   Task SetAdmissionsVariationRecommendation(int id, SetAdmissionsVariationRecommendationCommand command);
   Task SetRecommendation(int id, SetSignificantChangeRecommendationCommand command);
   Task SetClearance(int id, SetSignificantChangeClearanceCommand command);
   Task SetHQTFConsideration(int id, SetSignificantChangeHqtfConsiderationCommand command);
   Task SetFhaRisksOrIssuesRaised(int id, SetSignificantChangeFhaRisksOrIssuesRaisedCommand command);
   Task SetAdmissionsVariation(int id, SetSignificantChangeAdmissionsVariationCommand command);

   Task SetSpecialSchoolSatelliteConsiderations(int id, SetSignificantChangeSpecialSchoolSatelliteConsiderationsCommand command);
   Task SetSatelliteSiteArrangement(int id, SetSignificantChangeSatelliteSiteArrangementCommand command);
   Task SetMainstreamSchoolSatelliteConsiderations(int id, SetSignificantChangeMainstreamSchoolSatelliteConsiderationsCommand command);
   Task SetSpecialistBaseConsiderations(int id, SetSignificantChangeSpecialistBaseConsiderationsCommand command);
   Task SetTrustExperienceAndGovernance(int id, SetSignificantChangeTrustExperienceAndGovernanceCommand command);
   Task SetImpactOnSenProvision(int id, SetSignificantChangeImpactOnSenProvisionCommand command);
   Task SetSubtype(int id, SetSignificantChangeSubtypeCommand command);
   Task SetLocalSenPlans(int id, SetSignificantChangeLocalSenPlansCommand command);
   Task SetAcademyPerformanceConcerns(int id, SetSignificantChangeAcademyPerformanceConcernsCommand command);
}
